using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BlogApi.Data;
using BlogApi.DTOs;
using BlogApi.Models;

namespace BlogApi.Controllers;

/// <summary>
/// Manages blog posts: listing, reading, creating, updating, and deleting.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class PostsController : ControllerBase
{
    private readonly BlogDbContext _context;

    public PostsController(BlogDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Get all posts, newest first.
    /// </summary>
    /// <remarks>
    /// Returns a summary view of each post (no full content) — use GET /api/posts/{id} to read a single post in full.
    /// </remarks>
    /// <param name="categoryId">Optional. Only return posts in this category.</param>
    /// <param name="tagId">Optional. Only return posts that have this tag.</param>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<object>>> GetPosts([FromQuery] int? categoryId, [FromQuery] int? tagId)
    {
        var query = _context.Posts
            .Include(p => p.Category)
            .Include(p => p.PostTags).ThenInclude(pt => pt.Tag)
            .Include(p => p.Comments)
            .AsQueryable();

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId);

        if (tagId.HasValue)
            query = query.Where(p => p.PostTags.Any(pt => pt.TagId == tagId));

        var posts = await query
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new
            {
                p.Id,
                p.Title,
                p.Summary,
                p.ImageUrl,
                p.CreatedAt,
                p.UpdatedAt,
                Category = p.Category == null ? null : new { p.Category.Id, p.Category.Name },
                Tags = p.PostTags.Select(pt => new { pt.Tag.Id, pt.Tag.Name }),
                CommentCount = p.Comments.Count
            })
            .ToListAsync();

        return Ok(posts);
    }

    /// <summary>
    /// Get a single post by id, including its full content and comments.
    /// </summary>
    /// <param name="id">The post id.</param>
    /// <response code="200">The post was found.</response>
    /// <response code="404">No post exists with that id.</response>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<object>> GetPost(int id)
    {
        var post = await _context.Posts
            .Include(p => p.Category)
            .Include(p => p.PostTags).ThenInclude(pt => pt.Tag)
            .Include(p => p.Comments)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (post == null) return NotFound();

        return Ok(new
        {
            post.Id,
            post.Title,
            post.Content,
            post.Summary,
            post.ImageUrl,
            post.CreatedAt,
            post.UpdatedAt,
            Category = post.Category == null ? null : new { post.Category.Id, post.Category.Name },
            Tags = post.PostTags.Select(pt => new { pt.Tag.Id, pt.Tag.Name }),
            Comments = post.Comments
                .OrderBy(c => c.CreatedAt)
                .Select(c => new { c.Id, c.AuthorName, c.Content, c.CreatedAt })
        });
    }

    /// <summary>
    /// Create a new post.
    /// </summary>
    /// <remarks>
    /// Sample request:
    ///
    ///     POST /api/posts
    ///     {
    ///        "title": "My first post",
    ///        "content": "Hello world!",
    ///        "summary": "A quick intro",
    ///        "imageUrl": "/uploads/abc123.jpg",
    ///        "categoryId": 1,
    ///        "tagIds": [1, 2]
    ///     }
    ///
    /// Get an <c>imageUrl</c> by uploading a file to POST /api/upload first.
    /// </remarks>
    /// <response code="201">The post was created. Returns its new id.</response>
    /// <response code="401">You must be logged in as admin to create a post.</response>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> CreatePost(PostCreateDto dto)
    {
        var post = new Post
        {
            Title = dto.Title,
            Content = dto.Content,
            Summary = dto.Summary,
            ImageUrl = dto.ImageUrl,
            CategoryId = dto.CategoryId,
            CreatedAt = DateTime.UtcNow
        };

        foreach (var tagId in dto.TagIds.Distinct())
        {
            post.PostTags.Add(new PostTag { TagId = tagId });
        }

        _context.Posts.Add(post);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetPost), new { id = post.Id }, new { post.Id });
    }

    /// <summary>
    /// Update an existing post (replaces title, content, category, and tags).
    /// </summary>
    /// <param name="id">The post id to update.</param>
    /// <param name="dto">The full replacement values for the post.</param>
    /// <response code="204">The post was updated.</response>
    /// <response code="401">You must be logged in as admin to update a post.</response>
    /// <response code="404">No post exists with that id.</response>
    [HttpPut("{id}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdatePost(int id, PostUpdateDto dto)
    {
        var post = await _context.Posts
            .Include(p => p.PostTags)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (post == null) return NotFound();

        post.Title = dto.Title;
        post.Content = dto.Content;
        post.Summary = dto.Summary;
        post.ImageUrl = dto.ImageUrl;
        post.CategoryId = dto.CategoryId;
        post.UpdatedAt = DateTime.UtcNow;

        post.PostTags.Clear();
        foreach (var tagId in dto.TagIds.Distinct())
        {
            post.PostTags.Add(new PostTag { PostId = id, TagId = tagId });
        }

        await _context.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>
    /// Delete a post (and its comments).
    /// </summary>
    /// <param name="id">The post id to delete.</param>
    /// <response code="204">The post was deleted.</response>
    /// <response code="401">You must be logged in as admin to delete a post.</response>
    /// <response code="404">No post exists with that id.</response>
    [HttpDelete("{id}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeletePost(int id)
    {
        var post = await _context.Posts.FindAsync(id);
        if (post == null) return NotFound();

        _context.Posts.Remove(post);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
