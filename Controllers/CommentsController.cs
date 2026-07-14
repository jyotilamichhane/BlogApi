using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BlogApi.Data;
using BlogApi.DTOs;
using BlogApi.Models;

namespace BlogApi.Controllers;

/// <summary>
/// Manages comments on a specific post.
/// </summary>
[ApiController]
[Route("api/posts/{postId}/comments")]
[Produces("application/json")]
public class CommentsController : ControllerBase
{
    private readonly BlogDbContext _context;

    public CommentsController(BlogDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Get all comments on a post, oldest first.
    /// </summary>
    /// <param name="postId">The post id.</param>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<object>>> GetComments(int postId)
    {
        var comments = await _context.Comments
            .Where(c => c.PostId == postId)
            .OrderBy(c => c.CreatedAt)
            .Select(c => new { c.Id, c.AuthorName, c.Content, c.CreatedAt })
            .ToListAsync();

        return Ok(comments);
    }

    /// <summary>
    /// Add a comment to a post.
    /// </summary>
    /// <param name="postId">The post id to comment on.</param>
    /// <param name="dto">The commenter's name and comment text.</param>
    /// <response code="200">The comment was added.</response>
    /// <response code="404">No post exists with that id.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> AddComment(int postId, CommentCreateDto dto)
    {
        var postExists = await _context.Posts.AnyAsync(p => p.Id == postId);
        if (!postExists) return NotFound("Post not found");

        var comment = new Comment
        {
            PostId = postId,
            AuthorName = dto.AuthorName,
            Content = dto.Content,
            CreatedAt = DateTime.UtcNow
        };

        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();

        return Ok(new { comment.Id, comment.AuthorName, comment.Content, comment.CreatedAt });
    }

    /// <summary>
    /// Delete a comment from a post.
    /// </summary>
    /// <param name="postId">The post id the comment belongs to.</param>
    /// <param name="commentId">The comment id to delete.</param>
    /// <response code="204">The comment was deleted.</response>
    /// <response code="404">No matching comment was found on that post.</response>
    [HttpDelete("{commentId}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteComment(int postId, int commentId)
    {
        var comment = await _context.Comments.FirstOrDefaultAsync(c => c.Id == commentId && c.PostId == postId);
        if (comment == null) return NotFound();

        _context.Comments.Remove(comment);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
