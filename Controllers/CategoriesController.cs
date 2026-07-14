using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BlogApi.Data;
using BlogApi.DTOs;
using BlogApi.Models;

namespace BlogApi.Controllers;

/// <summary>
/// Manages blog categories (each post can belong to at most one).
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CategoriesController : ControllerBase
{
    private readonly BlogDbContext _context;

    public CategoriesController(BlogDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Get all categories.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<object>>> GetCategories()
    {
        var categories = await _context.Categories
            .Select(c => new { c.Id, c.Name })
            .ToListAsync();
        return Ok(categories);
    }

    /// <summary>
    /// Create a new category.
    /// </summary>
    /// <param name="dto">The category name.</param>
    /// <response code="200">The category was created.</response>
    /// <response code="401">You must be logged in as admin to create a category.</response>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> CreateCategory(CategoryDto dto)
    {
        var category = new Category { Name = dto.Name };
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
        return Ok(new { category.Id, category.Name });
    }

    /// <summary>
    /// Delete a category. Posts in this category are not deleted — their category is cleared.
    /// </summary>
    /// <param name="id">The category id to delete.</param>
    /// <response code="204">The category was deleted.</response>
    /// <response code="401">You must be logged in as admin to delete a category.</response>
    /// <response code="404">No category exists with that id.</response>
    [HttpDelete("{id}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null) return NotFound();

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
