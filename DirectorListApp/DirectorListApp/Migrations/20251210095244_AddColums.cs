using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DirectorListApp.Migrations
{
    /// <inheritdoc />
    public partial class AddColums : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "HeroName",
                table: "Movies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HeroineName",
                table: "Movies",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HeroName",
                table: "Movies");

            migrationBuilder.DropColumn(
                name: "HeroineName",
                table: "Movies");
        }
    }
}
