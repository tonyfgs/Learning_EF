using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StubbedContextLib.Migrations
{
    /// <inheritdoc />
    public partial class edz : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PersonEntity",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FirstName = table.Column<string>(type: "TEXT", nullable: false),
                    LastName = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonEntity", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BookEntity",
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
                    table.PrimaryKey("PK_BookEntity", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BookEntity_PersonEntity_PersonEntityId",
                        column: x => x.PersonEntityId,
                        principalTable: "PersonEntity",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "BookEntity",
                columns: new[] { "Id", "Author", "Isbn", "PersonEntityId", "Title" },
                values: new object[,]
                {
                    { 2L, "René Barjavel", "987654321", null, "La nuit des temps" },
                    { 3L, "J.R.R. Tolkien", "123456789", null, "Le seigneur des anneaux" },
                    { 5L, "Antoine de Saint-Exupéry", "123456789", null, "Le petit prince" },
                    { 6L, "Ernest Hemingway", "123456789", null, "Le Vieil Homme et la Mer" }
                });

            migrationBuilder.InsertData(
                table: "PersonEntity",
                columns: new[] { "Id", "FirstName", "LastName" },
                values: new object[,]
                {
                    { 1L, "John", "Doe" },
                    { 2L, "Michel", "Polnareff" },
                    { 4L, "Antoine", "de Saint-Exupéry" },
                    { 5L, "Ernest", "Hemingway" },
                    { 6L, "Lucie", "Goigoux" }
                });

            migrationBuilder.InsertData(
                table: "BookEntity",
                columns: new[] { "Id", "Author", "Isbn", "PersonEntityId", "Title" },
                values: new object[] { 1L, "J.R.R. Tolkien", "123456789", 1L, "The Hobbit" });

            migrationBuilder.CreateIndex(
                name: "IX_BookEntity_PersonEntityId",
                table: "BookEntity",
                column: "PersonEntityId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BookEntity");

            migrationBuilder.DropTable(
                name: "PersonEntity");
        }
    }
}
