# Tasks: 外文自主學習紀錄系統

**Input**: Design documents from `/specs/001-language-learning-records/`  
**Prerequisites**: plan.md ✓, spec.md ✓, research.md ✓, data-model.md ✓, contracts/ ✓

**Tests**: 本專案遵循 Constitution II（TDD NON-NEGOTIABLE）原則，每個 User Story 包含測試任務。

**Organization**: 任務依 User Story 分組，支援獨立實作與測試。

## Format: `[ID] [P?] [Story] Description`

- **[P]**: 可平行執行（不同檔案、無相依性）
- **[Story]**: 所屬 User Story（US1, US2, US3, US4）
- 包含完整檔案路徑

---

## Phase 1: Setup (專案初始化)

**Purpose**: 建立 .NET Solution 結構與基礎配置

- [X] T001 建立 Solution 結構並初始化所有專案 in src/
- [X] T002 [P] 建立 StudyLanguage.Core 類別庫專案 in src/StudyLanguage.Core/StudyLanguage.Core.csproj
- [X] T003 [P] 建立 StudyLanguage.Infrastructure 類別庫專案 in src/StudyLanguage.Infrastructure/StudyLanguage.Infrastructure.csproj
- [X] T004 [P] 建立 StudyLanguage.Api Web API 專案 in src/StudyLanguage.Api/StudyLanguage.Api.csproj
- [X] T005 [P] 建立 StudyLanguage.Tests 測試專案 in tests/StudyLanguage.Tests/StudyLanguage.Tests.csproj
- [X] T006 安裝 Core 專案所需 NuGet 套件（無相依套件）in src/StudyLanguage.Core/
- [X] T007 [P] 安裝 Infrastructure 專案 NuGet 套件（EF Core, SQLite, SqlServer）in src/StudyLanguage.Infrastructure/
- [X] T008 [P] 安裝 Api 專案 NuGet 套件（Serilog, Swagger）in src/StudyLanguage.Api/
- [X] T009 [P] 安裝 Tests 專案 NuGet 套件（xUnit, FluentAssertions, Moq）in tests/StudyLanguage.Tests/
- [X] T010 設定專案間參考關係 in StudyLanguage.sln

---

## Phase 2: Foundational (基礎建設)

**Purpose**: 所有 User Story 共用的核心基礎設施

**⚠️ CRITICAL**: 此階段完成前，不可開始任何 User Story 實作

- [X] T011 [P] 建立 LanguageType 列舉 in src/StudyLanguage.Core/Enums/LanguageType.cs
- [X] T012 [P] 建立 EntryType 列舉 in src/StudyLanguage.Core/Enums/EntryType.cs
- [X] T013 [P] 建立 PartOfSpeech 列舉 in src/StudyLanguage.Core/Enums/PartOfSpeech.cs
- [X] T014 建立 LearningRecord 實體類別 in src/StudyLanguage.Core/Entities/LearningRecord.cs
- [X] T015 建立 ILearningRecordRepository 介面 in src/StudyLanguage.Core/Interfaces/ILearningRecordRepository.cs
- [X] T016 建立 AppDbContext 資料庫上下文 in src/StudyLanguage.Infrastructure/Data/AppDbContext.cs
- [X] T017 建立 LearningRecordConfiguration EF Core 配置 in src/StudyLanguage.Infrastructure/Data/Configurations/LearningRecordConfiguration.cs
- [X] T018 建立 LearningRecordRepository 實作 in src/StudyLanguage.Infrastructure/Repositories/LearningRecordRepository.cs
- [X] T019 設定多資料庫支援（SQLite/MSSQL 切換）in src/StudyLanguage.Api/Program.cs
- [X] T020 [P] 建立 appsettings.Development.json（SQLite 配置）in src/StudyLanguage.Api/appsettings.Development.json
- [X] T021 [P] 建立 appsettings.Production.json（MSSQL 配置）in src/StudyLanguage.Api/appsettings.Production.json
- [X] T022 設定 Serilog 結構化日誌與 Correlation ID in src/StudyLanguage.Api/Program.cs
- [X] T023 建立 Initial Migration 資料庫遷移 in src/StudyLanguage.Infrastructure/Migrations/
- [X] T024 [P] 建立 DTOs 資料夾與基礎 DTO 類別 in src/StudyLanguage.Api/DTOs/
- [X] T025 [P] 建立前端 index.html 主頁面結構 in src/StudyLanguage.Api/wwwroot/index.html
- [X] T026 [P] 建立 Vue.js CDN 基礎應用程式 in src/StudyLanguage.Api/wwwroot/js/app.js
- [X] T027 設定 ASP.NET Core 靜態檔案與預設頁面 in src/StudyLanguage.Api/Program.cs
- [X] T027a [P] 驗證全形標點符號正確儲存與顯示 in tests/StudyLanguage.Tests/Integration/FullWidthCharacterTests.cs

**Checkpoint**: 基礎建設完成 - 可開始 User Story 實作

---

## Phase 3: User Story 1 - 新增學習紀錄 (Priority: P1) 🎯 MVP

**Goal**: 使用者可填寫表單並新增一筆學習紀錄（單字/片語/文法）

**Independent Test**: 
1. 開啟前端頁面
2. 選擇語言、類別，填寫內容與備註
3. 點擊提交，紀錄成功儲存
4. API 回傳 201 Created 與完整紀錄

### Tests for User Story 1 (TDD)

> **NOTE: 先寫測試，確保測試 FAIL，再進行實作**

- [X] T028 [P] [US1] 合約測試：POST /api/learningrecords 回傳 201 in tests/StudyLanguage.Tests/Contract/LearningRecordsCreateTests.cs
- [X] T029 [P] [US1] 合約測試：POST 驗證錯誤回傳 400 in tests/StudyLanguage.Tests/Contract/LearningRecordsCreateTests.cs
- [X] T030 [P] [US1] 服務層測試：CreateAsync 正確儲存紀錄 in tests/StudyLanguage.Tests/Services/LearningRecordServiceTests.cs

### Implementation for User Story 1

- [X] T031 [US1] 建立 CreateLearningRecordDto 請求 DTO in src/StudyLanguage.Api/DTOs/CreateLearningRecordDto.cs
- [X] T032 [US1] 建立 LearningRecordDto 回應 DTO in src/StudyLanguage.Api/DTOs/LearningRecordDto.cs
- [X] T033 [US1] 建立 ILearningRecordService 介面 in src/StudyLanguage.Core/Interfaces/ILearningRecordService.cs
- [X] T034 [US1] 實作 LearningRecordService.CreateAsync 方法 in src/StudyLanguage.Infrastructure/Services/LearningRecordService.cs
- [X] T035 [US1] 建立 LearningRecordsController 與 POST 端點 in src/StudyLanguage.Api/Controllers/LearningRecordsController.cs
- [X] T036 [US1] 在 Program.cs 註冊服務相依性注入 in src/StudyLanguage.Api/Program.cs
- [X] T037 [P] [US1] 建立 RecordForm.js Vue 組件（表單 UI，含字元計數顯示與 500 字元上限驗證）in src/StudyLanguage.Api/wwwroot/js/components/RecordForm.js
- [X] T038 [P] [US1] 建立 styles.css 基礎樣式 in src/StudyLanguage.Api/wwwroot/css/styles.css
- [X] T039 [US1] 整合 RecordForm 組件至 app.js in src/StudyLanguage.Api/wwwroot/js/app.js
- [X] T040 [US1] 新增建立紀錄操作的 Serilog 日誌 in src/StudyLanguage.Infrastructure/Services/LearningRecordService.cs

**Checkpoint**: User Story 1 完成 - 可獨立新增學習紀錄

---

## Phase 4: User Story 2 - 即時去重檢查 (Priority: P1)

**Goal**: 使用者填寫內容時，前端 onBlur 即時檢查是否重複，若重複顯示警告訊息

**Independent Test**:
1. 填寫已存在的內容
2. 游標離開欄位時觸發檢查
3. 若重複，顯示「此內容已於 YYYY-MM-DD 紀錄過」警告
4. 點擊提交時，系統阻止儲存並再次提醒

### Tests for User Story 2 (TDD)

- [X] T041 [P] [US2] 合約測試：POST /api/learningrecords/check-duplicate 回傳 isDuplicate in tests/StudyLanguage.Tests/Contract/DuplicateCheckTests.cs
- [X] T042 [P] [US2] 合約測試：check-duplicate 使用 excludeId 排除自身 in tests/StudyLanguage.Tests/Contract/DuplicateCheckTests.cs
- [X] T043 [P] [US2] 服務層測試：CheckDuplicateAsync 不區分大小寫比對 in tests/StudyLanguage.Tests/Services/LearningRecordServiceTests.cs

### Implementation for User Story 2

- [X] T044 [US2] 建立 DuplicateCheckRequestDto 請求 DTO in src/StudyLanguage.Api/DTOs/DuplicateCheckRequestDto.cs
- [X] T045 [US2] 建立 DuplicateCheckResultDto 回應 DTO in src/StudyLanguage.Api/DTOs/DuplicateCheckResultDto.cs
- [X] T046 [US2] 實作 LearningRecordService.CheckDuplicateAsync 方法 in src/StudyLanguage.Infrastructure/Services/LearningRecordService.cs
- [X] T047 [US2] 新增 POST /api/learningrecords/check-duplicate 端點 in src/StudyLanguage.Api/Controllers/LearningRecordsController.cs
- [X] T048 [US2] 更新 RecordForm.js 新增 onBlur 去重檢查邏輯 in src/StudyLanguage.Api/wwwroot/js/components/RecordForm.js
- [X] [US2] 更新 styles.css 新增重複警告樣式 in src/StudyLanguage.Api/wwwroot/css/styles.css
- [X] T050 [US2] 更新 POST /api/learningrecords 新增時檢查重複回傳 409 in src/StudyLanguage.Api/Controllers/LearningRecordsController.cs

**Checkpoint**: User Story 2 完成 - 新增時可即時檢查重複

---

## Phase 5: User Story 3 - 歷史紀錄檢視 (Priority: P2)

**Goal**: 使用者可選擇日期查看當日所有學習紀錄列表

**Independent Test**:
1. 切換至「歷史紀錄」頁籤
2. 選擇有紀錄的日期
3. 列表顯示該日所有紀錄（含語言、類別、內容、備註、時間戳）
4. 點擊紀錄可展開/編輯/刪除

### Tests for User Story 3 (TDD)

- [X] T051 [P] [US3] 合約測試：GET /api/learningrecords?date= 篩選功能 in tests/StudyLanguage.Tests/Contract/LearningRecordsListTests.cs
- [X] T052 [P] [US3] 合約測試：GET /api/learningrecords/dates 回傳日期列表 in tests/StudyLanguage.Tests/Contract/LearningRecordsListTests.cs
- [X] T053 [P] [US3] 合約測試：GET /api/learningrecords/{id} 取得單筆 in tests/StudyLanguage.Tests/Contract/LearningRecordsListTests.cs
- [X] T054 [P] [US3] 合約測試：PUT /api/learningrecords/{id} 更新紀錄 in tests/StudyLanguage.Tests/Contract/LearningRecordsUpdateTests.cs
- [X] T055 [P] [US3] 合約測試：DELETE /api/learningrecords/{id} 刪除紀錄 in tests/StudyLanguage.Tests/Contract/LearningRecordsDeleteTests.cs

### Implementation for User Story 3

- [X] T056 [US3] 建立 UpdateLearningRecordDto 請求 DTO in src/StudyLanguage.Api/DTOs/UpdateLearningRecordDto.cs
- [X] T057 [US3] 實作 LearningRecordService.GetAllAsync 方法（含篩選）in src/StudyLanguage.Infrastructure/Services/LearningRecordService.cs
- [X] T058 [US3] 實作 LearningRecordService.GetByIdAsync 方法 in src/StudyLanguage.Infrastructure/Services/LearningRecordService.cs
- [X] T059 [US3] 實作 LearningRecordService.UpdateAsync 方法 in src/StudyLanguage.Infrastructure/Services/LearningRecordService.cs
- [X] T060 [US3] 實作 LearningRecordService.DeleteAsync 方法 in src/StudyLanguage.Infrastructure/Services/LearningRecordService.cs
- [X] T061 [US3] 實作 LearningRecordService.GetRecordDatesAsync 方法 in src/StudyLanguage.Infrastructure/Services/LearningRecordService.cs
- [X] T062 [US3] 新增 GET /api/learningrecords 端點（含查詢參數）in src/StudyLanguage.Api/Controllers/LearningRecordsController.cs
- [X] T063 [US3] 新增 GET /api/learningrecords/{id} 端點 in src/StudyLanguage.Api/Controllers/LearningRecordsController.cs
- [X] T064 [US3] 新增 PUT /api/learningrecords/{id} 端點 in src/StudyLanguage.Api/Controllers/LearningRecordsController.cs
- [X] T065 [US3] 新增 DELETE /api/learningrecords/{id} 端點 in src/StudyLanguage.Api/Controllers/LearningRecordsController.cs
- [X] T066 [US3] 新增 GET /api/learningrecords/dates 端點 in src/StudyLanguage.Api/Controllers/LearningRecordsController.cs
- [X] T067 [P] [US3] 建立 NavTabs.js Vue 組件（頁籤切換）in src/StudyLanguage.Api/wwwroot/js/components/NavTabs.js
- [X] T068 [P] [US3] 建立 RecordList.js Vue 組件（紀錄列表）in src/StudyLanguage.Api/wwwroot/js/components/RecordList.js
- [X] T069 [P] [US3] 建立 DatePicker.js Vue 組件（日期選取器）in src/StudyLanguage.Api/wwwroot/js/components/DatePicker.js
- [X] T070 [P] [US3] 建立 ConfirmDialog.js Vue 組件（刪除確認對話框）in src/StudyLanguage.Api/wwwroot/js/components/ConfirmDialog.js
- [X] T071 [US3] 整合所有 US3 組件至 app.js in src/StudyLanguage.Api/wwwroot/js/app.js
- [X] T072 [US3] 更新 styles.css 新增列表與對話框樣式 in src/StudyLanguage.Api/wwwroot/css/styles.css

**Checkpoint**: User Story 3 完成 - 可查看、編輯、刪除歷史紀錄

---

## Phase 6: User Story 4 - 詞性標籤選擇 (Priority: P2)

**Goal**: 當類別為「單字」或「文法」時，顯示詞性標籤下拉選單（名詞/動詞/形容詞/副詞）

**Independent Test**:
1. 選擇類別為「單字」→ 詞性選單出現
2. 選擇類別為「片語」→ 詞性選單隱藏
3. 選擇類別為「文法」→ 詞性選單出現
4. 新增/編輯時詞性正確儲存

### Tests for User Story 4 (TDD)

- [X] T073 [P] [US4] 服務層測試：CreateAsync 詞性驗證（Phrase 時 PosTag 必須為 null）in tests/StudyLanguage.Tests/Services/LearningRecordServiceTests.cs
- [X] T074 [P] [US4] 合約測試：POST 詞性驗證錯誤回傳 400 in tests/StudyLanguage.Tests/Contract/PosTagValidationTests.cs

### Implementation for User Story 4

- [X] T075 [US4] 新增詞性驗證邏輯至 LearningRecordService.CreateAsync in src/StudyLanguage.Infrastructure/Services/LearningRecordService.cs
- [X] T076 [US4] 新增詞性驗證邏輯至 LearningRecordService.UpdateAsync in src/StudyLanguage.Infrastructure/Services/LearningRecordService.cs
- [X] T077 [US4] 更新 RecordForm.js 新增條件式詞性選單 in src/StudyLanguage.Api/wwwroot/js/components/RecordForm.js
- [X] T078 [US4] 更新 RecordList.js 編輯模式支援詞性選擇 in src/StudyLanguage.Api/wwwroot/js/components/RecordList.js

**Checkpoint**: User Story 4 完成 - 詞性標籤條件式顯示與驗證 ✅

---

## Phase 7: Polish & Cross-Cutting Concerns

**Purpose**: 最終收尾與跨功能優化

- [X] T079 [P] 建立 Dockerfile（多階段建置）in docker/Dockerfile
- [X] T080 [P] 建立 docker-compose.yml（API + MSSQL）in docker/docker-compose.yml
- [X] T081 [P] 建立 .dockerignore in docker/.dockerignore
- [X] T082 [P] 新增 /health 健康檢查端點 in src/StudyLanguage.Api/Controllers/HealthController.cs
- [X] T083 [P] 設定 Swagger/OpenAPI 文件 in src/StudyLanguage.Api/Program.cs
- [X] T084 執行 quickstart.md 驗證所有功能 in specs/001-language-learning-records/quickstart.md
- [X] T085 程式碼審查與清理
- [X] T086 更新 README.md 專案文件 in README.md

**Checkpoint**: Phase 7 完成 - 專案已準備好部署 ✅

---

## Dependencies & Execution Order

### Phase Dependencies

```
Phase 1: Setup ──────────────────────────────►
                                             │
Phase 2: Foundational ◄──────────────────────┘
         (BLOCKS all user stories)           │
                                             ▼
         ┌───────────────────────────────────┼───────────────────────────────────┐
         │                                   │                                   │
         ▼                                   ▼                                   ▼
Phase 3: US1 (P1)              Phase 4: US2 (P1)              Phase 5: US3 (P2)
新增學習紀錄 🎯 MVP            即時去重檢查                    歷史紀錄檢視
         │                                   │                                   │
         │                                   │                                   │
         ▼                                   │                                   ▼
Phase 6: US4 (P2) ◄──────────────────────────┘           Phase 7: Polish
詞性標籤選擇                                                     │
         │                                                       │
         └───────────────────────────────────────────────────────┘
```

### User Story Dependencies

| Story | 可開始條件 | 相依其他 Story |
|-------|-----------|---------------|
| **US1** (P1) | Phase 2 完成後 | 無 - 可獨立實作 |
| **US2** (P1) | Phase 2 完成後 | 共用 US1 的表單組件 |
| **US3** (P2) | Phase 2 完成後 | 需要 US1 已新增的紀錄 |
| **US4** (P2) | Phase 2 完成後 | 整合至 US1 表單與 US3 列表 |

### Within Each User Story

1. 測試先寫並確認 **FAIL**（TDD）
2. Models → Services → Controllers → Frontend
3. 整合前確保核心功能正常
4. Checkpoint 驗證後才進入下一 Story

### Parallel Opportunities

**Phase 1 (Setup)**:
```
T002 + T003 + T004 + T005 (可同時建立所有專案)
T007 + T008 + T009 (可同時安裝套件)
```

**Phase 2 (Foundational)**:
```
T011 + T012 + T013 (三個 Enum 可平行)
T020 + T021 (兩個 appsettings 可平行)
T024 + T025 + T026 (DTOs、HTML、JS 可平行)
```

**Phase 3 (US1)**:
```
T028 + T029 + T030 (三個測試可平行)
T037 + T038 (前端組件與樣式可平行)
```

**Phase 4 (US2)**:
```
T041 + T042 + T043 (三個測試可平行)
```

**Phase 5 (US3)**:
```
T051 + T052 + T053 + T054 + T055 (五個測試可平行)
T067 + T068 + T069 + T070 (四個 Vue 組件可平行)
```

**Phase 6 (US4)**:
```
T073 + T074 (兩個測試可平行)
```

**Phase 7 (Polish)**:
```
T079 + T080 + T081 + T082 + T083 (Docker 相關與健康檢查可平行)
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. ✅ Complete Phase 1: Setup
2. ✅ Complete Phase 2: Foundational (CRITICAL)
3. ✅ Complete Phase 3: User Story 1 - 新增學習紀錄
4. **STOP and VALIDATE**: 測試 US1 獨立運作
5. 部署/展示 MVP

### Incremental Delivery

1. Setup + Foundational → 基礎建設完成
2. + User Story 1 → 可新增紀錄 → **MVP 交付！**
3. + User Story 2 → 新增時即時去重檢查
4. + User Story 3 → 可查看/編輯/刪除歷史
5. + User Story 4 → 完整詞性標籤功能
6. + Polish → 完整 Docker 部署與文件

### Suggested MVP Scope

- **Phase 1**: Setup (T001-T010)
- **Phase 2**: Foundational (T011-T027)  
- **Phase 3**: User Story 1 (T028-T040)

總共 40 個任務即可達成 MVP，使用者可開始新增學習紀錄。

---

## Summary

| Category | Count |
|----------|-------|
| **Total Tasks** | 87 |
| Phase 1: Setup | 10 |
| Phase 2: Foundational | 18 |
| Phase 3: US1 - 新增紀錄 | 13 |
| Phase 4: US2 - 去重檢查 | 10 |
| Phase 5: US3 - 歷史檢視 | 22 |
| Phase 6: US4 - 詞性標籤 | 6 |
| Phase 7: Polish | 8 |
| **Parallel Opportunities** | 35 個任務標記 [P] |

---

## Notes

- 所有 [P] 任務可平行執行（不同檔案、無相依性）
- [Story] 標籤對應 spec.md 的 User Story
- 遵循 TDD：先寫測試確認 FAIL，再實作
- 每個任務或邏輯群組完成後進行 commit
- 每個 Checkpoint 可暫停驗證該 Story 獨立運作
- 避免：模糊任務、同檔案衝突、破壞 Story 獨立性的跨 Story 相依
