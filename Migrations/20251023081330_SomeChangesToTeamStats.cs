using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WorldCupPredictor.API.Migrations
{
    /// <inheritdoc />
    public partial class SomeChangesToTeamStats : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GoalsAgainst",
                table: "TeamStats");

            migrationBuilder.DropColumn(
                name: "GoalsFor",
                table: "TeamStats");

            migrationBuilder.AddColumn<double>(
                name: "Probability",
                table: "TeamStats",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Probability",
                table: "TeamStats");

            migrationBuilder.AddColumn<int>(
                name: "GoalsAgainst",
                table: "TeamStats",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "GoalsFor",
                table: "TeamStats",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
