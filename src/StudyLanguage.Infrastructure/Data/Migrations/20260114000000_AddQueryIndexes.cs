using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudyLanguage.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddQueryIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 複合索引 1: (LangType, CreatedDate DESC) - 用於語言篩選 + 排序
            migrationBuilder.CreateIndex(
                name: "IX_LearningRecords_LangType_CreatedDate",
                table: "LearningRecords",
                columns: new[] { "LangType", "CreatedDate" },
                descending: new[] { false, true });

            // 複合索引 2: (PosTag, CreatedDate DESC) - 用於詞性篩選 + 排序
            migrationBuilder.CreateIndex(
                name: "IX_LearningRecords_PosTag_CreatedDate",
                table: "LearningRecords",
                columns: new[] { "PosTag", "CreatedDate" },
                descending: new[] { false, true });

            // 複合索引 3: (CreatedDate DESC) - 用於日期篩選 + 排序，支援全表分頁
            migrationBuilder.CreateIndex(
                name: "IX_LearningRecords_CreatedDate",
                table: "LearningRecords",
                column: "CreatedDate",
                descending: new[] { true });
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

            migrationBuilder.DropIndex(
                name: "IX_LearningRecords_CreatedDate",
                table: "LearningRecords");
        }
    }
}
