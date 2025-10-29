using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PSchool.Core.Migrations
{
    /// <inheritdoc />
    public partial class fixMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Siblings",
                table: "Parents",
                newName: "Children");

            migrationBuilder.AddColumn<int>(
                name: "Siblings",
                table: "Students",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Siblings",
                table: "Students");

            migrationBuilder.RenameColumn(
                name: "Children",
                table: "Parents",
                newName: "Siblings");
        }
    }
}
