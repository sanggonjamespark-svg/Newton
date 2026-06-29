using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VideoGamesCatalogue.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "VideoGames",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Genre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VideoGames", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "VideoGames",
                columns: new[] { "Id", "Description", "Genre", "Title" },
                values: new object[,]
                {
                    { 1, "An open-world action-adventure game where players explore the kingdom of Hyrule.", "Action-Adventure", "The Legend of Zelda: Breath of the Wild" },
                    { 2, "A story-driven open world RPG set in a visually stunning fantasy universe.", "RPG", "The Witcher 3: Wild Hunt" },
                    { 3, "An epic tale of life in America at the dawn of the modern age.", "Action-Adventure", "Red Dead Redemption 2" },
                    { 4, "A fantasy action-RPG adventure set within a world created by Hidetaka Miyazaki and George R.R. Martin.", "Action RPG", "Elden Ring" },
                    { 5, "An open-world, action-adventure RPG set in the megalopolis of Night City.","Action RPG",  "Cyberpunk 2077" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VideoGames");
        }
    }
}
