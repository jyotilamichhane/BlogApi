namespace BlogApi.DTOs;

/// <summary>
/// Fields required to create or update a course.
/// </summary>
public class CourseDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ThumbnailUrl { get; set; }
    public string? Url { get; set; }
    public string? Level { get; set; }
    public string? Technology { get; set; }
}
