using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentMangementSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddResultStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ResultStatus",
                table: "Students",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ResultStatus",
                table: "Students");
        }
    }
}
