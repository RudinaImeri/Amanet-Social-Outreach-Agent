using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Amanet.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "search_queries",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    query_text = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    created_at_utc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_search_queries", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "social_posts",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    search_query_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    platform = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    post_text = table.Column<string>(type: "nvarchar(max)", maxLength: 10000, nullable: false),
                    source_reference = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    published_at_utc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    collected_at_utc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    is_sample_data = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_social_posts", x => x.id);
                    table.ForeignKey(
                        name: "FK_social_posts_search_queries_search_query_id",
                        column: x => x.search_query_id,
                        principalTable: "search_queries",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "life_event_analyses",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    social_post_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    life_event_type = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    confidence = table.Column<decimal>(type: "decimal(18,10)", nullable: false),
                    rationale = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    analyzed_at_utc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_life_event_analyses", x => x.id);
                    table.CheckConstraint("ck_life_event_analyses_confidence", "confidence >= 0 AND confidence <= 1");
                    table.ForeignKey(
                        name: "FK_life_event_analyses_social_posts_social_post_id",
                        column: x => x.social_post_id,
                        principalTable: "social_posts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "outreach_suggestions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    life_event_analysis_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    suggested_message = table.Column<string>(type: "nvarchar(max)", maxLength: 5000, nullable: false),
                    status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    reviewed_message = table.Column<string>(type: "nvarchar(max)", maxLength: 5000, nullable: true),
                    created_at_utc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    reviewed_at_utc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_outreach_suggestions", x => x.id);
                    table.ForeignKey(
                        name: "FK_outreach_suggestions_life_event_analyses_life_event_analysis_id",
                        column: x => x.life_event_analysis_id,
                        principalTable: "life_event_analyses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_life_event_analyses_life_event_type",
                table: "life_event_analyses",
                column: "life_event_type");

            migrationBuilder.CreateIndex(
                name: "IX_life_event_analyses_social_post_id",
                table: "life_event_analyses",
                column: "social_post_id");

            migrationBuilder.CreateIndex(
                name: "IX_outreach_suggestions_created_at_utc",
                table: "outreach_suggestions",
                column: "created_at_utc");

            migrationBuilder.CreateIndex(
                name: "IX_outreach_suggestions_life_event_analysis_id",
                table: "outreach_suggestions",
                column: "life_event_analysis_id");

            migrationBuilder.CreateIndex(
                name: "IX_outreach_suggestions_status",
                table: "outreach_suggestions",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_search_queries_created_at_utc",
                table: "search_queries",
                column: "created_at_utc");

            migrationBuilder.CreateIndex(
                name: "IX_search_queries_status",
                table: "search_queries",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_social_posts_platform_source_reference",
                table: "social_posts",
                columns: new[] { "platform", "source_reference" });

            migrationBuilder.CreateIndex(
                name: "IX_social_posts_search_query_id",
                table: "social_posts",
                column: "search_query_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "outreach_suggestions");

            migrationBuilder.DropTable(
                name: "life_event_analyses");

            migrationBuilder.DropTable(
                name: "social_posts");

            migrationBuilder.DropTable(
                name: "search_queries");
        }
    }
}
