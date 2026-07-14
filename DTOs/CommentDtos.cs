namespace BlogApi.DTOs;

/// <summary>
/// Fields required to add a comment to a post.
/// </summary>
public class CommentCreateDto
{
    /// <summary>Display name of the commenter.</summary>
    public string AuthorName { get; set; } = string.Empty;

    /// <summary>The comment text.</summary>
    public string Content { get; set; } = string.Empty;
}
