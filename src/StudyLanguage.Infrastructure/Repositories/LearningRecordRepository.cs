using Microsoft.EntityFrameworkCore;
using StudyLanguage.Core.Entities;
using StudyLanguage.Core.Enums;
using StudyLanguage.Core.Interfaces;
using StudyLanguage.Core.Models;
using StudyLanguage.Infrastructure.Data;

namespace StudyLanguage.Infrastructure.Repositories;

/// <summary>
/// 學習紀錄 Repository 實作
/// </summary>
public class LearningRecordRepository : ILearningRecordRepository
{
    private readonly AppDbContext _context;

    public LearningRecordRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<LearningRecord>> GetAllAsync(
        DateTime? date = null,
        LanguageType? langType = null,
        EntryType? entryType = null)
    {
        var query = _context.LearningRecords.AsQueryable();

        // 日期篩選（只比對日期部分）
        if (date.HasValue)
        {
            var dateOnly = date.Value.Date;
            var nextDay = dateOnly.AddDays(1);
            query = query.Where(r => r.CreatedDate >= dateOnly && r.CreatedDate < nextDay);
        }

        // 語言類型篩選
        if (langType.HasValue)
        {
            query = query.Where(r => r.LangType == langType.Value);
        }

        // 紀錄類別篩選
        if (entryType.HasValue)
        {
            query = query.Where(r => r.EntryType == entryType.Value);
        }

        return await query
            .OrderByDescending(r => r.CreatedDate)
            .ToListAsync();
    }

    public async Task<LearningRecord?> GetByIdAsync(Guid id)
    {
        return await _context.LearningRecords.FindAsync(id);
    }

    public async Task<LearningRecord> AddAsync(LearningRecord record)
    {
        _context.LearningRecords.Add(record);
        await _context.SaveChangesAsync();
        return record;
    }

    public async Task UpdateAsync(LearningRecord record)
    {
        _context.LearningRecords.Update(record);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var record = await GetByIdAsync(id);
        if (record != null)
        {
            _context.LearningRecords.Remove(record);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<LearningRecord?> CheckDuplicateAsync(
        string content,
        LanguageType langType,
        Guid? excludeId = null)
    {
        var query = _context.LearningRecords
            .Where(r => r.LangType == langType && r.Content.ToLower() == content.ToLower());

        if (excludeId.HasValue)
        {
            query = query.Where(r => r.Id != excludeId.Value);
        }

        return await query.FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<DateTime>> GetRecordDatesAsync(LanguageType? langType = null)
    {
        var query = _context.LearningRecords.AsQueryable();

        if (langType.HasValue)
        {
            query = query.Where(r => r.LangType == langType.Value);
        }

        return await query
            .Select(r => r.CreatedDate.Date)
            .Distinct()
            .OrderByDescending(d => d)
            .ToListAsync();
    }

    public async Task<PagedResult<LearningRecord>> GetPagedAsync(
        string? langType = null,
        int? posTag = null,
        string? keyword = null,
        DateTime? date = null,
        int pageNumber = 1,
        int pageSize = 20)
    {
        // 驗證參數
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1 || pageSize > 50) pageSize = 20;

        var query = _context.LearningRecords.AsNoTracking().AsQueryable();

        // 語言類型篩選（將字串轉換為 LanguageType enum）
        if (!string.IsNullOrEmpty(langType))
        {
            if (Enum.TryParse<LanguageType>(langType, ignoreCase: true, out var langTypeEnum))
            {
                query = query.Where(r => r.LangType == langTypeEnum);
            }
        }

        // 詞性篩選（-1 表示無詞性/片語，即 PosTag == null）
        if (posTag.HasValue)
        {
            if (posTag == -1)
            {
                // 無詞性/片語
                query = query.Where(r => r.PosTag == null);
            }
            else
            {
                // 特定詞性，將 int 轉換為 PartOfSpeech enum
                var posTagEnum = (PartOfSpeech)posTag.Value;
                query = query.Where(r => r.PosTag == posTagEnum);
            }
        }

        // 關鍵字搜尋（模糊比對 Content 或 Note）
        if (!string.IsNullOrEmpty(keyword))
        {
            var searchKeyword = keyword.Trim();
            query = query.Where(r =>
                r.Content.Contains(searchKeyword) ||
                (r.Note != null && r.Note.Contains(searchKeyword)));
        }

        // 日期篩選（只比對日期部分）
        if (date.HasValue)
        {
            var dateOnly = date.Value.Date;
            var nextDay = dateOnly.AddDays(1);
            query = query.Where(r => r.CreatedDate >= dateOnly && r.CreatedDate < nextDay);
        }

        // 取得總筆數（在分頁前計算）
        var totalCount = await query.CountAsync();

        // 應用排序與分頁
        var items = await query
            .OrderByDescending(r => r.CreatedDate)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<LearningRecord>(items, totalCount, pageNumber, pageSize);
    }}