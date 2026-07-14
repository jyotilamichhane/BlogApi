namespace BlogApi.DTOs;

/// <summary>
/// Fields required to create a tag.
/// </summary>
public class TagDto
{
    /// <summary>The tag name.</summary>
    public string Name { get; set; } = string.Empty;
}
