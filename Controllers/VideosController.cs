using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BlogApi.Data;
using BlogApi.DTOs;
using BlogApi.Models;

namespace BlogApi.Controllers;

/// <summary>
/// Manages YouTube and personal videos shown on the Videos page.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class VideosController : ControllerBase
{
    private readonly BlogDbContext _context;

    public VideosController(BlogDbContext context)
    {
        _context = context;
    }

    /// <summary>Get all videos, newest first. Optionally filter by type (YouTube or Personal).</summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<Video>>> GetVideos([FromQuery] VideoType? type)
    {
        var query = _context.Videos.AsQueryable();
        if (type.HasValue) query = query.Where(v => v.Type == type);

        var videos = await query.OrderByDescending(v => v.CreatedAt).ToListAsync();
        return Ok(videos);
    }

    /// <summary>Get a single video by id.</summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Video>> GetVideo(int id)
    {
        var video = await _context.Videos.FindAsync(id);
        if (video == null) return NotFound();
        return Ok(video);
    }

    /// <summary>Add a new video entry. Admin only.</summary>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> CreateVideo(VideoDto dto)
    {
        var video = new Video
        {
            Title = dto.Title,
            Description = dto.Description,
            Type = dto.Type,
            Url = dto.Url,
            ThumbnailUrl = dto.ThumbnailUrl,
            CreatedAt = DateTime.UtcNow
        };

        _context.Videos.Add(video);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetVideo), new { id = video.Id }, video);
    }

    /// <summary>Update a video entry. Admin only.</summary>
    [HttpPut("{id}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateVideo(int id, VideoDto dto)
    {
        var video = await _context.Videos.FindAsync(id);
        if (video == null) return NotFound();

        video.Title = dto.Title;
        video.Description = dto.Description;
        video.Type = dto.Type;
        video.Url = dto.Url;
        video.ThumbnailUrl = dto.ThumbnailUrl;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Delete a video entry. Admin only.</summary>
    [HttpDelete("{id}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteVideo(int id)
    {
        var video = await _context.Videos.FindAsync(id);
        if (video == null) return NotFound();

        _context.Videos.Remove(video);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
