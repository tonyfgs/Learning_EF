using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StubbedContextLib.Migrations
{
    /// <inheritdoc />
    public partial class aze : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookEntity_PersonEntity_PersonEntityId",
                table: "BookEntity");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PersonEntity",
                table: "PersonEntity");

            migrationBuilder.DropPrimaryKey(
                name: "PK_BookEntity",
                table: "BookEntity");

            migrationBuilder.RenameTable(
                name: "PersonEntity",
                newName: "PersonsSet");

            migrationBuilder.RenameTable(
                name: "BookEntity",
                newName: "BooksSet");

            migrationBuilder.RenameIndex(
                name: "IX_BookEntity_PersonEntityId",
                table: "BooksSet",
                newName: "IX_BooksSet_PersonEntityId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PersonsSet",
                table: "PersonsSet",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_BooksSet",
                table: "BooksSet",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BooksSet_PersonsSet_PersonEntityId",
                table: "BooksSet",
                column: "PersonEntityId",
                principalTable: "PersonsSet",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BooksSet_PersonsSet_PersonEntityId",
                table: "BooksSet");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PersonsSet",
                table: "PersonsSet");

            migrationBuilder.DropPrimaryKey(
                name: "PK_BooksSet",
                table: "BooksSet");

            migrationBuilder.RenameTable(
                name: "PersonsSet",
                newName: "PersonEntity");

            migrationBuilder.RenameTable(
                name: "BooksSet",
                newName: "BookEntity");

            migrationBuilder.RenameIndex(
                name: "IX_BooksSet_PersonEntityId",
                table: "BookEntity",
                newName: "IX_BookEntity_PersonEntityId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PersonEntity",
                table: "PersonEntity",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_BookEntity",
                table: "BookEntity",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BookEntity_PersonEntity_PersonEntityId",
                table: "BookEntity",
                column: "PersonEntityId",
                principalTable: "PersonEntity",
                principalColumn: "Id");
        }
    }
}
