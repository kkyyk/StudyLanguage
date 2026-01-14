# Quickstart: 歷史紀錄增強功能

**Feature**: 002-history-records-enhancement  
**Date**: 2026-01-14

## 概述

本指南說明如何實作歷史紀錄增強功能，包括分頁查詢、多條件篩選與前端 UI。

---

## 開發環境準備

### 先決條件

- .NET 8.0 SDK
- Node.js（僅用於 lint 工具，非必要）
- VS Code + C# Dev Kit 擴充套件

### 專案啟動

```powershell
# Clone & 進入專案
cd C:\Code\SELF\StudyLanguage

# 還原套件
dotnet restore

# 執行測試（確保既有功能正常）
dotnet test

# 啟動開發伺服器
cd src\StudyLanguage.Api
dotnet run
```

瀏覽器開啟 `http://localhost:5000` 確認系統正常運作。

---

## 實作步驟

### Step 1: 建立 Core 層 Model

建立 `PagedResult<T>` 泛型類別：

```csharp
// src/StudyLanguage.Core/Models/PagedResult.cs
namespace StudyLanguage.Core.Models;

public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; }
    public int PageNumber { get; }
    public int PageSize { get; }
    public int TotalCount { get; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPreviousPage => PageNumber > 1;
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

### Step 2: 擴充 Repository 介面

在 `ILearningRecordRepository` 新增方法：

```csharp
// 新增於 ILearningRecordRepository.cs
Task<PagedResult<LearningRecord>> GetPagedAsync(
    int page, int pageSize,
    LanguageType? langType = null,
    int? posTag = null,
    string? keyword = null,
    DateTime? date = null);
```

### Step 3: 實作 Repository 查詢

在 `LearningRecordRepository` 實作分頁查詢：

```csharp
public async Task<PagedResult<LearningRecord>> GetPagedAsync(
    int page, int pageSize,
    LanguageType? langType = null,
    int? posTag = null,
    string? keyword = null,
    DateTime? date = null)
{
    var query = _context.LearningRecords.AsQueryable();
    
    // 套用篩選條件
    if (langType.HasValue)
        query = query.Where(r => r.LangType == langType.Value);
    
    if (posTag.HasValue)
    {
        if (posTag == -1)
            query = query.Where(r => r.PosTag == null);
        else
            query = query.Where(r => (int?)r.PosTag == posTag);
    }
    
    if (!string.IsNullOrWhiteSpace(keyword))
    {
        var lowerKeyword = keyword.ToLower();
        query = query.Where(r => 
            r.Content.ToLower().Contains(lowerKeyword) ||
            (r.Note != null && r.Note.ToLower().Contains(lowerKeyword)));
    }
    
    if (date.HasValue)
    {
        var dateOnly = date.Value.Date;
        var nextDay = dateOnly.AddDays(1);
        query = query.Where(r => r.CreatedDate >= dateOnly && r.CreatedDate < nextDay);
    }
    
    // 計算總數
    var totalCount = await query.CountAsync();
    
    // 取得分頁資料
    var items = await query
        .OrderByDescending(r => r.CreatedDate)
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();
    
    return new PagedResult<LearningRecord>(items, page, pageSize, totalCount);
}
```

### Step 4: 建立 API DTOs

```csharp
// src/StudyLanguage.Api/DTOs/QueryParameters.cs
public class QueryParameters
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public LanguageType? LangType { get; set; }
    public int? PosTag { get; set; }
    public string? Keyword { get; set; }
    public DateTime? Date { get; set; }
}

// src/StudyLanguage.Api/DTOs/PagedResultDto.cs
public class PagedResultDto<T>
{
    public IEnumerable<T> Items { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
    public bool HasPreviousPage { get; set; }
    public bool HasNextPage { get; set; }
}
```

### Step 5: 新增 Controller 端點

```csharp
// 新增於 LearningRecordsController.cs
[HttpGet("paged")]
[ProducesResponseType(StatusCodes.Status200OK)]
public async Task<ActionResult<PagedResultDto<LearningRecordDto>>> GetLearningRecordsPaged(
    [FromQuery] QueryParameters parameters)
{
    _logger.LogInformation(
        "分頁查詢: Page={Page}, Size={Size}, Lang={Lang}, PosTag={PosTag}, Keyword={Keyword}",
        parameters.Page, parameters.PageSize, parameters.LangType, 
        parameters.PosTag, parameters.Keyword);
    
    var result = await _service.GetPagedAsync(
        parameters.Page,
        parameters.PageSize,
        parameters.LangType,
        parameters.PosTag,
        parameters.Keyword,
        parameters.Date);
    
    return Ok(new PagedResultDto<LearningRecordDto>
    {
        Items = result.Items.Select(MapToDto),
        PageNumber = result.PageNumber,
        PageSize = result.PageSize,
        TotalCount = result.TotalCount,
        TotalPages = result.TotalPages,
        HasPreviousPage = result.HasPreviousPage,
        HasNextPage = result.HasNextPage
    });
}
```

### Step 6: 建立資料庫索引 Migration

```powershell
cd src\StudyLanguage.Infrastructure
dotnet ef migrations add AddQueryIndexes
```

在 Migration 檔案中加入索引：

```csharp
migrationBuilder.CreateIndex(
    name: "IX_LearningRecords_LangType_CreatedDate",
    table: "LearningRecords",
    columns: new[] { "LangType", "CreatedDate" });

migrationBuilder.CreateIndex(
    name: "IX_LearningRecords_PosTag",
    table: "LearningRecords",
    column: "PosTag");
```

### Step 7: 更新前端 RecordList.js

在 RecordList.js 中新增篩選 UI 與分頁控制項，使用新的 `/api/learningrecords/paged` 端點。

---

## 測試

### 執行測試

```powershell
dotnet test --filter "FullyQualifiedName~Paged"
```

### 手動測試

1. 建立 50+ 筆測試資料
2. 驗證分頁控制項正確顯示
3. 測試各篩選條件組合
4. 確認搜尋結果正確

---

## 相關文件

- [spec.md](spec.md) - 功能規格
- [data-model.md](data-model.md) - 資料模型
- [contracts/openapi.yaml](contracts/openapi.yaml) - API 規格
- [research.md](research.md) - 技術研究
