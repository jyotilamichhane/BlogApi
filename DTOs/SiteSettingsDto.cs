namespace BlogApi.DTOs;

/// <summary>
/// Fields for the site-wide footer content (About Us + contact + social links).
/// </summary>
public class SiteSettingsDto
{
    public string AboutUs { get; set; } = string.Empty;
    public string? ContactEmail { get; set; }
    public string? ContactPhone { get; set; }
    public string? LinkedInUrl { get; set; }
    public string? YouTubeUrl { get; set; }
    public string? GitHubUrl { get; set; }
    public string? TwitterUrl { get; set; }
    public string? FacebookUrl { get; set; }
}
