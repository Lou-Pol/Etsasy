using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Etsasy.Migrations
{
    /// <inheritdoc />
    public partial class CréationBDD : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsComplete",
                table: "TodoItems");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "TodoItems");

            migrationBuilder.RenameColumn(
                name: "Secret",
                table: "TodoItems",
                newName: "Description");

            migrationBuilder.AddColumn<int>(
                name: "Categorie",
                table: "TodoItems",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Nom",
                table: "TodoItems",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "Prix",
                table: "TodoItems",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Categorie",
                table: "TodoItems");

            migrationBuilder.DropColumn(
                name: "Nom",
                table: "TodoItems");

            migrationBuilder.DropColumn(
                name: "Prix",
                table: "TodoItems");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "TodoItems",
                newName: "Secret");

            migrationBuilder.AddColumn<bool>(
                name: "IsComplete",
                table: "TodoItems",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "TodoItems",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
