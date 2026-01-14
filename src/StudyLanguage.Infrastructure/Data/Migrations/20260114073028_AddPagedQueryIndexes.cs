using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudyLanguage.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPagedQueryIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_LearningRecords_LangType_CreatedDate",
                table: "LearningRecords",
                columns: new[] { "LangType", "CreatedDate" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "IX_LearningRecords_PosTag_CreatedDate",
                table: "LearningRecords",
                columns: new[] { "PosTag", "CreatedDate" },
                descending: new[] { false, true });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_LearningRecords_LangType_CreatedDate",
                table: "LearningRecords");

            migrationBuilder.DropIndex(
                name: "IX_LearningRecords_PosTag_CreatedDate",
                table: "LearningRecords");
        }
    }
}
