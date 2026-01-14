# Implementation Plan: 歷史紀錄增強功能

**Branch**: `002-history-records-enhancement` | **Date**: 2026-01-14 | **Spec**: [spec.md](spec.md)
**Input**: Feature specification from `/specs/002-history-records-enhancement/spec.md`

**Note**: This template is filled in by the `/speckit.plan` command. See `.specify/templates/commands/plan.md` for the execution workflow.

## Summary

為歷史紀錄頁面新增進階篩選與分頁功能。主要需求包括：語言篩選（EN/JP/全部）、詞性篩選（包含「無詞性」選項）、關鍵字搜尋（手動觸發）、分頁功能（預設 20 筆，可調整至 30/40/50）。系統明確禁止使用快取，必須即時查詢資料庫，並透過索引優化確保效能（10,000 筆紀錄下 ≤2 秒）。

技術方案：擴充現有 Repository/Service 層，新增 `PagedResult<T>` 包裝分頁結果，Controller 新增複合查詢端點，前端 RecordList 組件新增篩選 UI 與分頁控制項。

## Technical Context

**Language/Version**: C# 12 / .NET 8.0  
**Primary Dependencies**: ASP.NET Core 8.0、Entity Framework Core 8.0、Vue.js 3 (CDN/無 build)  
**Storage**: SQLite（開發）/ SQL Server（生產），EF Core ORM  
**Testing**: xUnit + FluentAssertions + Moq（42/42 通過）  
**Target Platform**: Web（跨平台瀏覽器）
**Project Type**: Web application（ASP.NET Core SPA + Vue.js 前端）  
**Performance Goals**: 10,000 筆紀錄下任何組合篩選查詢 ≤2 秒、單一篩選切換 ≤1 秒  
**Constraints**: 明確禁止快取、必須即時查詢、分頁 20-50 筆/頁  
**Scale/Scope**: 單一使用者應用、預估長期累積 10,000+ 筆紀錄

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Gate | Status | Evidence |
|------|--------|----------|
| I. Clarity Over Cleverness | ✅ PASS | 擴充現有 Repository pattern，無複雜抽象，命名清晰（`PagedResult<T>`、`GetPagedAsync`） |
| II. TDD — NON-NEGOTIABLE | ✅ PASS | 將遵循 Red→Green→Refactor，先寫 Contract/Unit 測試再實作 |
| III. Structured Observability | ✅ PASS | 沿用 Serilog 結構化日誌，新端點加入查詢參數 logging |
| IV. Minimum Viable Complexity | ✅ PASS | 使用 DB LIKE 查詢而非 Elasticsearch，簡單分頁而非無限滾動 |
| V. Library-First Architecture | ✅ PASS | 分頁邏輯在 Core/Infrastructure 層，無 Controller 耦合 |
| VI. Intent-Driven Development | ✅ PASS | 所有程式碼對應 US1-US5 與 FR-001~FR-011 |
| VII. Clean Architecture (KISS) | ✅ PASS | 依循現有 Controller→Service→Repository 分層，依賴向內 |

**Quality Gates Compliance**:
- ✅ 新程式碼必須有測試，覆蓋率不降低
- ✅ 所有程式碼通過 lint/format 檢查
- ✅ 新端點包含 logging
- ✅ PR 必須參照 US/FR 編號

## Project Structure

### Documentation (this feature)

```text
specs/002-history-records-enhancement/
├── plan.md              # 本檔案 (/speckit.plan 產出)
├── research.md          # Phase 0 產出
├── data-model.md        # Phase 1 產出
├── quickstart.md        # Phase 1 產出
├── contracts/           # Phase 1 產出
│   └── openapi.yaml     # 分頁查詢 API 規格
└── tasks.md             # Phase 2 產出 (/speckit.tasks)
```

### Source Code (repository root)

```text
# 既有專案結構（Clean Architecture）
src/
├── StudyLanguage.Api/           # Presentation Layer
│   ├── Controllers/
│   │   └── LearningRecordsController.cs  # 🔧 擴充: 新增分頁查詢端點
│   ├── DTOs/
│   │   ├── LearningRecordDto.cs
│   │   ├── QueryParameters.cs            # ✨ 新增: 查詢參數 DTO
│   │   └── PagedResultDto.cs             # ✨ 新增: 分頁結果 DTO
│   └── wwwroot/
│       └── js/
│           └── components/
│               └── RecordList.js         # 🔧 擴充: 篩選 UI + 分頁控制項
│
├── StudyLanguage.Core/          # Domain Layer
│   ├── Entities/
│   │   └── LearningRecord.cs             # 既有，無需修改
│   ├── Interfaces/
│   │   ├── ILearningRecordRepository.cs  # 🔧 擴充: 新增分頁查詢方法
│   │   └── ILearningRecordService.cs     # 🔧 擴充: 新增分頁查詢方法
│   └── Models/
│       └── PagedResult.cs                # ✨ 新增: 泛型分頁結果
│
└── StudyLanguage.Infrastructure/ # Infrastructure Layer
    ├── Data/
    │   └── Migrations/
    │       └── *_AddIndexes.cs           # ✨ 新增: 效能索引 Migration
    └── Repositories/
        └── LearningRecordRepository.cs   # 🔧 擴充: 實作分頁查詢

tests/
└── StudyLanguage.Tests/
    ├── Contract/
    │   └── LearningRecordsPagedQueryTests.cs  # ✨ 新增
    ├── Unit/
    │   ├── LearningRecordServicePagedTests.cs # ✨ 新增
    │   └── PagedResultTests.cs                # ✨ 新增（分頁計算邏輯）
    └── Integration/
        └── PagedQueryIntegrationTests.cs      # ✨ 新增
```

**Structure Decision**: 沿用既有 Clean Architecture 三層結構（Api/Core/Infrastructure）。新功能以「擴充現有檔案」為主，僅新增必要的 DTO、Model 與 Migration。前端維持 Vue.js 3 無 build 方式，擴充 RecordList.js 組件。

## Complexity Tracking

> Constitution Check 全部通過，無需違規項目理由說明。

此功能採用最簡方案：
- 分頁使用 EF Core Skip/Take，無額外套件
- 搜尋使用 DB LIKE，無 Elasticsearch
- 前端使用簡單分頁控制項，無複雜 UI 框架
