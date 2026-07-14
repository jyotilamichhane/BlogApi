namespace BlogApi.DTOs;

/// <summary>
/// Admin login credentials.
/// </summary>
public class LoginDto
{
    /// <summary>Admin username.</summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>Admin password.</summary>
    public string Password { get; set; } = string.Empty;
}

/// <summary>
/// Result of a successful login.
/// </summary>
public class LoginResponseDto
{
    /// <summary>JWT to send as "Authorization: Bearer &lt;token&gt;" on protected requests.</summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>When the token expires (UTC).</summary>
    public DateTime ExpiresAt { get; set; }
}
