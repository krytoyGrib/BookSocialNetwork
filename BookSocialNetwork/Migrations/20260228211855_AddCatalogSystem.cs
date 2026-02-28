using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BookSocialNetwork.Migrations
{
    /// <inheritdoc />
    public partial class AddCatalogSystem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Author",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "Books");

            migrationBuilder.AlterColumn<string>(
                name: "VotedUserIds",
                table: "Comments",
                type: "text",
                nullable: false,
                oldClrType: typeof(List<string>),
                oldType: "text[]");

            migrationBuilder.AddColumn<int>(
                name: "BookCatalogId",
                table: "Books",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "BookCatalogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "text", nullable: false),
                    Author = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookCatalogs", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "BookCatalogs",
                columns: new[] { "Id", "Author", "Description", "Title" },
                values: new object[,]
                {
                    { 1, "Джордж Оруэлл", "Антиутопия", "1984" },
                    { 2, "Михаил Булгаков", "Классика", "Мастер и Маргарита" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Books_BookCatalogId",
                table: "Books",
                column: "BookCatalogId");

            migrationBuilder.AddForeignKey(
                name: "FK_Books_BookCatalogs_BookCatalogId",
                table: "Books",
                column: "BookCatalogId",
                principalTable: "BookCatalogs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Books_BookCatalogs_BookCatalogId",
                table: "Books");

            migrationBuilder.DropTable(
                name: "BookCatalogs");

            migrationBuilder.DropIndex(
                name: "IX_Books_BookCatalogId",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "BookCatalogId",
                table: "Books");

            migrationBuilder.AlterColumn<List<string>>(
                name: "VotedUserIds",
                table: "Comments",
                type: "text[]",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<string>(
                name: "Author",
                table: "Books",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Books",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "Books",
                type: "text",
                nullable: false,
                defaultValue: "");
        }
    }
}
