using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BlogApi.Data;
using BlogApi.DTOs;
using BlogApi.Models;

namespace BlogApi.Controllers;

/// <summary>
/// Manages blog tags (each post can have many).
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TagsController : ControllerBase
{
    private readonly BlogDbContext _context;

    public TagsController(BlogDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Get all tags.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<object>>> GetTags()
    {
        var tags = await _context.Tags
            .Select(t => new { t.Id, t.Name })
            .ToListAsync();
        return Ok(tags);
    }

    /// <summary>
    /// Create a new tag.
    /// </summary>
    /// <param name="dto">The tag name.</param>
    /// <response code="200">The tag was created.</response>
    /// <response code="401">You must be logged in as admin to create a tag.</response>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> CreateTag(TagDto dto)
    {
        var tag = new Tag { Name = dto.Name };
        _context.Tags.Add(tag);
        await _context.SaveChangesAsync();
        return Ok(new { tag.Id, tag.Name });
    }

    /// <summary>
    /// Delete a tag. It is removed from any posts that had it.
    /// </summary>
    /// <param name="id">The tag id to delete.</param>
    /// <response code="204">The tag was deleted.</response>
    /// <response code="401">You must be logged in as admin to delete a tag.</response>
    /// <response code="404">No tag exists with that id.</response>
    [HttpDelete("{id}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTag(int id)
    {
        var tag = await _context.Tags.FindAsync(id);
        if (tag == null) return NotFound();

        _context.Tags.Remove(tag);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
