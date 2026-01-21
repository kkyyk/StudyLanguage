# 任務清單：批次匯入學習紀錄

**輸入文件**：`/specs/003-batch-import/` 設計文件  
**前置條件**：plan.md ✅、spec.md ✅、research.md ✅、data-model.md ✅、contracts/ ✅

**測試**：
- 後端：依據 Constitution 原則 II（TDD），遵循 Red → Green → Refactor 流程
- 前端：手動測試（沿用既有前端模式，無自動化測試）

**組織方式**：任務依 User Story 分組，支援獨立實作與測試。

**狀態**：
- ✅ 後端（US1-US5）：已完成
- ⏳ 前端（US6-US8）：已完成，收尾待驗證

## 格式說明：`[ID] [P?] [Story?] 描述`

- **[P]**：可平行執行（不同檔案、無依賴）
- **[Story]**：所屬 User Story（US1、US2、US3...）
- 包含完整檔案路徑

## 路徑慣例

本專案採用 Clean Architecture：
- Core：`src/StudyLanguage.Core/`
- Infrastructure：`src/StudyLanguage.Infrastructure/`
- Api：`src/StudyLanguage.Api/`
- Tests：`tests/StudyLanguage.Tests/`
- Frontend：`src/StudyLanguage.Api/wwwroot/`

---

## Part A：後端任務（✅ 已完成）

## 階段 1：Setup（基礎建設）

**目的**：建立批次匯入功能的基礎結構，不涉及業務邏輯

- [x] T001 建立 Core Models 資料夾結構於 src/StudyLanguage.Core/Models/
- [x] T002 [P] 建立 IRecordParser 介面於 src/StudyLanguage.Core/Interfaces/IRecordParser.cs
- [x] T003 [P] 建立 IBatchImportService 介面於 src/StudyLanguage.Core/Interfaces/IBatchImportService.cs

---

## 階段 2：Foundational（核心模型）

**目的**：建立所有 User Story 共用的資料模型

**⚠️ 關鍵**：所有 User Story 都依賴這些模型

- [x] T004 [P] 建立 ParsedRecord 模型於 src/StudyLanguage.Core/Models/ParsedRecord.cs
- [x] T005 [P] 建立 BatchImportRequest 模型於 src/StudyLanguage.Core/Models/BatchImportRequest.cs
- [x] T006 [P] 建立 BatchImportResult 模型（含 DuplicateItem 與 FailureItem）於 src/StudyLanguage.Core/Models/BatchImportResult.cs
- [x] T007 [P] 建立 BatchImportRequestDto 於 src/StudyLanguage.Api/DTOs/BatchImportRequestDto.cs
- [x] T008 [P] 建立 BatchImportResultDto（含巢狀 DTOs）於 src/StudyLanguage.Api/DTOs/BatchImportResultDto.cs

**檢查點**：資料模型就緒，可開始 User Story 實作

---

## 階段 3：User Story 1+2 - 批次匯入單字與重複檢測（優先級：P1）🎯 MVP

**目標**：使用者可匯入單字紀錄，系統自動檢測重複（批次內與資料庫既有）

**獨立測試**：匯入含 10 個單字的內容，其中 2 筆已存在於 DB，應回傳 8 筆成功、2 筆重複

### User Story 1+2 測試

> **注意：先寫測試，確保測試失敗後再實作**

- [x] T009 [P] [US1] 建立 RecordParserTests 於 tests/StudyLanguage.Tests/Services/RecordParserTests.cs
- [x] T010 [P] [US1] 建立 BatchImportServiceTests 於 tests/StudyLanguage.Tests/Services/BatchImportServiceTests.cs
- [x] T011 [P] [US1] 建立 BatchImportContractTests 於 tests/StudyLanguage.Tests/Contract/BatchImportContractTests.cs

### User Story 1+2 實作

- [x] T012 [US1] 實作 RecordParser（含空格正規化與中文字元偵測）於 src/StudyLanguage.Infrastructure/Services/RecordParser.cs
- [x] T013 [US1] 實作詞性解析（n./v./adj./adv./名詞/動詞/形容詞/副詞）於 RecordParser
- [x] T014 [US1] 實作 BatchImportService（含重複檢測）於 src/StudyLanguage.Infrastructure/Services/BatchImportService.cs
- [x] T015 [US1] 新增批次內重複檢測（第一筆優先）
- [x] T016 [US1] 新增資料庫重複檢測（不區分大小寫、相同語言類型）
- [x] T017 [US1] 新增長度驗證（Content ≤ 500、Note ≤ 2000）
- [x] T018 [US1] 於 DI 容器註冊服務於 src/StudyLanguage.Api/Program.cs
- [x] T019 [US1] 實作 POST /api/learningrecords/batch-import 端點於 src/StudyLanguage.Api/Controllers/LearningRecordsController.cs
- [x] T020 [US1] 新增批次匯入操作的結構化日誌

**檢查點**：單字匯入與重複檢測功能完成，可獨立測試

---

## 階段 4：User Story 3 - 批次匯入片語紀錄（優先級：P2）

**目標**：支援片語格式解析，片語內含空格時正確處理

**獨立測試**：匯入 `break the habit of ~ 戒掉~的習慣`，應正確解析 content 與 note

### User Story 3 測試

- [x] T021 [P] [US3] 新增片語解析測試至 RecordParserTests（多字內容、無詞性標記）

### User Story 3 實作

- [x] T022 [US3] 增強 RecordParser 處理片語格式（含空格內容、以首個中文字元分割）
- [x] T023 [US3] 新增 Markdown 標題偵測以自動判斷 entryType（## 片語 → Phrase）
- [x] T024 [US3] 確保 Phrase 類型的 PosTag 設為 null（依據 FR-011）

**檢查點**：片語匯入功能完成，可獨立測試

---

## 階段 5：User Story 4 - 批次匯入文法紀錄（優先級：P3）

**目標**：支援文法格式解析

**獨立測試**：匯入 `used to + V. 以前做某事`，應正確解析

### User Story 4 測試

- [x] T025 [P] [US4] 新增文法解析測試至 RecordParserTests

### User Story 4 實作

- [x] T026 [US4] 新增 Markdown 標題偵測以識別 Grammar（## 文法/句型 → Grammar）
- [x] T027 [US4] 驗證文法解析與現有解析器邏輯正常運作

**檢查點**：文法匯入功能完成，可獨立測試

---

## 階段 6：User Story 5 - 匯入結果摘要（優先級：P2）

**目標**：提供完整的匯入結果，包含成功/重複/失敗明細

**獨立測試**：匯入 10 筆（7 成功、2 重複、1 失敗），結果應包含正確數量與明細

### User Story 5 測試

- [x] T028 [P] [US5] 新增結果摘要測試至 BatchImportServiceTests

### User Story 5 實作

- [x] T029 [US5] 確保 BatchImportResult 包含所有 contracts/batch-import.yaml 定義的欄位
- [x] T030 [US5] 確保 failures 包含 originalLine、reason 與解析後欄位（如有）
- [x] T031 [US5] 確保 duplicates 包含 originalLine、reason 與解析後欄位

**檢查點**：結果摘要功能完成，符合 API 契約

---

## 階段 7：整合測試

**目的**：端到端整合測試，驗證完整流程

- [x] T032 [P] 建立 BatchImportIntegrationTests 於 tests/StudyLanguage.Tests/Integration/BatchImportIntegrationTests.cs
- [x] T033 新增英文單字批次匯入整合測試
- [x] T034 新增日文單字（含全形空格）整合測試
- [x] T035 新增混合內容（單字 + 片語 + 文法）整合測試
- [x] T036 新增重複檢測（批次內 + 資料庫）整合測試

---

## 階段 8：收尾與跨領域關注點

**目的**：收尾工作與文件更新

- [x] T037 [P] 為所有公開 API 新增 XML 文件
- [x] T038 [P] 更新 README.md 加入批次匯入 API 使用說明
- [x] T039 執行 quickstart.md 驗證情境
- [x] T040 程式碼審查與清理

---

## Part B：前端任務（⏳ 進行中）

---

## 階段 9：User Story 6 - 批次匯入前端介面（優先級：P1）🎯 前端 MVP

**目標**：使用者可透過網頁介面使用批次匯入功能，貼上 Markdown 內容並執行匯入

**獨立測試**：開啟批次匯入頁面，在文字區域貼入 5 筆單字，點擊「匯入」按鈕，頁面應顯示匯入成功的摘要

### User Story 6 實作

- [x] T041 [P] [US6] 新增「批次匯入」頁籤按鈕於 src/StudyLanguage.Api/wwwroot/js/components/NavTabs.js
- [x] T042 [P] [US6] 建立 BatchImportForm.js 組件骨架（data、props、emits）於 src/StudyLanguage.Api/wwwroot/js/components/BatchImportForm.js
- [x] T043 [US6] 實作 BatchImportForm template（textarea、語言選擇、類型選擇、匯入按鈕）
- [x] T044 [US6] 實作 submitImport() 方法呼叫 POST /api/learningrecords/batch-import
- [x] T045 [US6] 實作表單驗證（空白停用按鈕）與載入狀態（FR-106、FR-112）
- [x] T046 [US6] 新增批次匯入頁面區塊於 src/StudyLanguage.Api/wwwroot/index.html
- [x] T047 [US6] 於 app.js 註冊 BatchImportForm 組件並新增 activeTab='import' 處理
- [x] T048 [US6] 實作 import-completed 事件以重新載入 DatePicker（SC-104）

**檢查點**：批次匯入基本功能完成，可貼上內容並執行匯入

---

## 階段 10：User Story 7 - 匯入結果前端展示（優先級：P2）

**目標**：匯入完成後顯示清楚易讀的結果摘要與可展開明細

**獨立測試**：匯入一份混合內容（含成功/重複/失敗），頁面應顯示數量摘要與可展開的明細清單

### User Story 7 實作

- [x] T049 [US7] 實作結果摘要區塊（成功/重複/失敗數量，含顏色樣式）
- [x] T050 [US7] 實作 duplicates 可展開明細清單（原始行文字 + 重複原因）
- [x] T051 [US7] 實作 failures 可展開明細清單（原始行文字 + 失敗原因）
- [x] T052 [US7] 實作自動展開邏輯（有重複/失敗時自動展開，FR-114）
- [x] T053 [US7] 實作 API 錯誤訊息顯示（FR-109）
- [x] T054 [US7] 實作匯入成功後清空表單（FR-110）

**檢查點**：結果展示功能完成，使用者可清楚區分成功/重複/失敗紀錄

---

## 階段 11：User Story 8 - 格式範例與使用說明（優先級：P3）

**目標**：提供格式說明與範例，幫助使用者了解支援的輸入格式

**獨立測試**：開啟批次匯入頁面，點擊「查看範例」應顯示格式範例

### User Story 8 實作

- [x] T055 [US8] 實作「查看格式範例」按鈕與 showExamples 切換
- [x] T056 [US8] 實作格式範例區塊（單字/片語/文法範例）

**檢查點**：格式說明功能完成，使用者可查看輸入格式範例

---

## 階段 12：前端樣式與收尾

**目的**：新增必要樣式與收尾工作

- [x] T057 [P] 新增批次匯入相關 CSS 樣式於 src/StudyLanguage.Api/wwwroot/css/styles.css
- [x] T058 [P] 新增結果區塊樣式（.result-success、.result-warning、.result-error）
- [ ] T059 手動測試完整流程（匯入成功、重複、失敗、錯誤處理）
- [x] T060 更新 quickstart.md 加入前端操作說明

---

## 依賴關係與執行順序

### 階段依賴

```
=== 後端（✅ 已完成）===
階段 1：Setup ──────────────────────────────┐
                                             │
階段 2：Foundational（模型）─────────────────┤ 阻擋所有後續階段
                                             │
              ┌──────────────────────────────┘
              │
              ▼
階段 3：US1+US2（P1）───┬───→ 階段 6：US5（P2）
              │          │
              │          └───→ 階段 7：整合測試
              ▼
階段 4：US3（P2）────────────→ 階段 7：整合測試
              │
              ▼
階段 5：US4（P3）────────────→ 階段 7：整合測試
                                      │
                                      ▼
                              階段 8：收尾（後端）
                                      │
=== 前端（⏳ 待實作）===                │
                                      ▼
              階段 9：US6（P1）前端表單 ─┐
                        │                │
                        ▼                │
              階段 10：US7（P2）結果展示 ─┤
                        │                │
                        ▼                │
              階段 11：US8（P3）格式範例 ─┤
                                         │
                                         ▼
                              階段 12：前端收尾
```

### User Story 依賴關係

#### 後端（✅ 已完成）

| User Story | 依賴 | 可平行 |
|------------|------|--------|
| US1+US2（P1）| 階段 2 完成 | 獨立 |
| US3（P2）| 階段 2 完成 | 與 US1+2 平行 |
| US4（P3）| 階段 2 完成 | 與 US1+2/US3 平行 |
| US5（P2）| US1+US2 完成 | 在 US1+2 之後 |

#### 前端（⏳ 待實作）

| User Story | 依賴 | 可平行 |
|------------|------|--------|
| US6（P1）| 後端 API 完成 | 獨立 |
| US7（P2）| US6 完成 | 在 US6 之後 |
| US8（P3）| US6 完成 | 與 US7 平行 |

### 各 User Story 內部順序

#### 後端（TDD）
1. 測試先行（Red phase）
2. 實作通過測試（Green phase）
3. 重構（Refactor phase）
4. Story 完成後可移至下一個

#### 前端（手動測試）
1. 組件骨架建立
2. Template 實作
3. 方法實作
4. 手動驗證
5. Story 完成後可移至下一個

### 平行執行機會

**階段 1-2 Setup 平行**：
```
T002 IRecordParser ─┬─ 同時進行
T003 IBatchImportService ─┘
T004-T008 Models ─── 全部平行
```

**US1+2 測試平行**：
```
T009 RecordParserTests ─┬─ 同時進行
T010 BatchImportServiceTests ─┤
T011 BatchImportContractTests ─┘
```

**跨 User Story 平行**（如有多人）：
```
開發者 A：US1+US2（階段 3）
開發者 B：US3（階段 4）
開發者 C：US4（階段 5）
```

**前端階段 9 平行**：
```
T041 NavTabs.js 修改 ─┬─ 同時進行
T042 BatchImportForm.js 骨架 ─┘
```

**前端 US7+US8 平行**（如有多人）：
```
開發者 A：US7（結果展示）
開發者 B：US8（格式範例）
```

---

## 實作策略

### MVP 優先（僅 User Story 1+2）

1. ✅ 完成階段 1：Setup
2. ✅ 完成階段 2：Foundational 模型
3. ✅ 完成階段 3：User Story 1+2（批次匯入 + 重複檢測）
4. **暫停驗證**：測試單字匯入功能
5. 準備就緒即可部署/展示

### 漸進式交付

#### 後端（✅ 已完成）

| 階段 | 交付內容 | 累積功能 |
|------|----------|----------|
| MVP | US1+US2 | 單字匯入 + 重複檢測 |
| +US3 | 片語支援 | 單字 + 片語 |
| +US4 | 文法支援 | 單字 + 片語 + 文法 |
| +US5 | 完整摘要 | 全功能 |

#### 前端（⏳ 待實作）

| 階段 | 交付內容 | 累積功能 |
|------|----------|----------|
| 前端 MVP | US6 | 批次匯入基本介面 |
| +US7 | 結果展示 | 完整結果顯示 |
| +US8 | 格式說明 | 使用者友善 |

### 每個任務的流程

#### 後端（TDD）
```
1. 撰寫測試（Red）──→ 測試失敗
2. 實作（Green）──→ 測試通過
3. 重構 ──→ 測試仍然通過
4. 提交 ──→ 前往下一個任務
```

#### 前端（手動測試）
```
1. 建立組件/修改檔案
2. 瀏覽器手動測試
3. 修正問題
4. 提交 ──→ 前往下一個任務
```

---

## 注意事項

- `[P]` 任務可平行執行（不同檔案、無依賴）
- `[Story]` 標籤對應 spec.md 中的 User Story
- 每個檢查點後驗證該 Story 可獨立運作
- 後端遵循 TDD：先測試失敗，再實作通過
- 前端採手動測試：遵循既有前端開發模式
- 每個任務或邏輯群組後進行 commit
- 避免：模糊任務、同檔案衝突、跨 Story 依賴破壞獨立性

---

## 任務統計

| 類別 | 任務數 | 狀態 |
|------|--------|------|
| 後端 Setup（階段 1-2） | 8 | ✅ 已完成 |
| 後端 US1+US2（階段 3） | 12 | ✅ 已完成 |
| 後端 US3（階段 4） | 4 | ✅ 已完成 |
| 後端 US4（階段 5） | 3 | ✅ 已完成 |
| 後端 US5（階段 6） | 4 | ✅ 已完成 |
| 後端整合測試（階段 7） | 5 | ✅ 已完成 |
| 後端收尾（階段 8） | 4 | ✅ 已完成 |
| **後端小計** | **40** | **✅ 已完成** |
| 前端 US6（階段 9） | 8 | ✅ 已完成 |
| 前端 US7（階段 10） | 6 | ✅ 已完成 |
| 前端 US8（階段 11） | 2 | ✅ 已完成 |
| 前端收尾（階段 12） | 4 | ⏳ 待驗證 |
| **前端小計** | **20** | **⏳ 進行中** |
| **總計** | **60** | |
