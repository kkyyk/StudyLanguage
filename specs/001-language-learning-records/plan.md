# Implementation Plan: 外文自主學習紀錄系統

**Branch**: `001-language-learning-records` | **Date**: 2026-01-12 | **Spec**: [spec.md](spec.md)
**Input**: Feature specification from `/specs/001-language-learning-records/spec.md`

## Summary

建立一個外文自主學習紀錄系統，協助繁體中文使用者記錄英日語單字、片語及文法。核心功能包含：即時去重檢查、歷程回溯查詢、CRUD 操作。採用 ASP.NET Core 8.0 Web API 作為後端，Vue.js 3（CDN 方式，無需 Vue CLI）作為前端 SPA，支援 SQLite（開發）和 MSSQL（Docker 部署）雙資料庫。

## Technical Context

**Language/Version**: C# 12 / .NET 8.0 (Backend), JavaScript ES6+ / Vue.js 3 (Frontend)  
**Primary Dependencies**: ASP.NET Core 8.0 Web API, Entity Framework Core 8.0, Vue.js 3 (CDN), Serilog  
**Storage**: SQLite (開發環境) / MSSQL (Docker 部署)，透過 EF Core 抽象層支援切換  
**Testing**: xUnit + FluentAssertions (Backend), Jest 或手動測試 (Frontend)  
**Target Platform**: Windows/Linux Server, Docker Container  
**Project Type**: Web Application (Frontend + Backend)  
**Performance Goals**: 去重檢查 < 1 秒, 歷史查詢 < 2 秒, 單日支援 100+ 筆紀錄  
**Constraints**: 離線可用（本地部署）, 繁體中文介面 (zh-TW), 無外部網路依賴  
**Scale/Scope**: 單人使用, 預估 10,000+ 筆紀錄長期累積

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Principle | Status | Evidence |
|-----------|--------|----------|
| I. Clarity Over Cleverness | ✅ PASS | 採用標準 Controller-Service-Repository 三層架構，命名遵循 .NET 慣例 |
| II. Test-Driven Development | ✅ PASS | xUnit 測試先行，Contract Tests 驗證 API 契約 |
| III. Structured Observability | ✅ PASS | Serilog 結構化日誌，Correlation ID 追蹤 |
| IV. Minimum Viable Complexity | ✅ PASS | 不使用 CQRS/MediatR 等過度設計，直接 Service 層處理 |
| V. Library-First Architecture | ✅ PASS | 核心邏輯封裝於 StudyLanguage.Core 類別庫 |
| VI. Intent-Driven Development | ✅ PASS | 每個 API 對應明確的 User Story (US1-US4) |
| VII. Clean Architecture (KISS) | ✅ PASS | 三層架構：API → Service → Repository，依賴注入 |

## Project Structure

### Documentation (this feature)

```text
specs/001-language-learning-records/
├── plan.md              # This file
├── research.md          # Phase 0 output
├── data-model.md        # Phase 1 output
├── quickstart.md        # Phase 1 output
├── contracts/           # Phase 1 output (OpenAPI specs)
└── tasks.md             # Phase 2 output (/speckit.tasks)
```

### Source Code (repository root)

```text
src/
├── StudyLanguage.Api/                 # ASP.NET Core 8.0 Web API 專案
│   ├── Controllers/                   # API Controllers (非 Minimal APIs)
│   │   └── LearningRecordsController.cs
│   ├── Program.cs                     # 應用程式進入點與 DI 配置
│   ├── appsettings.json              # 配置檔（含資料庫連線字串）
│   ├── appsettings.Development.json  # 開發環境配置 (SQLite)
│   └── wwwroot/                       # 靜態檔案（前端）
│       ├── index.html                 # SPA 進入點
│       ├── css/
│       │   └── app.css
│       └── js/
│           ├── app.js                 # Vue.js 主應用程式
│           └── components/            # Vue 組件
│               ├── RecordForm.js      # 新增/編輯紀錄表單
│               ├── RecordList.js      # 歷史紀錄列表
│               └── DatePicker.js      # 日期選取器
│
├── StudyLanguage.Core/                # 核心業務邏輯類別庫
│   ├── Entities/                      # 領域實體
│   │   └── LearningRecord.cs
│   ├── Enums/                         # 列舉定義
│   │   ├── LanguageType.cs
│   │   ├── EntryType.cs
│   │   └── PartOfSpeech.cs
│   ├── Interfaces/                    # 服務介面
│   │   └── ILearningRecordService.cs
│   └── Services/                      # 業務邏輯實作
│       └── LearningRecordService.cs
│
└── StudyLanguage.Infrastructure/      # 基礎設施層
    ├── Data/                          # 資料存取
    │   ├── AppDbContext.cs            # EF Core DbContext
    │   └── Repositories/
    │       └── LearningRecordRepository.cs
    ├── Logging/                       # 結構化日誌配置
    │   └── SerilogConfiguration.cs
    └── Migrations/                    # EF Core 資料庫遷移

tests/
└── StudyLanguage.Tests/              # 統一測試專案
    ├── Contract/                      # 契約測試 (API 回應格式)
    │   ├── LearningRecordsCreateTests.cs
    │   ├── LearningRecordsListTests.cs
    │   └── DuplicateCheckTests.cs
    ├── Services/                      # 服務層單元測試
    │   └── LearningRecordServiceTests.cs
    └── Integration/                   # 整合測試
        └── FullWidthCharacterTests.cs

docker/
├── Dockerfile                         # 多階段建置 (build → publish → runtime)
├── docker-compose.yml                 # MSSQL + API 組合 (Production)
├── docker-compose.override.yml        # 開發環境覆蓋配置
└── .dockerignore                      # Docker 忽略檔案
```

**Structure Decision**: 採用 Web Application 結構（Option 2 變體），前端整合於 `wwwroot` 靜態檔案目錄，後端分為三個專案（API、Core、Infrastructure）遵循 Clean Architecture。

## Complexity Tracking

> 無違反憲法的複雜度，此區塊為空。
