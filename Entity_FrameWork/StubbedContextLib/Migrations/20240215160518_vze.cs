using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StubbedContextLib.Migrations
{
    /// <inheritdoc />
    public partial class vze : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PersonsSet",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FirstName = table.Column<string>(type: "TEXT", nullable: false),
                    LastName = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonsSet", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BooksSet",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", nullable: false),
                    Author = table.Column<string>(type: "TEXT", nullable: false),
                    Isbn = table.Column<string>(type: "TEXT", nullable: false),
                    PersonEntityId = table.Column<long>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BooksSet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BooksSet_PersonsSet_PersonEntityId",
                        column: x => x.PersonEntityId,
                        principalTable: "PersonsSet",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "BooksSet",
                columns: new[] { "Id", "Author", "Isbn", "PersonEntityId", "Title" },
                values: new object[,]
                {
                    { 4L, "Antoine de Saint-Exupéry", "123456789", null, "Le petit prince" },
                    { 5L, "Ernest Hemingway", "123456789", null, "Le Vieil Homme et la Mer" }
                });

            migrationBuilder.InsertData(
                table: "PersonsSet",
                columns: new[] { "Id", "FirstName", "LastName" },
                values: new object[,]
                {
                    { 1L, "John", "Doe" },
                    { 2L, "Michel", "Polnareff" },
                    { 3L, "Antoine", "de Saint-Exupéry" },
                    { 4L, "Ernest", "Hemingway" },
                    { 5L, "Lucie", "Goigoux" }
                });

            migrationBuilder.InsertData(
                table: "BooksSet",
                columns: new[] { "Id", "Author", "Isbn", "PersonEntityId", "Title" },
                values: new object[,]
                {
                    { 1L, "J.R.R. Tolkien", "123456789", 5L, "The Hobbit" },
                    { 2L, "René Barjavel", "987654321", 2L, "La nuit des temps" },
                    { 3L, "J.R.R. Tolkien", "123456789", 4L, "Le seigneur des anneaux" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_BooksSet_PersonEntityId",
                table: "BooksSet",
                column: "PersonEntityId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BooksSet");

            migrationBuilder.DropTable(
                name: "PersonsSet");
        }
    }
}
