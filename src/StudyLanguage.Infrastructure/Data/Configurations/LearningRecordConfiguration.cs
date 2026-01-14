using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudyLanguage.Core.Entities;

namespace StudyLanguage.Infrastructure.Data.Configurations;

/// <summary>
/// LearningRecord 實體的 EF Core 配置
/// </summary>
public class LearningRecordConfiguration : IEntityTypeConfiguration<LearningRecord>
{
    public void Configure(EntityTypeBuilder<LearningRecord> builder)
    {
        // 主鍵
        builder.HasKey(e => e.Id);

        // Content 欄位配置
        builder.Property(e => e.Content)
            .IsRequired()
            .HasMaxLength(500);

        // Note 欄位配置
        builder.Property(e => e.Note)
            .HasMaxLength(2000);

        // 列舉轉換為整數
        builder.Property(e => e.LangType)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(e => e.EntryType)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(e => e.PosTag)
            .HasConversion<int?>();

        // 時間戳記
        builder.Property(e => e.CreatedDate)
            .IsRequired();

        builder.Property(e => e.ModifiedDate)
            .IsRequired();

        // 索引：去重檢查（LangType + Content 唯一）
        builder.HasIndex(e => new { e.LangType, e.Content })
            .IsUnique()
            .HasDatabaseName("IX_LearningRecords_LangType_Content");

        // 索引：日期查詢（既有索引，保留原設計）
        builder.HasIndex(e => e.CreatedDate)
            .HasDatabaseName("IX_LearningRecords_CreatedDate");

        // 索引：語言類型 + 日期（分頁查詢優化 - US1, US5）
        builder.HasIndex(e => new { e.LangType, e.CreatedDate })
            .HasDatabaseName("IX_LearningRecords_LangType_CreatedDate")
            .IsDescending(false, true); // LangType ASC, CreatedDate DESC

        // 索引：詞性 + 日期（分頁查詢優化 - US4, US5）
        builder.HasIndex(e => new { e.PosTag, e.CreatedDate })
            .HasDatabaseName("IX_LearningRecords_PosTag_CreatedDate")
            .IsDescending(false, true); // PosTag ASC, CreatedDate DESC

        // 資料表名稱
        builder.ToTable("LearningRecords");
    }
}
