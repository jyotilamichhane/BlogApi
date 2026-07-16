namespace BlogApi.Models;

/// <summary>
/// Single-row table holding site-wide footer content (About Us + contact + social links).
/// Always uses Id = 1.
/// </summary>
public class SiteSettings
{
    public int Id { get; set; }
    public string AboutUs { get; set; } = string.Empty;
    public string? ContactEmail { get; set; }
    public string? ContactPhone { get; set; }
    public string? LinkedInUrl { get; set; }
    public string? YouTubeUrl { get; set; }
    public string? GitHubUrl { get; set; }
    public string? TwitterUrl { get; set; }
    public string? FacebookUrl { get; set; }
}
