using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Library.DataAccsessLayer.Migrations
{
    /// <inheritdoc />
    public partial class RenameBookPublishYearSummary : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Sunmary",
                table: "Books",
                newName: "Summary");

            migrationBuilder.RenameColumn(
                name: "Publishlayear",
                table: "Books",
                newName: "PublishYear");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Summary",
                table: "Books",
                newName: "Sunmary");

            migrationBuilder.RenameColumn(
                name: "PublishYear",
                table: "Books",
                newName: "Publishlayear");
        }
    }
}
