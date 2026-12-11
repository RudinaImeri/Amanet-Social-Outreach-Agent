using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Amanet.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddLifeEventAnalysisRelevantContext : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "relevant_context",
                table: "life_event_analyses",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: false,
                defaultValue: "Not recorded for this analysis.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "relevant_context",
                table: "life_event_analyses");
        }
    }
}
