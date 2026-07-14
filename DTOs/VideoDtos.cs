using BlogApi.Models;

namespace BlogApi.DTOs;

/// <summary>
/// Fields required to create or update a video entry.
/// </summary>
public class VideoDto
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public VideoType Type { get; set; } = VideoType.YouTube;
    public string Url { get; set; } = string.Empty;
    public string? ThumbnailUrl { get; set; }
}
