using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BlogApi.Data;
using BlogApi.DTOs;
using BlogApi.Models;

namespace BlogApi.Controllers;

/// <summary>
/// Manages site-wide footer content: About Us, contact details, and social links.
/// Always a single row (Id = 1).
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class SiteSettingsController : ControllerBase
{
    private readonly BlogDbContext _context;

    public SiteSettingsController(BlogDbContext context)
    {
        _context = context;
    }

    /// <summary>Get the site settings (About Us, contact, social links).</summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<SiteSettings>> GetSettings()
    {
        var settings = await _context.SiteSettings.FirstOrDefaultAsync();

        // Should always exist thanks to seed data, but create one on the fly just in case
        if (settings == null)
        {
            settings = new SiteSettings { Id = 1, AboutUs = string.Empty };
            _context.SiteSettings.Add(settings);
            await _context.SaveChangesAsync();
        }

        return Ok(settings);
    }

    /// <summary>Update the site settings. Admin only.</summary>
    [HttpPut]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateSettings(SiteSettingsDto dto)
    {
        var settings = await _context.SiteSettings.FirstOrDefaultAsync();
        if (settings == null)
        {
            settings = new SiteSettings { Id = 1 };
            _context.SiteSettings.Add(settings);
        }

        settings.AboutUs = dto.AboutUs;
        settings.ContactEmail = dto.ContactEmail;
        settings.ContactPhone = dto.ContactPhone;
        settings.LinkedInUrl = dto.LinkedInUrl;
        settings.YouTubeUrl = dto.YouTubeUrl;
        settings.GitHubUrl = dto.GitHubUrl;
        settings.TwitterUrl = dto.TwitterUrl;
        settings.FacebookUrl = dto.FacebookUrl;

        await _context.SaveChangesAsync();
        return NoContent();
    }
}
