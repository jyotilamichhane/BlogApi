using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BlogApi.Data;
using BlogApi.DTOs;
using BlogApi.Models;

namespace BlogApi.Controllers;

/// <summary>
/// Manages the homepage header image carousel slides.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class SlidesController : ControllerBase
{
    private readonly BlogDbContext _context;

    public SlidesController(BlogDbContext context)
    {
        _context = context;
    }

    /// <summary>Get all slides, ordered for display.</summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<Slide>>> GetSlides()
    {
        var slides = await _context.Slides.OrderBy(s => s.SortOrder).ToListAsync();
        return Ok(slides);
    }

    /// <summary>Get a single slide by id.</summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Slide>> GetSlide(int id)
    {
        var slide = await _context.Slides.FindAsync(id);
        if (slide == null) return NotFound();
        return Ok(slide);
    }

    /// <summary>Add a new slide. Admin only.</summary>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> CreateSlide(SlideDto dto)
    {
        var slide = new Slide
        {
            Title = dto.Title,
            Subtitle = dto.Subtitle,
            ImageUrl = dto.ImageUrl,
            LinkUrl = dto.LinkUrl,
            LinkText = dto.LinkText,
            SortOrder = dto.SortOrder
        };

        _context.Slides.Add(slide);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetSlide), new { id = slide.Id }, slide);
    }

    /// <summary>Update a slide. Admin only.</summary>
    [HttpPut("{id}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateSlide(int id, SlideDto dto)
    {
        var slide = await _context.Slides.FindAsync(id);
        if (slide == null) return NotFound();

        slide.Title = dto.Title;
        slide.Subtitle = dto.Subtitle;
        slide.ImageUrl = dto.ImageUrl;
        slide.LinkUrl = dto.LinkUrl;
        slide.LinkText = dto.LinkText;
        slide.SortOrder = dto.SortOrder;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Delete a slide. Admin only.</summary>
    [HttpDelete("{id}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteSlide(int id)
    {
        var slide = await _context.Slides.FindAsync(id);
        if (slide == null) return NotFound();

        _context.Slides.Remove(slide);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
