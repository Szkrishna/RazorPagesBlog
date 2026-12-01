using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MVCRazorPages.Migrations
{
    /// <inheritdoc />
    public partial class Changedblogpostmodelfield : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "author",
                table: "BlogPosts",
                newName: "Author");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Author",
                table: "BlogPosts",
                newName: "author");
        }
    }
}
