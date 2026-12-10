using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HaramainRide.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeoContent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GuideArticles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LanguageCode = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Summary = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Body = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IncludeInSitemap = table.Column<bool>(type: "bit", nullable: false),
                    IsPublished = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GuideArticles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SeoEntries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PageUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    LanguageCode = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    PageTitle = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: false),
                    MetaDescription = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: false),
                    CanonicalUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RobotsDirective = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    H1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OpenGraphTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OpenGraphDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OpenGraphImage = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SchemaJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IncludeInSitemap = table.Column<bool>(type: "bit", nullable: false),
                    IsPublished = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SeoEntries", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GuideArticles_LanguageCode_Slug",
                table: "GuideArticles",
                columns: new[] { "LanguageCode", "Slug" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SeoEntries_PageUrl_LanguageCode",
                table: "SeoEntries",
                columns: new[] { "PageUrl", "LanguageCode" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GuideArticles");

            migrationBuilder.DropTable(
                name: "SeoEntries");
        }
    }
}
