using Microsoft.EntityFrameworkCore;
using StudyLanguage.Core.Entities;

namespace StudyLanguage.Infrastructure.Data;

/// <summary>
/// 應用程式資料庫上下文
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<LearningRecord> LearningRecords => Set<LearningRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 套用所有設定
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
