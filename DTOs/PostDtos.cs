namespace BlogApi.DTOs;

/// <summary>
/// Fields required to create a new post.
/// </summary>
public class PostCreateDto
{
    /// <summary>The post title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>The full post body.</summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>Optional short teaser shown in post lists.</summary>
    public string? Summary { get; set; }

    /// <summary>Optional cover image URL, e.g. returned from POST /api/upload.</summary>
    public string? ImageUrl { get; set; }

    /// <summary>Optional category id. Pass null for no category.</summary>
    public int? CategoryId { get; set; }

    /// <summary>Ids of tags to attach to this post.</summary>
    public List<int> TagIds { get; set; } = new();
}

/// <summary>
/// Fields required to update an existing post. Replaces all editable fields, including tags.
/// </summary>
public class PostUpdateDto : PostCreateDto
{
}
