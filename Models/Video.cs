namespace BlogApi.Models;

public enum VideoType
{
    YouTube,
    Personal
}

public class Video
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }

    public VideoType Type { get; set; } = VideoType.YouTube;

    /// <summary>For YouTube: full video URL. For Personal: a direct file URL (e.g. /uploads/xyz.mp4) or hosted link.</summary>
    public string Url { get; set; } = string.Empty;

    public string? ThumbnailUrl { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
