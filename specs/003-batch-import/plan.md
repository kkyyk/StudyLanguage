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
- **前端介面**：批次匯入表單（US6）、結果展示（US7）、格式範例（US8）

技術方案：
- **後端**：✅ 已完成 - 新增解析服務與 API 端點
- **前端**：待實作 - 延續既有 Vue.js 3 無 build 架構，新增 `BatchImportForm.js` 組件

## Technical Context

### 後端（✅ 已完成）

**Language/Version**: C# / .NET 8.0  
**Primary Dependencies**: ASP.NET Core 8, Entity Framework Core 8  
**Storage**: SQLite（開發）/ SQL Server（生產）- 使用既有 EF Core 設定  
**Testing**: xUnit + FluentAssertions（既有測試框架）  
**Target Platform**: Windows/Linux Server（Docker 支援）  
**Project Type**: Web application（ASP.NET Core SPA，前端 Vue.js 3 無 build）  
**Performance Goals**: 100 筆紀錄在 30 秒內完成匯入（SC-001）  
**Constraints**: Content ≤ 500 字元、Note ≤ 2000 字元（既有限制）  
**Scale/Scope**: 單次匯入 50-100 筆紀錄

### 前端（待實作）

**Language/Version**: JavaScript ES6+ (Vue.js 3 無 build、本地載入)  
**Primary Dependencies**: Vue.js 3 (本地)、既有 constants.js、RadioGroup.js  
**Storage**: N/A（前端不直接存取資料庫，透過 API 操作）  
**Testing**: 手動測試（沿用既有前端模式，無自動化測試）  
**Target Platform**: 現代瀏覽器（Chrome, Firefox, Edge, Safari）  
**Performance Goals**: 匯入結果在 API 回應後 1 秒內顯示（SC-102）  
**Constraints**: 遵循既有 Vue Options API 風格、全域組件註冊模式  
**Scale/Scope**: 單一頁面組件，預計 300-400 行 JavaScript

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Principle | Status | Evidence |
|-----------|--------|----------|
| I. Clarity Over Cleverness | ✅ PASS | 解析邏輯使用清晰的正規表達式，命名明確表達意圖 |
| II. Test-Driven Development | ✅ PASS | 新增 Contract/Service/Integration 測試，遵循 Red→Green→Refactor |
| III. Structured Observability | ✅ PASS | 複用既有 ILogger 模式，記錄匯入操作與結果 |
| IV. Minimum Viable Complexity | ✅ PASS | 僅新增必要元件：1 Parser、1 Service、1 Controller endpoint、DTOs |
| V. Library-First Architecture | ✅ PASS | Parser 為獨立可測試服務，無 upward dependencies |
| VI. Intent-Driven Development | ✅ PASS | 所有程式碼對應 spec.md 中的 FR-001~FR-013（後端）、FR-101~FR-114（前端） |
| VII. Clean Architecture (KISS) | ✅ PASS | 依循既有 Core→Infrastructure→Api 分層，interface-driven；前端組件獨立、僅 UI 與 API 呼叫 |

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

#### 後端（✅ 已完成）

```text
src/
├── StudyLanguage.Core/
│   ├── Interfaces/
│   │   ├── ILearningRecordService.cs     # 既有
│   │   └── IBatchImportService.cs        # ✅ 新增：批次匯入服務介面
│   └── Models/
│       ├── BatchImportRequest.cs         # ✅ 新增：匯入請求模型
│       ├── BatchImportResult.cs          # ✅ 新增：匯入結果模型
│       └── ParsedRecord.cs               # ✅ 新增：解析後紀錄模型
│
├── StudyLanguage.Infrastructure/
│   └── Services/
│       ├── LearningRecordService.cs      # 既有，不異動
│       ├── BatchImportService.cs         # ✅ 新增：批次匯入服務
│       └── RecordParser.cs               # ✅ 新增：解析器
│
└── StudyLanguage.Api/
    ├── Controllers/
    │   └── LearningRecordsController.cs  # ✅ 既有，新增 POST /batch-import endpoint
    └── DTOs/
        ├── BatchImportRequestDto.cs      # ✅ 新增
        └── BatchImportResultDto.cs       # ✅ 新增

tests/
└── StudyLanguage.Tests/
    ├── Contract/
    │   └── BatchImportContractTests.cs   # ✅ 新增：API 契約測試
    ├── Services/
    │   ├── BatchImportServiceTests.cs    # ✅ 新增：服務邏輯測試
    │   └── RecordParserTests.cs          # ✅ 新增：解析器測試
    └── Integration/
        └── BatchImportIntegrationTests.cs # ✅ 新增：整合測試
```

#### 前端（待實作）

```text
src/StudyLanguage.Api/wwwroot/
├── index.html                              # 修改：新增批次匯入頁籤區塊
├── css/
│   └── styles.css                          # 修改：新增批次匯入相關樣式
└── js/
    ├── app.js                              # 修改：新增 activeTab='import' 處理、註冊組件、事件處理
    ├── constants.js                        # 不變：複用既有 LANG_OPTIONS、ENTRY_TYPE_OPTIONS
    └── components/
        ├── NavTabs.js                      # 修改：新增「批次匯入」頁籤按鈕
        └── BatchImportForm.js              # 新增：批次匯入表單組件（含結果展示）
```

**Structure Decision**: 沿用既有 Clean Architecture 三層架構（Core/Infrastructure/Api），新增元件遵循相同模式。不建立新專案，僅在既有專案中新增檔案。前端延續 Vue.js 3 無 build 架構，新增單一組件整合至既有頁面。

## Complexity Tracking

> 無違反項目，不需填寫。

---

## 前端設計（Phase 1 補充）

### 組件設計：BatchImportForm.js

**Props**: 無（獨立運作）

**Emits**: 
- `import-completed`: 匯入完成時通知父層（用於重新載入日期選擇器）

**Data**:
```javascript
{
  // 表單狀態
  content: '',           // 多行文字輸入
  langType: 0,           // 0=EN, 1=JP
  entryType: 0,          // 0=Word, 1=Phrase, 2=Grammar
  
  // UI 狀態
  isImporting: false,    // 載入中
  showExamples: false,   // 顯示格式範例
  
  // 結果狀態
  result: null,          // API 回傳的 BatchImportResultDto
  error: null,           // API 錯誤訊息
  
  // 明細展開狀態
  duplicatesExpanded: false,
  failuresExpanded: false
}
```

**Computed**:
- `isFormValid`: content 不為空
- `lineCount`: 計算輸入行數（顯示用）
- `hasDuplicates`: result?.duplicateCount > 0
- `hasFailures`: result?.failedCount > 0

**Methods**:
- `submitImport()`: 呼叫 API、處理結果
- `resetForm()`: 清空表單與結果
- `toggleExamples()`: 切換範例顯示

### UI 佈局

```
┌─────────────────────────────────────────┐
│ ➕ 新增紀錄 │ 📋 歷史紀錄 │ 📥 批次匯入 │  ← NavTabs
└─────────────────────────────────────────┘

┌─────────────────────────────────────────┐
│ 📥 批次匯入學習紀錄                      │
│─────────────────────────────────────────│
│ 語言：  ○ 英文  ○ 日文                   │  ← RadioGroup (複用)
│─────────────────────────────────────────│
│ 類型：  ○ 單字  ○ 片語  ○ 文法           │  ← RadioGroup (複用)
│─────────────────────────────────────────│
│ 📝 內容（每行一筆紀錄）：                │
│ ┌───────────────────────────────────┐   │
│ │ belly n. 肚子                      │   │  ← textarea
│ │ apple n. 蘋果                      │   │
│ │ ...                                │   │
│ └───────────────────────────────────┘   │
│                              共 10 行    │
│─────────────────────────────────────────│
│ [💡 查看格式範例]                        │  ← 可展開
│─────────────────────────────────────────│
│        [ 📥 匯入 ]                       │  ← 主按鈕
└─────────────────────────────────────────┘

┌─────────────────────────────────────────┐
│ 📊 匯入結果                              │  ← 匯入後顯示
│─────────────────────────────────────────│
│ ✅ 成功：8 筆  ⚠️ 重複：2 筆  ❌ 失敗：1 筆│
│─────────────────────────────────────────│
│ ▼ 重複明細 (2)                          │  ← 自動展開（有重複時）
│   • belly → 已存在（2026-01-15）         │
│   • apple → 批次內重複                   │
│─────────────────────────────────────────│
│ ▼ 失敗明細 (1)                          │  ← 自動展開（有失敗時）
│   • Line 5: "超長內容..." → 內容超過500字│
└─────────────────────────────────────────┘
```

### API 整合

**Endpoint**: `POST /api/learningrecords/batch-import`

**Request Body**:
```json
{
  "content": "belly n. 肚子\napple n. 蘋果",
  "langType": 0,
  "defaultEntryType": 0
}
```

**Response** (200 OK):
```json
{
  "successCount": 8,
  "duplicateCount": 2,
  "failedCount": 1,
  "duplicates": [
    { "lineNumber": 2, "originalLine": "belly n. 肚子", "content": "belly", "reason": "已存在（2026-01-15）" }
  ],
  "failures": [
    { "lineNumber": 5, "originalLine": "...", "reason": "內容超過500字元" }
  ]
}
```

### 樣式需求（styles.css 新增）

```css
/* 批次匯入相關樣式 */
.batch-import-container { ... }
.batch-import-textarea { ... }
.import-result { ... }
.result-summary { ... }
.result-success { color: #27ae60; }
.result-warning { color: #f39c12; }
.result-error { color: #e74c3c; }
.result-details { ... }
.detail-item { ... }
```

---

## Phase 1 Constitution Re-Check

*Post-design verification after Phase 1 completion.*

| Principle | Status | Evidence |
|-----------|--------|----------|
| I. Clarity Over Cleverness | ✅ PASS | 設計文件清晰描述解析流程，API 契約明確；前端使用清晰 Options API |
| II. Test-Driven Development | ✅ READY | 後端已完成 Contract/Service/Integration 測試；前端沿用手動測試模式 |
| III. Structured Observability | ✅ PASS | 複用既有 ILogger，匯入結果包含完整追蹤資訊；前端 console.log 除錯 |
| IV. Minimum Viable Complexity | ✅ PASS | 後端僅新增 6 個檔案；前端僅新增 1 個組件 + 修改 4 個檔案 |
| V. Library-First Architecture | ✅ PASS | RecordParser 獨立可測；BatchImportForm 組件獨立、可複用 |
| VI. Intent-Driven Development | ✅ PASS | 所有設計對應 spec.md FR-001~FR-013（後端）、FR-101~FR-114（前端） |
| VII. Clean Architecture (KISS) | ✅ PASS | 遵循 Core→Infrastructure→Api 分層；前端組件僅 UI 與 API 呼叫 |

**All gates passed. Ready for Phase 2 (tasks generation).**

