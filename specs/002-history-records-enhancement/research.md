# Research: 歷史紀錄增強功能

**Feature**: 002-history-records-enhancement  
**Date**: 2026-01-14  
**Status**: Complete

## Overview

本文件記錄 Phase 0 研究階段的技術決策與最佳實踐調查結果。由於 Technical Context 中無 NEEDS CLARIFICATION 項目（所有技術選型已在既有專案中確定），本階段主要聚焦於：

1. EF Core 分頁最佳實踐
2. 資料庫索引策略
3. 前端無 build Vue.js 分頁 UI 模式

---

## 1. EF Core 分頁最佳實踐

### Decision: 使用 Skip/Take + Count 分頁

**Rationale**: 
- EF Core 內建 `Skip()` 和 `Take()` 方法直接轉譯為 SQL `OFFSET`/`FETCH`
- 無需額外套件，符合「Minimum Viable Complexity」原則
- 對 SQLite 和 SQL Server 皆有良好支援

**Alternatives Considered**:
| 方案 | 優點 | 缺點 | 結論 |
|------|------|------|------|
| Skip/Take | 簡單、原生支援 | 大資料集 OFFSET 效能較差 | ✅ 採用（10K 筆規模可接受） |
| Keyset Pagination | 大資料集效能佳 | 實作複雜、需額外欄位 | ❌ 過度設計 |
| 第三方套件（如 X.PagedList） | 功能豐富 | 增加依賴 | ❌ 不符簡化原則 |

**Implementation Pattern**:
```csharp
// Repository 層
public async Task<PagedResult<T>> GetPagedAsync(QueryParameters parameters)
{
    var query = BuildQuery(parameters); // 套用篩選條件
    
    var totalCount = await query.CountAsync();
    var items = await query
        .OrderByDescending(x => x.CreatedDate)
        .Skip((parameters.Page - 1) * parameters.PageSize)
        .Take(parameters.PageSize)
        .ToListAsync();
    
    return new PagedResult<T>(items, parameters.Page, parameters.PageSize, totalCount);
}
```

---

## 2. 資料庫索引策略

### Decision: 建立複合索引於高頻查詢欄位

**Rationale**:
- 篩選條件為 `LangType`、`PosTag`、`Content`（LIKE）、`CreatedDate`
- 複合索引可加速多條件 AND 查詢
- 10,000 筆紀錄下預期效能提升 5-10 倍

**Index Design**:

| 索引名稱 | 欄位 | 用途 |
|----------|------|------|
| `IX_LearningRecords_LangType_CreatedDate` | (LangType, CreatedDate DESC) | 語言篩選 + 排序 |
| `IX_LearningRecords_PosTag` | (PosTag) | 詞性篩選 |
| `IX_LearningRecords_Content` | (Content) | 關鍵字搜尋（LIKE 前綴無法使用，但可加速完整比對） |

**Alternatives Considered**:
| 方案 | 優點 | 缺點 | 結論 |
|------|------|------|------|
| 複合索引 | 平衡讀寫效能 | 需維護索引 | ✅ 採用 |
| 全文索引 (Full-Text) | LIKE 效能佳 | SQLite 不支援、複雜度高 | ❌ 不適用 |
| 無索引 | 無維護成本 | 效能無法達標 | ❌ 不可行 |

**Migration 範例**:
```csharp
migrationBuilder.CreateIndex(
    name: "IX_LearningRecords_LangType_CreatedDate",
    table: "LearningRecords",
    columns: new[] { "LangType", "CreatedDate" },
    descending: new[] { false, true });
```

---

## 3. 前端無 build Vue.js 分頁 UI 模式

### Decision: 簡單分頁控制項（上/下頁 + 頁碼輸入）

**Rationale**:
- 符合 spec 中的 Clarification 決策
- 無需複雜的 pagination 套件
- 與既有 RadioGroup、DatePicker 組件風格一致

**Alternatives Considered**:
| 方案 | 優點 | 缺點 | 結論 |
|------|------|------|------|
| 簡單分頁 | 開發快、易維護 | 功能較少 | ✅ 採用 |
| 完整頁碼列表 | UX 較佳 | 實作複雜 | ❌ 過度設計 |
| 無限滾動 | 現代體驗 | 難以定位、不適合篩選場景 | ❌ 不適用 |

**UI Components**:
```
┌─────────────────────────────────────────────────────────────┐
│ 篩選區                                                       │
│ ┌──────────┐ ┌──────────┐ ┌────────────────┐ ┌────────────┐ │
│ │ 語言 ▼   │ │ 詞性 ▼   │ │ 關鍵字________ │ │ 🔍 搜尋   │ │
│ └──────────┘ └──────────┘ └────────────────┘ └────────────┘ │
│                                              [清除全部篩選]  │
├─────────────────────────────────────────────────────────────┤
│ 顯示 1-20 筆，共 156 筆                      每頁 [20 ▼] 筆  │
├─────────────────────────────────────────────────────────────┤
│ [紀錄列表...]                                               │
├─────────────────────────────────────────────────────────────┤
│           [◀ 上一頁] 第 [1] 頁，共 8 頁 [下一頁 ▶]          │
└─────────────────────────────────────────────────────────────┘
```

---

## 4. 關鍵字搜尋實作

### Decision: 資料庫 LIKE 查詢 + 參數化

**Rationale**:
- 資料量 10K 筆，LIKE `%keyword%` 效能可接受
- EF Core 自動參數化防止 SQL Injection
- 不區分大小寫使用 `ToLower()` 或資料庫 Collation

**Implementation**:
```csharp
if (!string.IsNullOrWhiteSpace(keyword))
{
    var lowerKeyword = keyword.ToLower();
    query = query.Where(r => 
        r.Content.ToLower().Contains(lowerKeyword) || 
        (r.Note != null && r.Note.ToLower().Contains(lowerKeyword)));
}
```

**Alternatives Considered**:
| 方案 | 優點 | 缺點 | 結論 |
|------|------|------|------|
| EF Core LIKE | 簡單、安全 | 效能受限 | ✅ 採用 |
| Elasticsearch | 高效能全文搜尋 | 架構複雜、部署成本 | ❌ Out of Scope |
| 前端過濾 | 無後端負擔 | 無法處理大資料集 | ❌ 不適用 |

---

## 5. 無快取策略驗證

### Decision: 明確禁止所有層級快取

**Rationale**:
- 使用者需求明確禁止快取
- 多裝置/多分頁同步操作場景
- 透過索引優化彌補即時查詢效能

**Implementation**:
- Repository: 不使用 `AsNoTracking().AsSplitQuery()` 等快取相關設定
- Controller: 不設定 `ResponseCache`
- 前端: 每次操作重新 fetch，不使用 localStorage 快取

---

## Summary

| 研究項目 | 決策 | 理由 |
|----------|------|------|
| 分頁方式 | EF Core Skip/Take | 簡單、原生支援、10K 規模足夠 |
| 索引策略 | 複合索引 (LangType, CreatedDate) + (PosTag) | 平衡讀寫效能 |
| 搜尋方式 | DB LIKE 查詢 | 符合簡化原則、安全 |
| 分頁 UI | 簡單分頁控制項 | 符合 Clarification 決策 |
| 快取策略 | 完全禁止 | 使用者明確需求 |

**所有 NEEDS CLARIFICATION 項目已解決**: 無（Technical Context 完整）

**Ready for Phase 1: Design & Contracts** ✅
