using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Project_Tracker.Migrations
{
    /// <inheritdoc />
    public partial class AddIsArchivedToProfessors : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsArchived",
                table: "Professors",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsArchived",
                table: "Professors");
        }
    }
}
