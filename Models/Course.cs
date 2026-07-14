namespace BlogApi.Models;

public class Course
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ThumbnailUrl { get; set; }

    /// <summary>External link to the course (e.g. a platform, GitHub repo, or landing page).</summary>
    public string? Url { get; set; }

    /// <summary>Free-text level label, e.g. "Beginner", "Intermediate", "Advanced".</summary>
    public string? Level { get; set; }

    /// <summary>Free-text technology tag, e.g. ".NET", "Azure", "SQL Server".</summary>
    public string? Technology { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
