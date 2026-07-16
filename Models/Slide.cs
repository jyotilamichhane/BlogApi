namespace BlogApi.Models;

/// <summary>
/// A single slide in the homepage header image carousel.
/// </summary>
public class Slide
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Subtitle { get; set; }
    public string ImageUrl { get; set; } = string.Empty;

    /// <summary>Optional link the slide's button points to.</summary>
    public string? LinkUrl { get; set; }

    /// <summary>Optional button text, e.g. "Read More". Only shown if LinkUrl is set.</summary>
    public string? LinkText { get; set; }

    /// <summary>Lower numbers show first.</summary>
    public int SortOrder { get; set; }
}
