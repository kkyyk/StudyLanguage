# Feature Specification: 批次匯入學習紀錄

**Feature Branch**: `003-batch-import`  
**Created**: 2026-01-21  
**Status**: Draft  
**Input**: 建立批次匯入功能，解析 Markdown 格式的學習紀錄檔案，自動識別重複並篩選

---

## Clarifications

### Session 2026-01-21

- Q: 片語/文法/單字的 `entryType` 判斷方式？ → A: 同時支援：有標題就依標題判斷；無標題時使用者指定 `entryType`
- Q: 重複檢測範圍？ → A: 同時檢查「批次內重複」與「資料庫既有」重複（批次內先去重，再對 DB 檢查）
- Q: 長度超過限制時如何處理？ → A: 超過長度一律視為失敗並記錄到 failures（不自動截斷）
- Q: 重複/失敗明細格式？ → A: 回傳原始行文字 + 原因 +（如有）解析後欄位
- Q: 未提供詞性時如何處理？ → A: 視為 posTag = null（不自動推斷）

## User Scenarios & Testing *(mandatory)*

### User Story 1 - 批次匯入單字紀錄 (Priority: P1)

使用者提供一份 Markdown 格式的學習紀錄檔案（如日文或英文單字清單），系統解析檔案內容並批次新增到資料庫。

**Why this priority**: 這是核心功能，沒有批次匯入就沒有價值。

**Independent Test**: 提供一份含有 10 個單字的 Markdown 檔案，系統應成功匯入 10 筆紀錄並回傳匯入結果。

**Acceptance Scenarios**:

1. **Given** 一份包含英文單字的 Markdown 檔案（格式：`belly n. 肚子`），**When** 使用者上傳檔案並指定語言為 EN，**Then** 系統解析出 content=`belly`、posTag=`Noun`、note=`肚子` 並成功建立紀錄
2. **Given** 一份包含日文單字的 Markdown 檔案（格式：`たべる／食べる　V. 吃`），**When** 使用者上傳檔案並指定語言為 JP，**Then** 系統解析出 content=`たべる／食べる`、posTag=`Verb`、note=`吃` 並成功建立紀錄
3. **Given** 一份包含 50 個單字的檔案，**When** 使用者執行批次匯入，**Then** 系統在合理時間內完成匯入並回傳成功數量

---

### User Story 2 - 重複檢測與篩選 (Priority: P1)

系統在批次匯入前檢查每筆紀錄是否已存在於資料庫（同語言、同內容視為重複），重複的紀錄會被篩選出來不處理，並回報給使用者。

**Why this priority**: 避免重複資料是資料品質的基本要求，與 P1 同等重要。

**Independent Test**: 先手動新增一筆 `belly` 的英文單字，再匯入一份包含 `belly` 的檔案，該筆應被標記為重複並跳過。

**Acceptance Scenarios**:

1. **Given** 資料庫已有 content=`apple` 的英文紀錄，**When** 匯入包含 `apple n. 蘋果` 的檔案，**Then** 該筆被識別為重複、不新增，並出現在「重複清單」回傳給使用者
2. **Given** 資料庫已有 content=`apple` 的英文紀錄，**When** 匯入包含 `Apple n. 蘋果`（大寫），**Then** 該筆仍被識別為重複（不區分大小寫）
3. **Given** 資料庫已有 content=`apple` 的英文紀錄，**When** 匯入包含 `apple n. 蘋果` 的日文檔案（langType=JP），**Then** 該筆為新紀錄（不同語言不算重複）

---

### User Story 3 - 批次匯入片語紀錄 (Priority: P2)

使用者可匯入片語類型的紀錄，片語本身可能包含空格，系統需正確解析。

**Why this priority**: 片語是常見的學習內容，但解析邏輯較單字複雜，優先處理單字後再處理片語。

**Independent Test**: 提供一份包含 `break the habit of ~ 戒掉~的習慣` 的檔案，系統應正確解析 content 與 note。

**Acceptance Scenarios**:

1. **Given** 片語格式 `break the habit of ~ 戒掉~的習慣`（無詞性標記），**When** 匯入，**Then** 解析出 content=`break the habit of ~`、posTag=`null`、note=`戒掉~的習慣`、entryType=`Phrase`
2. **Given** 片語格式 `pick up groceries 買菜，買雜貨`，**When** 匯入，**Then** 解析出 content=`pick up groceries`、note=`買菜，買雜貨`
3. **Given** 片語帶有動詞標記 `max out v. 用盡，耗盡`，**When** 匯入，**Then** 解析出 content=`max out`、posTag=`Verb`、note=`用盡，耗盡`
4. **Given** 檔案內包含 `## 片語` 標題區塊，**When** 匯入（即使未指定 entryType），**Then** 該區塊下的紀錄皆以 entryType=`Phrase` 解析

---

### User Story 4 - 批次匯入文法紀錄 (Priority: P3)

使用者可匯入句型文法類型的紀錄。

**Why this priority**: 文法紀錄較少，優先度較低。

**Independent Test**: 提供一份包含 `used to + V. 以前(常常、習慣)做某事` 的檔案，系統應正確解析。

**Acceptance Scenarios**:

1. **Given** 文法格式 `used to + V. 以前(常常、習慣)做某事`，**When** 匯入並指定為文法區塊，**Then** 解析出 content=`used to + V.`、note=`以前(常常、習慣)做某事`、entryType=`Grammar`

---

### User Story 5 - 匯入結果摘要 (Priority: P2)

匯入完成後，系統提供詳細的匯入結果摘要，包含成功數量、重複數量、失敗數量與失敗原因。

**Why this priority**: 使用者需要知道匯入結果才能確認資料是否正確。

**Independent Test**: 匯入一份包含 10 筆紀錄（其中 2 筆重複、1 筆格式錯誤）的檔案，系統應回傳 7 筆成功、2 筆重複、1 筆失敗。

**Acceptance Scenarios**:

1. **Given** 匯入完成，**When** 系統回傳結果，**Then** 包含 `successCount`、`duplicateCount`、`failedCount` 欄位
2. **Given** 有 2 筆重複紀錄，**When** 查看結果，**Then** `duplicates` 陣列包含這 2 筆的 content 與重複原因
3. **Given** 有 1 筆解析失敗，**When** 查看結果，**Then** `failures` 陣列包含該行原始文字與失敗原因

---

### Edge Cases

- 空檔案：回傳成功但 successCount=0
- 格式不符的行：跳過並記錄到 failures
- 批次內重複：僅保留第一筆，其餘標記為 duplicates
- 無詞性標記：posTag 設為 null
- 內容超過 500 字元：記錄到 failures
- 備註超過 2000 字元：記錄到 failures
- 全形空格與半形空格混用：皆視為分隔符號
- 日文使用全形空格（　）作為分隔符號

---

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: 系統 MUST 接受 Markdown 純文字內容作為匯入來源
- **FR-002**: 系統 MUST 支援指定語言類型（EN/JP）
- **FR-003**: 系統 MUST 支援指定條目類型區塊（Word/Phrase/Grammar），且可由 Markdown 標題自動判斷
- **FR-004**: 系統 MUST 解析格式：`(內容) (詞性)? (中文意思)`
- **FR-005**: 系統 MUST 支援詞性縮寫格式：`n.`/`v.`/`adj.`/`adv.`（不區分大小寫）
- **FR-006**: 系統 MUST 支援詞性中文格式：`名詞`/`動詞`/`形容詞`/`副詞`
- **FR-007**: 系統 MUST 檢查「批次內重複」與「資料庫既有」重複（同語言、同內容、不區分大小寫）
- **FR-008**: 系統 MUST 回傳匯入結果摘要（成功/重複/失敗數量與明細）
- **FR-008a**: duplicates/ failures MUST 回傳原始行文字與原因，並可包含解析後欄位
- **FR-009**: 系統 MUST 支援全形空格（　）與半形空格作為分隔符號
- **FR-010**: 系統 MUST 跳過空行與以 `##` 開頭的標題行，並可用標題作為 entryType 判斷依據
- **FR-011**: 片語類型（Phrase）的 PosTag MUST 為 null（沿用既有規則）
- **FR-012**: 系統 MUST 將超過長度限制的紀錄標記為失敗（不自動截斷）
- **FR-013**: 系統 MUST 將未提供詞性的紀錄視為 posTag = null（不自動推斷）

### Key Entities

- **BatchImportRequest**: 匯入請求，包含純文字內容、語言類型、條目類型
- **BatchImportResult**: 匯入結果，包含成功/重複/失敗數量與明細
- **ParsedRecord**: 解析後的單筆紀錄，包含 content、posTag、note

---

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: 使用者可在 30 秒內完成 100 筆紀錄的批次匯入
- **SC-002**: 重複檢測準確率 100%（同語言、同內容、不區分大小寫）
- **SC-003**: 格式解析成功率 95% 以上（針對符合規範的輸入）
- **SC-004**: 匯入結果摘要包含足夠資訊讓使用者確認匯入狀態

---

## Assumptions

- 若檔案內含「單字」「片語」「句型文法」標題，系統會依標題自動判斷 entryType；若無標題，使用者需指定 entryType
- 詞性標記出現在內容與中文意思之間
- 中文意思永遠是最後一個欄位（以中文字元開頭判斷）
- 日文內容可能包含「／」符號（如 `たべる／食べる`），這是日文的常見標記方式
