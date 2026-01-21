# Implementation Plan: 批次匯入學習紀錄

**Branch**: `003-batch-import` | **Date**: 2026-01-21 | **Spec**: [spec.md](spec.md)
**Input**: Feature specification from `/specs/003-batch-import/spec.md`

## Summary

實作批次匯入學習紀錄功能，允許使用者提供 Markdown 格式的文字內容，系統解析後批次新增到資料庫。功能包含：
- 解析 `(內容) (詞性)? (中文意思)` 格式
- 支援全形/半形空格、詞性縮寫與中文
- Markdown 標題自動判斷 entryType
- 批次內與資料庫重複檢測
- 詳細的匯入結果摘要

技術方案：在既有架構上新增解析服務與 API 端點，不異動現有功能。

## Technical Context

**Language/Version**: C# / .NET 8.0  
**Primary Dependencies**: ASP.NET Core 8, Entity Framework Core 8  
**Storage**: SQLite（開發）/ SQL Server（生產）- 使用既有 EF Core 設定  
**Testing**: xUnit + FluentAssertions（既有測試框架）  
**Target Platform**: Windows/Linux Server（Docker 支援）  
**Project Type**: Web application（ASP.NET Core SPA，前端 Vue.js 3 無 build）  
**Performance Goals**: 100 筆紀錄在 30 秒內完成匯入（SC-001）  
**Constraints**: Content ≤ 500 字元、Note ≤ 2000 字元（既有限制）  
**Scale/Scope**: 單次匯入 50-100 筆紀錄

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Principle | Status | Evidence |
|-----------|--------|----------|
| I. Clarity Over Cleverness | ✅ PASS | 解析邏輯使用清晰的正規表達式，命名明確表達意圖 |
| II. Test-Driven Development | ✅ PASS | 新增 Contract/Service/Integration 測試，遵循 Red→Green→Refactor |
| III. Structured Observability | ✅ PASS | 複用既有 ILogger 模式，記錄匯入操作與結果 |
| IV. Minimum Viable Complexity | ✅ PASS | 僅新增必要元件：1 Parser、1 Service、1 Controller endpoint、DTOs |
| V. Library-First Architecture | ✅ PASS | Parser 為獨立可測試服務，無 upward dependencies |
| VI. Intent-Driven Development | ✅ PASS | 所有程式碼對應 spec.md 中的 FR-001~FR-013 |
| VII. Clean Architecture (KISS) | ✅ PASS | 依循既有 Core→Infrastructure→Api 分層，interface-driven |

**Quality Gates**:
- [x] 新功能需有測試（Contract + Service + Integration）
- [x] 新端點需有日誌與錯誤處理
- [x] PR 需參照 Feature 003 規格
- [x] 公開 API 需有 XML 文件

## Project Structure

### Documentation (this feature)

```text
specs/003-batch-import/
├── plan.md              # This file
├── research.md          # Phase 0: 解析規則研究
├── data-model.md        # Phase 1: 資料模型設計
├── quickstart.md        # Phase 1: 快速上手指南
├── contracts/           # Phase 1: API 契約
│   └── batch-import.yaml
└── tasks.md             # Phase 2: 任務清單
```

### Source Code (repository root)

```text
src/
├── StudyLanguage.Core/
│   ├── Interfaces/
│   │   ├── ILearningRecordService.cs     # 既有
│   │   └── IBatchImportService.cs        # 新增：批次匯入服務介面
│   └── Models/
│       ├── BatchImportRequest.cs         # 新增：匯入請求模型
│       ├── BatchImportResult.cs          # 新增：匯入結果模型
│       └── ParsedRecord.cs               # 新增：解析後紀錄模型
│
├── StudyLanguage.Infrastructure/
│   └── Services/
│       ├── LearningRecordService.cs      # 既有，不異動
│       ├── BatchImportService.cs         # 新增：批次匯入服務
│       └── RecordParser.cs               # 新增：解析器
│
└── StudyLanguage.Api/
    ├── Controllers/
    │   └── LearningRecordsController.cs  # 既有，新增 POST /batch-import endpoint
    └── DTOs/
        ├── BatchImportRequestDto.cs      # 新增
        └── BatchImportResultDto.cs       # 新增

tests/
└── StudyLanguage.Tests/
    ├── Contract/
    │   └── BatchImportContractTests.cs   # 新增：API 契約測試
    ├── Services/
    │   ├── BatchImportServiceTests.cs    # 新增：服務邏輯測試
    │   └── RecordParserTests.cs          # 新增：解析器測試
    └── Integration/
        └── BatchImportIntegrationTests.cs # 新增：整合測試
```

**Structure Decision**: 沿用既有 Clean Architecture 三層架構（Core/Infrastructure/Api），新增元件遵循相同模式。不建立新專案，僅在既有專案中新增檔案。

## Complexity Tracking

> 無違反項目，不需填寫。

---

## Phase 1 Constitution Re-Check

*Post-design verification after Phase 1 completion.*

| Principle | Status | Evidence |
|-----------|--------|----------|
| I. Clarity Over Cleverness | ✅ PASS | 設計文件清晰描述解析流程，API 契約明確 |
| II. Test-Driven Development | ✅ READY | 規劃了 Contract/Service/Integration 測試 |
| III. Structured Observability | ✅ PASS | 複用既有 ILogger，匯入結果包含完整追蹤資訊 |
| IV. Minimum Viable Complexity | ✅ PASS | 僅新增 6 個檔案，無過度抽象 |
| V. Library-First Architecture | ✅ PASS | RecordParser 獨立可測、無 upward dependencies |
| VI. Intent-Driven Development | ✅ PASS | 所有設計對應 spec.md FR-001~FR-013 |
| VII. Clean Architecture (KISS) | ✅ PASS | 遵循 Core→Infrastructure→Api 分層 |

**All gates passed. Ready for Phase 2 (tasks generation).**

