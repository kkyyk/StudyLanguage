# Data Model: 歷史紀錄增強功能

**Feature**: 002-history-records-enhancement  
**Date**: 2026-01-14  
**Status**: Complete

## Overview

本文件定義歷史紀錄增強功能所需的資料模型變更。主要新增分頁相關的領域模型與查詢參數 DTO，並定義資料庫索引策略。

---

## Existing Entities (No Changes)

### LearningRecord

既有實體，本功能不需修改結構，僅新增索引。

```csharp
// StudyLanguage.Core/Entities/LearningRecord.cs
namespace StudyLanguage.Core.Entities;

public class LearningRecord
{
    public Guid Id { get; set; }
    public LanguageType LangType { get; set; }      // 篩選欄位
    public EntryType EntryType { get; set; }
    public string Content { get; set; }             // 搜尋欄位
    public PartOfSpeech? PosTag { get; set; }       // 篩選欄位
    public string? Note { get; set; }               // 搜尋欄位
    public DateTime CreatedDate { get; set; }       // 排序/日期篩選欄位
    public DateTime ModifiedDate { get; set; }
}
```

---

## New Domain Models

### PagedResult\<T\>

泛型分頁結果包裝，位於 Core 層。

```csharp
// StudyLanguage.Core/Models/PagedResult.cs
namespace StudyLanguage.Core.Models;

/// <summary>
/// 分頁結果包裝
/// </summary>
/// <typeparam name="T">資料項目類型</typeparam>
public class PagedResult<T>
{
    /// <summary>
    /// 當頁資料項目
    /// </summary>
    public IReadOnlyList<T> Items { get; }
    
    /// <summary>
    /// 當前頁碼（從 1 開始）
    /// </summary>
    public int PageNumber { get; }
    
    /// <summary>
    /// 每頁筆數
    /// </summary>
    public int PageSize { get; }
    
    /// <summary>
    /// 總筆數
    /// </summary>
    public int TotalCount { get; }
    
    /// <summary>
    /// 總頁數
    /// </summary>
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    
    /// <summary>
    /// 是否有上一頁
    /// </summary>
    public bool HasPreviousPage => PageNumber > 1;
    
    /// <summary>
    /// 是否有下一頁
    /// </summary>
    public bool HasNextPage => PageNumber < TotalPages;
    
    public PagedResult(IReadOnlyList<T> items, int pageNumber, int pageSize, int totalCount)
    {
        Items = items;
        PageNumber = pageNumber;
        PageSize = pageSize;
        TotalCount = totalCount;
    }
}
```

### Validation Rules

| 屬性 | 規則 |
|------|------|
| PageNumber | >= 1 |
| PageSize | 20, 30, 40, 或 50 |
| Items | 不可為 null |

---

## New DTOs (API Layer)

### QueryParameters

查詢參數 DTO，用於接收前端篩選條件。

```csharp
// StudyLanguage.Api/DTOs/QueryParameters.cs
namespace StudyLanguage.Api.DTOs;

/// <summary>
/// 歷史紀錄查詢參數
/// </summary>
public class QueryParameters
{
    private const int DefaultPageSize = 20;
    private const int MaxPageSize = 50;
    private static readonly int[] AllowedPageSizes = { 20, 30, 40, 50 };
    
    /// <summary>
    /// 頁碼（從 1 開始，預設 1）
    /// </summary>
    public int Page { get; set; } = 1;
    
    private int _pageSize = DefaultPageSize;
    /// <summary>
    /// 每頁筆數（20/30/40/50，預設 20）
    /// </summary>
    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = AllowedPageSizes.Contains(value) ? value : DefaultPageSize;
    }
    
    /// <summary>
    /// 語言類型篩選（null = 全部）
    /// </summary>
    public LanguageType? LangType { get; set; }
    
    /// <summary>
    /// 詞性篩選（null = 全部，-1 = 無詞性/片語）
    /// </summary>
    /// <remarks>
    /// 使用 nullable int 而非 PartOfSpeech? 以支援「無詞性」選項（-1）
    /// </remarks>
    public int? PosTag { get; set; }
    
    /// <summary>
    /// 關鍵字搜尋（Content 與 Note 欄位模糊比對）
    /// </summary>
    public string? Keyword { get; set; }
    
    /// <summary>
    /// 日期篩選（只比對日期部分）
    /// </summary>
    public DateTime? Date { get; set; }
}
```

### PagedResultDto\<T\>

分頁結果回應 DTO。

```csharp
// StudyLanguage.Api/DTOs/PagedResultDto.cs
namespace StudyLanguage.Api.DTOs;

/// <summary>
/// 分頁結果回應 DTO
/// </summary>
/// <typeparam name="T">資料項目類型</typeparam>
public class PagedResultDto<T>
{
    /// <summary>
    /// 當頁資料項目
    /// </summary>
    public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();
    
    /// <summary>
    /// 當前頁碼
    /// </summary>
    public int PageNumber { get; set; }
    
    /// <summary>
    /// 每頁筆數
    /// </summary>
    public int PageSize { get; set; }
    
    /// <summary>
    /// 總筆數
    /// </summary>
    public int TotalCount { get; set; }
    
    /// <summary>
    /// 總頁數
    /// </summary>
    public int TotalPages { get; set; }
    
    /// <summary>
    /// 是否有上一頁
    /// </summary>
    public bool HasPreviousPage { get; set; }
    
    /// <summary>
    /// 是否有下一頁
    /// </summary>
    public bool HasNextPage { get; set; }
}
```

---

## Interface Extensions

### ILearningRecordRepository

新增分頁查詢方法。

```csharp
// StudyLanguage.Core/Interfaces/ILearningRecordRepository.cs
// 新增方法

/// <summary>
/// 分頁查詢學習紀錄
/// </summary>
/// <param name="page">頁碼（從 1 開始）</param>
/// <param name="pageSize">每頁筆數</param>
/// <param name="langType">語言類型篩選</param>
/// <param name="posTag">詞性篩選（-1 表示無詞性）</param>
/// <param name="keyword">關鍵字搜尋</param>
/// <param name="date">日期篩選</param>
/// <returns>分頁結果</returns>
Task<PagedResult<LearningRecord>> GetPagedAsync(
    int page,
    int pageSize,
    LanguageType? langType = null,
    int? posTag = null,
    string? keyword = null,
    DateTime? date = null);
```

### ILearningRecordService

新增分頁查詢方法。

```csharp
// StudyLanguage.Core/Interfaces/ILearningRecordService.cs
// 新增方法

/// <summary>
/// 分頁查詢學習紀錄
/// </summary>
Task<PagedResult<LearningRecord>> GetPagedAsync(
    int page,
    int pageSize,
    LanguageType? langType = null,
    int? posTag = null,
    string? keyword = null,
    DateTime? date = null);
```

---

## Database Indexes

### New Indexes (Migration)

```csharp
// StudyLanguage.Infrastructure/Data/Migrations/*_AddQueryIndexes.cs
namespace StudyLanguage.Infrastructure.Data.Migrations;

public partial class AddQueryIndexes : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // 語言 + 建立日期複合索引（支援語言篩選 + 排序）
        migrationBuilder.CreateIndex(
            name: "IX_LearningRecords_LangType_CreatedDate",
            table: "LearningRecords",
            columns: new[] { "LangType", "CreatedDate" });
        
        // 詞性索引（支援詞性篩選）
        migrationBuilder.CreateIndex(
            name: "IX_LearningRecords_PosTag",
            table: "LearningRecords",
            column: "PosTag");
        
        // 建立日期索引（支援日期篩選與排序）
        migrationBuilder.CreateIndex(
            name: "IX_LearningRecords_CreatedDate",
            table: "LearningRecords",
            column: "CreatedDate",
            descending: new[] { true });
    }
    
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex("IX_LearningRecords_LangType_CreatedDate", "LearningRecords");
        migrationBuilder.DropIndex("IX_LearningRecords_PosTag", "LearningRecords");
        migrationBuilder.DropIndex("IX_LearningRecords_CreatedDate", "LearningRecords");
    }
}
```

### Index Strategy Summary

| 索引名稱 | 欄位 | 用途 | FR 對應 |
|----------|------|------|---------|
| `IX_LearningRecords_LangType_CreatedDate` | LangType, CreatedDate | 語言篩選 + 排序 | FR-001 |
| `IX_LearningRecords_PosTag` | PosTag | 詞性篩選 | FR-002 |
| `IX_LearningRecords_CreatedDate` | CreatedDate DESC | 日期篩選 + 排序 | FR-007 |

> **Note**: 關鍵字搜尋使用 `LIKE '%keyword%'`，無法有效使用 B-tree 索引。考量 10K 筆資料規模，直接掃描可接受（SC-002: ≤2 秒）。

---

## State Transitions

本功能為查詢功能，不涉及實體狀態變更。

---

## Mapping Summary

| 來源 | 目標 | 轉換邏輯 |
|------|------|----------|
| `PagedResult<LearningRecord>` | `PagedResultDto<LearningRecordDto>` | Items 逐一轉為 LearningRecordDto |
| `QueryParameters` | Repository 方法參數 | 直接傳遞，PageSize 自動校正 |

---

## Entity Relationship Diagram

```
┌─────────────────────────────────────────────────────────────────┐
│                        LearningRecord                           │
├─────────────────────────────────────────────────────────────────┤
│ PK: Id (Guid)                                                   │
│ ─────────────────────────────────────────────────────────────── │
│ LangType: LanguageType (EN=0, JP=1)          ← 篩選             │
│ EntryType: EntryType (Word=0, Phrase=1, Grammar=2)              │
│ Content: string (max 500)                     ← 搜尋            │
│ PosTag: PartOfSpeech? (Noun=0, Verb=1, ...)   ← 篩選            │
│ Note: string? (max 2000)                      ← 搜尋            │
│ CreatedDate: DateTime                         ← 篩選/排序       │
│ ModifiedDate: DateTime                                          │
├─────────────────────────────────────────────────────────────────┤
│ Indexes:                                                        │
│ ├─ IX_LearningRecords_LangType_CreatedDate                      │
│ ├─ IX_LearningRecords_PosTag                                    │
│ └─ IX_LearningRecords_CreatedDate (DESC)                        │
└─────────────────────────────────────────────────────────────────┘
```

---

## Files to Create/Modify

| 檔案 | 動作 | 說明 |
|------|------|------|
| `StudyLanguage.Core/Models/PagedResult.cs` | ✨ 新增 | 泛型分頁結果 |
| `StudyLanguage.Api/DTOs/QueryParameters.cs` | ✨ 新增 | 查詢參數 DTO |
| `StudyLanguage.Api/DTOs/PagedResultDto.cs` | ✨ 新增 | 分頁結果 DTO |
| `StudyLanguage.Core/Interfaces/ILearningRecordRepository.cs` | 🔧 修改 | 新增 GetPagedAsync |
| `StudyLanguage.Core/Interfaces/ILearningRecordService.cs` | 🔧 修改 | 新增 GetPagedAsync |
| `StudyLanguage.Infrastructure/Data/Migrations/*_AddQueryIndexes.cs` | ✨ 新增 | 索引 Migration |
