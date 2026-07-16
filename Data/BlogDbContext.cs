using Microsoft.EntityFrameworkCore;
using BlogApi.Models;

namespace BlogApi.Data;

public class BlogDbContext : DbContext
{
    public BlogDbContext(DbContextOptions<BlogDbContext> options) : base(options) { }

    public DbSet<Post> Posts => Set<Post>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<PostTag> PostTags => Set<PostTag>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Video> Videos => Set<Video>();
    public DbSet<Slide> Slides => Set<Slide>();
    public DbSet<SiteSettings> SiteSettings => Set<SiteSettings>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Composite key for the many-to-many join table
        modelBuilder.Entity<PostTag>().HasKey(pt => new { pt.PostId, pt.TagId });

        modelBuilder.Entity<PostTag>()
            .HasOne(pt => pt.Post)
            .WithMany(p => p.PostTags)
            .HasForeignKey(pt => pt.PostId);

        modelBuilder.Entity<PostTag>()
            .HasOne(pt => pt.Tag)
            .WithMany(t => t.PostTags)
            .HasForeignKey(pt => pt.TagId);

        modelBuilder.Entity<Post>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Posts)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Comment>()
            .HasOne(c => c.Post)
            .WithMany(p => p.Comments)
            .HasForeignKey(c => c.PostId)
            .OnDelete(DeleteBehavior.Cascade);

        SeedData(modelBuilder);
    }

    /// <summary>
    /// Default sample content so the site isn't empty on first run. Everything here is
    /// ordinary data — edit or delete any of it from the admin UI once you're logged in.
    /// </summary>
    private static void SeedData(ModelBuilder modelBuilder)
    {
        var seedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Tutorials" }
        );

        modelBuilder.Entity<Tag>().HasData(
            new Tag { Id = 1, Name = ".NET" }
        );

        modelBuilder.Entity<Post>().HasData(
            new Post
            {
                Id = 1,
                Title = "Welcome to CodeWithJyoti",
                Summary = "A quick intro to what you'll find here — edit or delete this post any time.",
                Content = "This is a sample post so the blog isn't empty on first run.\n\n" +
                          "Log in as admin, click Edit on this post to change it, or Delete it and write your first real one. " +
                          "You can attach a category, tags, and a cover image from the post editor.",
                ImageUrl = "https://picsum.photos/seed/codewithjyoti-post/1200/700",
                CategoryId = 1,
                CreatedAt = seedDate
            }
        );

        modelBuilder.Entity<PostTag>().HasData(
            new PostTag { PostId = 1, TagId = 1 }
        );

        modelBuilder.Entity<Course>().HasData(
            new Course
            {
                Id = 1,
                Title = "ASP.NET Core Web API from Scratch",
                Description = "A sample course entry — edit this from the Courses page once you're logged in, or delete it and add your own.",
                ThumbnailUrl = "https://picsum.photos/seed/codewithjyoti-course/600/400",
                Url = "https://learn.microsoft.com/aspnet/core",
                Level = "Beginner",
                Technology = ".NET",
                CreatedAt = seedDate
            }
        );

        modelBuilder.Entity<Video>().HasData(
            new Video
            {
                Id = 1,
                Title = "Sample Video — Replace Me",
                Description = "A placeholder video entry. Edit or delete it from the Videos page once you're logged in.",
                Type = VideoType.YouTube,
                Url = "https://www.youtube.com/watch?v=dQw4w9WgXcQ",
                CreatedAt = seedDate
            }
        );

        modelBuilder.Entity<Slide>().HasData(
            new Slide
            {
                Id = 1,
                Title = "Welcome to CodeWithJyoti",
                Subtitle = "Tutorials, courses, and videos on .NET, SQL Server, and Azure.",
                ImageUrl = "https://picsum.photos/seed/codewithjyoti-slide1/1600/700",
                LinkUrl = "/",
                LinkText = "Read the Blog",
                SortOrder = 1
            },
            new Slide
            {
                Id = 2,
                Title = "Learn .NET the Practical Way",
                Subtitle = "Real projects, real code — not just theory.",
                ImageUrl = "https://picsum.photos/seed/codewithjyoti-slide2/1600/700",
                LinkUrl = "/courses",
                LinkText = "Browse Courses",
                SortOrder = 2
            },
            new Slide
            {
                Id = 3,
                Title = "Watch & Learn",
                Subtitle = "YouTube tutorials and behind-the-scenes videos.",
                ImageUrl = "https://picsum.photos/seed/codewithjyoti-slide3/1600/700",
                LinkUrl = "/videos",
                LinkText = "Watch Videos",
                SortOrder = 3
            }
        );

        modelBuilder.Entity<SiteSettings>().HasData(
            new SiteSettings
            {
                Id = 1,
                AboutUs = "CodeWithJyoti is a personal blog and content hub focused on .NET, SQL Server, and Azure — sharing what I learn while building real systems. Edit this from the admin Manage page.",
                ContactEmail = "hello@codewithjyoti.com",
                ContactPhone = "",
                LinkedInUrl = "",
                YouTubeUrl = "",
                GitHubUrl = "",
                TwitterUrl = "",
                FacebookUrl = ""
            }
        );
    }
}
