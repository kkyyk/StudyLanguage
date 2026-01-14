# Tasks: 歷史紀錄增強功能

**Input**: Design documents from `/specs/002-history-records-enhancement/`
**Prerequisites**: plan.md ✅, spec.md ✅, research.md ✅, data-model.md ✅, contracts/ ✅

**Tests**: 本功能遵循 TDD 原則（Constitution II），每個 User Story 包含測試任務。

**Organization**: 任務按 User Story 分組，支援獨立實作與測試。

## Format: `[ID] [P?] [Story?] Description`

- **[P]**: 可平行執行（不同檔案、無相依性）
- **[Story]**: 所屬 User Story（US1-US5）
- 所有路徑為相對於專案根目錄的絕對路徑

---

## Phase 1: Setup

**Purpose**: 建立新功能所需的基礎結構

- [x] T001 建立 PagedResult<T> 泛型類別於 src/StudyLanguage.Core/Models/PagedResult.cs
- [x] T002 [P] 建立 QueryParameters DTO 於 src/StudyLanguage.Api/DTOs/QueryParameters.cs
- [x] T003 [P] 建立 PagedResultDto<T> DTO 於 src/StudyLanguage.Api/DTOs/PagedResultDto.cs

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: 必須在所有 User Story 前完成的核心基礎建設

**⚠️ CRITICAL**: 所有 User Story 皆依賴此階段完成

- [x] T004 擴充 ILearningRecordRepository 介面，新增 GetPagedAsync 方法於 src/StudyLanguage.Core/Interfaces/ILearningRecordRepository.cs
- [x] T005 [P] 擴充 ILearningRecordService 介面，新增 GetPagedAsync 方法於 src/StudyLanguage.Core/Interfaces/ILearningRecordService.cs
- [x] T006 實作 Repository 層分頁查詢邏輯於 src/StudyLanguage.Infrastructure/Repositories/LearningRecordRepository.cs
- [x] T007 實作 Service 層分頁查詢邏輯於 src/StudyLanguage.Infrastructure/Services/LearningRecordService.cs
- [x] T008 [P] 建立資料库索引 Migration 於 src/StudyLanguage.Infrastructure/Data/Migrations/*_AddQueryIndexes.cs
- [x] T009 新增 Controller 分頁查詢端點 GET /api/learningrecords/paged 於 src/StudyLanguage.Api/Controllers/LearningRecordsController.cs

**Checkpoint**: 後端 API 基礎完成，可進入 User Story 實作

---

## Phase 3: User Story 1 - 語言篩選查詢 (Priority: P1) 🎯 MVP

**Goal**: 使用者可在歷史紀錄頁面選擇特定語言（EN/JP/全部），系統僅顯示該語言的紀錄

**Independent Test**: 選擇語言篩選器並驗證列表只顯示該語言的紀錄

**對應需求**: FR-001

### Tests for User Story 1

- [x] T010 [P] [US1] Contract test: 語言篩選查詢測試於 tests/StudyLanguage.Tests/Contract/LearningRecordsPagedQueryTests.cs
- [x] T011 [P] [US1] Unit test: Service 層語言篩選邏輯測試於 tests/StudyLanguage.Tests/Unit/LearningRecordServicePagedTests.cs

### Implementation for User Story 1

- [x] T012 [US1] 前端：新增語言篩選下拉選單（全部/英語/日語）於 src/StudyLanguage.Api/wwwroot/js/components/RecordList.js
- [x] T013 [US1] 前端：實作 API 呼叫帶入 langType 參數於 src/StudyLanguage.Api/wwwroot/js/components/RecordList.js
- [x] T014 [US1] 前端：顯示「無符合條件的紀錄」提示於空結果情況

**Checkpoint**: User Story 1 完成 - 語言篩選功能可獨立測試

---

## Phase 4: User Story 2 - 分頁功能 (Priority: P1)

**Goal**: 使用者可透過分頁控制項瀏覽大量紀錄，每頁顯示 20-50 筆

**Independent Test**: 新增超過 50 筆紀錄後驗證分頁控制項出現，切換頁面時資料正確載入

**對應需求**: FR-004, FR-006, FR-009, FR-010

### Tests for User Story 2

- [x] T015 [P] [US2] Contract test: 分頁參數驗證測試於 tests/StudyLanguage.Tests/Contract/LearningRecordsPagedQueryTests.cs
- [x] T016 [P] [US2] Unit test: 分頁計算邏輯測試（TotalPages, HasNext, HasPrevious）於 tests/StudyLanguage.Tests/Unit/PagedResultTests.cs

### Implementation for User Story 2

- [x] T017 [US2] 前端：建立分頁控制項組件（上/下頁按鈐、當前頁碼、跳轉輸入框）於 src/StudyLanguage.Api/wwwroot/js/components/RecordList.js
- [x] T018 [US2] 前端：新增每頁筆數選擇器（20/30/40/50）於 src/StudyLanguage.Api/wwwroot/js/components/RecordList.js
- [x] T019 [US2] 前端：顯示総筆數與當前範圍（如「顯示 1-20 筆，共 156 筆」）
- [x] T020 [US2] 前端：實作頁碼切換 API 稱較帶入 page, pageSize 參數
- [x] T021 [US2] 前端：篩選條件變更時自動重置到第 1 頁

**Checkpoint**: User Story 2 完成 - 分頁功能可獨立測試

---

## Phase 5: User Story 3 - 關鍵字搜尋 (Priority: P2)

**Goal**: 使用者可輸入關鍵字並按下搜尋按鈕或 Enter 鍵，系統在 Content 與 Note 欄位進行模糊比對

**Independent Test**: 輸入已知存在的關鍵字、按下搜尋並驗證結果包含該紀錄

**對應需求**: FR-003, FR-007

### Tests for User Story 3

- [x] T022 [P] [US3] Contract test: 關鍵字搜尋測試（含大小寫不敏感）於 tests/StudyLanguage.Tests/Contract/LearningRecordsPagedQueryTests.cs
- [x] T023 [P] [US3] Unit test: 關鍵字模糊比對邏輯測試於 tests/StudyLanguage.Tests/Unit/LearningRecordServicePagedTests.cs

### Implementation for User Story 3

- [x] T024 [US3] 前端：新增關鍵字輸入框於 src/StudyLanguage.Api/wwwroot/js/components/RecordList.js
- [x] T025 [US3] 前端：新增搜尋按鈕並綁定 click 事件
- [x] T026 [US3] 前端：綁定 Enter 鍵觸發搜尋
- [x] T027 [US3] 前端：實作 API 呼叫帶入 keyword 參數
- [x] T028 [US3] 後端：驗證 SQL 特殊字元（%, _, '）透過參數化查詢正確處理

**Checkpoint**: User Story 3 完成 - 關鍵字搜尋功能可獨立測試

---

## Phase 6: User Story 4 - 詞性分類篩選 (Priority: P2)

**Goal**: 使用者可選擇特定詞性（名詞/動詞/形容詞/副詞/無詞性/全部）篩選紀錄

**Independent Test**: 選擇「動詞」篩選並驗證列表僅顯示 PosTag=Verb 的紀錄；選擇「無詞性」驗證僅顯示 PosTag=null 的紀錄

**對應需求**: FR-002, FR-007

### Tests for User Story 4

- [x] T029 [P] [US4] Contract test: 詞性篩選測試（含「無詞性」選項）於 tests/StudyLanguage.Tests/Contract/LearningRecordsPagedQueryTests.cs
- [x] T030 [P] [US4] Unit test: 詞性篩選邏輯測試（含 PosTag=-1 映射至 null）於 tests/StudyLanguage.Tests/Unit/LearningRecordServicePagedTests.cs

### Implementation for User Story 4

- [x] T031 [US4] 前端：新增詞性篩選下拉選單（全部/名詞/動詞/形容詞/副詞/無詞性）於 src/StudyLanguage.Api/wwwroot/js/components/RecordList.js
- [x] T032 [US4] 前端：實作 API 呼叫帶入 posTag 參數（-1 代表無詞性）

**Checkpoint**: User Story 4 完成 - 詞性篩選功能可獨立測試

---

## Phase 7: User Story 5 - 即時資料無快取 (Priority: P1)

**Goal**: 系統每次查詢皆從資料庫即時讀取，確保資料一致性，並透過索引優化效能

**Independent Test**: 在另一分頁新增紀錄後，在原分頁重新載入列表驗證新紀錄立即出現

**對應需求**: FR-005, FR-008, SC-002, SC-005

### Tests for User Story 5

- [x] T033 [P] [US5] Integration test: 即時資料一致性測試於 tests/StudyLanguage.Tests/Integration/PagedQueryIntegrationTests.cs
- [x] T034 [P] [US5] Performance test: 10,000 筆紀錄效能測試於 tests/StudyLanguage.Tests/Performance/PagedQueryPerformanceTests.cs（驗證 SC-001/SC-002/SC-004：篩選切換≤1秒、組合查詢≤2秒、分頁切換≤1秒）

### Implementation for User Story 5

- [x] T035 [US5] 驗證 Repository 查詢不使用任何快取設定（AsNoTracking 除外）
- [x] T036 [US5] 驗證 Controller 不設定 ResponseCache
- [x] T037 [US5] 執行 Migration 套用資料庫索引（20260114073028_AddPagedQueryIndexes）
- [x] T038 [US5] 使用 10,000 筆測試資料驗證查詢效能

**Checkpoint**: User Story 5 完成 - 即時資料與效能可獨立驗證

---

## Phase 8: Polish & Cross-Cutting Concerns

**Purpose**: 跨 User Story 的整合與最佳化

- [x] T039 [P] 前端：新增「清除全部篩選」按鈕（FR-011）於 src/StudyLanguage.Api/wwwroot/js/components/RecordList.js
- [ ] T040 [P] 前端：處理快速連續切換篩選條件的並行請求（取消前一請求或忽略過時回應）
- [ ] T041 [P] 前端：分頁瀏覽中刪除紀錄導致頁數減少時自動調整頁碼
- [ ] T042 新增 Serilog 結構化日誌記錄查詢參數於 src/StudyLanguage.Api/Controllers/LearningRecordsController.cs
- [ ] T043 [P] 更新 Swagger 文件於 src/StudyLanguage.Api/Program.cs（如有需要）
- [ ] T044 執行 quickstart.md 驗證所有功能

---

## Dependencies & Execution Order

### Phase Dependencies

```
Phase 1 (Setup)
    │
    ▼
Phase 2 (Foundational) ──── BLOCKS ALL USER STORIES
    │
    ├──▶ Phase 3 (US1: 語言篩選) P1 MVP
    │
    ├──▶ Phase 4 (US2: 分頁功能) P1
    │
    ├──▶ Phase 5 (US3: 關鍵字搜尋) P2
    │
    ├──▶ Phase 6 (US4: 詞性篩選) P2
    │
    └──▶ Phase 7 (US5: 即時無快取) P1
              │
              ▼
         Phase 8 (Polish)
```

### User Story Dependencies

| User Story | 前置條件 | 可平行執行 |
|------------|----------|-----------|
| US1 (語言篩選) | Phase 2 完成 | 與 US2-US5 平行 |
| US2 (分頁功能) | Phase 2 完成 | 與 US1, US3-US5 平行 |
| US3 (關鍵字搜尋) | Phase 2 完成 | 與 US1-US2, US4-US5 平行 |
| US4 (詞性篩選) | Phase 2 完成 | 與 US1-US3, US5 平行 |
| US5 (即時無快取) | Phase 2 完成 | 與 US1-US4 平行 |

### Within Each User Story

1. 測試 MUST 先寫並確保 FAIL（TDD Red）
2. 實作核心邏輯（TDD Green）
3. 重構優化（TDD Refactor）
4. Story 完成後進入下一個

### Parallel Opportunities

**Phase 1 平行**:
```
T001 ─┬─ T002
      └─ T003
```

**Phase 2 平行**:
```
T004 ─┬─ T005
      └─ T008
```

**User Story 測試平行**:
```
US1: T010 ─┬─ T011
US2: T015 ─┬─ T016
US3: T022 ─┬─ T023
US4: T029 ─┬─ T030
US5: T033 ─┬─ T034
```

---

## Parallel Example: Phase 2

```bash
# 可同時執行的介面擴充任務:
Task T004: "擴充 ILearningRecordRepository 介面"
Task T005: "擴充 ILearningRecordService 介面"
Task T008: "建立資料庫索引 Migration"
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. 完成 Phase 1: Setup（T001-T003）
2. 完成 Phase 2: Foundational（T004-T009）
3. 完成 Phase 3: User Story 1（T010-T014）
4. **STOP & VALIDATE**: 獨立測試語言篩選功能
5. 可部署 MVP

### Incremental Delivery

| 階段 | 交付物 | 可測試功能 |
|------|--------|-----------|
| Phase 1-2 | 後端 API | API 端點可用 |
| + US1 | MVP | 語言篩選 |
| + US2 | MVP+分頁 | 語言篩選 + 分頁 |
| + US3 | 搜尋版 | + 關鍵字搜尋 |
| + US4 | 完整篩選 | + 詞性篩選 |
| + US5 | 效能版 | + 效能驗證 |
| + Polish | 完整版 | 所有功能 + 邊界處理 |

---

## Summary

| 統計項目 | 數量 |
|----------|------|
| 總任務數 | 44 |
| Setup 任務 | 3 |
| Foundational 任務 | 6 |
| User Story 任務 | 29 |
| Polish 任務 | 6 |
| 可平行任務 [P] | 22 |

| User Story | 任務數 | Priority |
|------------|--------|----------|
| US1 語言篩選 | 5 | P1 🎯 MVP |
| US2 分頁功能 | 7 | P1 |
| US3 關鍵字搜尋 | 7 | P2 |
| US4 詞性篩選 | 4 | P2 |
| US5 即時無快取 | 6 | P1 |

---

## Notes

- 所有 [P] 標記任務可在不同檔案上平行執行
- [Story] 標記追溯任務至對應 User Story（US1-US5）
- 每個 User Story 應可獨立完成與測試
- 遵循 TDD: 測試先寫且先 FAIL，再實作
- 每個任務或邏輯群組完成後 commit
- 任何 Checkpoint 處皆可暫停驗證
