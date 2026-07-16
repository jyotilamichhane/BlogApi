using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BlogApi.Migrations
{
    /// <inheritdoc />
    public partial class Initial2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SiteSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AboutUs = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContactEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactPhone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LinkedInUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    YouTubeUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GitHubUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TwitterUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FacebookUrl = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiteSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Slides",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Subtitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LinkUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LinkText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Slides", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name" },
                values: new object[] { 1, "Tutorials" });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "CreatedAt", "Description", "Level", "Technology", "ThumbnailUrl", "Title", "Url" },
                values: new object[] { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "A sample course entry — edit this from the Courses page once you're logged in, or delete it and add your own.", "Beginner", ".NET", "https://picsum.photos/seed/codewithjyoti-course/600/400", "ASP.NET Core Web API from Scratch", "https://learn.microsoft.com/aspnet/core" });

            migrationBuilder.InsertData(
                table: "SiteSettings",
                columns: new[] { "Id", "AboutUs", "ContactEmail", "ContactPhone", "FacebookUrl", "GitHubUrl", "LinkedInUrl", "TwitterUrl", "YouTubeUrl" },
                values: new object[] { 1, "CodeWithJyoti is a personal blog and content hub focused on .NET, SQL Server, and Azure — sharing what I learn while building real systems. Edit this from the admin Manage page.", "hello@codewithjyoti.com", "", "", "", "", "", "" });

            migrationBuilder.InsertData(
                table: "Slides",
                columns: new[] { "Id", "ImageUrl", "LinkText", "LinkUrl", "SortOrder", "Subtitle", "Title" },
                values: new object[,]
                {
                    { 1, "https://picsum.photos/seed/codewithjyoti-slide1/1600/700", "Read the Blog", "/", 1, "Tutorials, courses, and videos on .NET, SQL Server, and Azure.", "Welcome to CodeWithJyoti" },
                    { 2, "https://picsum.photos/seed/codewithjyoti-slide2/1600/700", "Browse Courses", "/courses", 2, "Real projects, real code — not just theory.", "Learn .NET the Practical Way" },
                    { 3, "https://picsum.photos/seed/codewithjyoti-slide3/1600/700", "Watch Videos", "/videos", 3, "YouTube tutorials and behind-the-scenes videos.", "Watch & Learn" }
                });

            migrationBuilder.InsertData(
                table: "Tags",
                columns: new[] { "Id", "Name" },
                values: new object[] { 1, ".NET" });

            migrationBuilder.InsertData(
                table: "Videos",
                columns: new[] { "Id", "CreatedAt", "Description", "ThumbnailUrl", "Title", "Type", "Url" },
                values: new object[] { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "A placeholder video entry. Edit or delete it from the Videos page once you're logged in.", null, "Sample Video — Replace Me", 0, "https://www.youtube.com/watch?v=dQw4w9WgXcQ" });

            migrationBuilder.InsertData(
                table: "Posts",
                columns: new[] { "Id", "CategoryId", "Content", "CreatedAt", "ImageUrl", "Summary", "Title", "UpdatedAt" },
                values: new object[] { 1, 1, "This is a sample post so the blog isn't empty on first run.\n\nLog in as admin, click Edit on this post to change it, or Delete it and write your first real one. You can attach a category, tags, and a cover image from the post editor.", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "https://picsum.photos/seed/codewithjyoti-post/1200/700", "A quick intro to what you'll find here — edit or delete this post any time.", "Welcome to CodeWithJyoti", null });

            migrationBuilder.InsertData(
                table: "PostTags",
                columns: new[] { "PostId", "TagId" },
                values: new object[] { 1, 1 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SiteSettings");

            migrationBuilder.DropTable(
                name: "Slides");

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "PostTags",
                keyColumns: new[] { "PostId", "TagId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "Videos",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Tags",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
