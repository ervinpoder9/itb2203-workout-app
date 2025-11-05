using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WorkoutREST.Migrations
{
    /// <inheritdoc />
    public partial class AddIsFavoriteToWorkoutPlans : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsFavorite",
                table: "WorkoutPlans",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsFavorite",
                table: "WorkoutPlans");
        }
    }
}
