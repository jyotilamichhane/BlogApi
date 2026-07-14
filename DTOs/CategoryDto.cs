namespace BlogApi.DTOs;

/// <summary>
/// Fields required to create a category.
/// </summary>
public class CategoryDto
{
    /// <summary>The category name.</summary>
    public string Name { get; set; } = string.Empty;
}
