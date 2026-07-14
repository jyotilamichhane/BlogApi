namespace BlogApi.Models;

public class Post
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? Summary { get; set; }
    public string? ImageUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public int? CategoryId { get; set; }
    public Category? Category { get; set; }

    public List<PostTag> PostTags { get; set; } = new();
    public List<Comment> Comments { get; set; } = new();
}
