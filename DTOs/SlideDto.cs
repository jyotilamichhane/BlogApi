namespace BlogApi.DTOs;

/// <summary>
/// Fields required to create or update a header slide.
/// </summary>
public class SlideDto
{
    public string Title { get; set; } = string.Empty;
    public string? Subtitle { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string? LinkUrl { get; set; }
    public string? LinkText { get; set; }
    public int SortOrder { get; set; }
}
