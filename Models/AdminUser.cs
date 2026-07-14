namespace BlogApi.Models;

/// <summary>
/// Marker type for hashing/verifying the single admin account's password.
/// There's no admin table in the database — credentials live in appsettings.json.
/// </summary>
public class AdminUser
{
}
