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
- Q: 批次匯入前端輸入方式？ → A: 只支援文字貼上/輸入（多行 textarea），不提供檔案上傳
- Q: 匯入結果明細預設展開規則？ → A: 只在有重複/失敗時自動展開，其他維持收合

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

### User Story 6 - 批次匯入前端介面 (Priority: P1)

使用者可以透過網頁介面使用批次匯入功能，在頁面上貼上或輸入 Markdown 格式的學習紀錄文字內容（僅支援文字貼上/輸入，不提供檔案上傳），選擇語言與預設條目類型後執行匯入。

**Why this priority**: 沒有前端介面，使用者無法方便地使用批次匯入功能，必須仰賴開發者工具或命令列呼叫 API。

**Independent Test**: 開啟批次匯入頁面，在文字區域貼入 5 筆單字，點擊「匯入」按鈕，頁面應顯示匯入成功的摘要。

**Acceptance Scenarios**:

1. **Given** 使用者在頁籤看到「批次匯入」選項，**When** 點擊該頁籤，**Then** 顯示批次匯入表單介面
2. **Given** 批次匯入頁面已開啟，**When** 使用者看到表單，**Then** 表單包含：文字輸入區域、語言選擇（EN/JP）、預設條目類型選擇（Word/Phrase/Grammar）
3. **Given** 使用者在文字區域輸入內容並選擇語言，**When** 點擊「匯入」按鈕，**Then** 系統呼叫批次匯入 API 並顯示載入狀態
4. **Given** 使用者想匯入檔案，**When** 檢視表單選項，**Then** 僅提供文字貼上/輸入，不提供檔案上傳
5. **Given** 文字輸入區域為空，**When** 使用者點擊「匯入」按鈕，**Then** 按鈕應為停用狀態或顯示驗證錯誤
6. **Given** 使用者正在匯入中，**When** 匯入進行中，**Then** 按鈕顯示載入狀態且不可重複點擊

---

### User Story 7 - 匯入結果前端展示 (Priority: P2)

匯入完成後，前端頁面顯示清楚易讀的結果摘要，包含成功/重複/失敗的數量統計，以及可展開的詳細清單。

**Why this priority**: 使用者需要在介面上確認匯入結果，了解哪些紀錄成功、哪些被跳過或失敗。

**Independent Test**: 匯入一份混合內容的檔案，頁面應顯示數量摘要卡片與可展開的明細清單。

**Acceptance Scenarios**:

1. **Given** 匯入完成且有成功紀錄，**When** 查看結果區域，**Then** 顯示成功數量（綠色/正向樣式）
2. **Given** 匯入完成且有重複紀錄，**When** 查看結果區域，**Then** 顯示重複數量（黃色/警告樣式），可展開查看重複清單
3. **Given** 匯入完成且有失敗紀錄，**When** 查看結果區域，**Then** 顯示失敗數量（紅色/錯誤樣式），可展開查看失敗原因
4. **Given** 重複清單已展開，**When** 查看清單項目，**Then** 每筆顯示原始行文字與重複原因
5. **Given** 失敗清單已展開，**When** 查看清單項目，**Then** 每筆顯示原始行文字與失敗原因
6. **Given** 匯入成功後，**When** 使用者切換到歷史紀錄頁籤，**Then** 新匯入的紀錄應出現在列表中
7. **Given** 匯入結果包含重複或失敗，**When** 結果區域顯示，**Then** 對應的明細清單應自動展開（無重複/失敗則維持收合）

---

### User Story 8 - 格式範例與使用說明 (Priority: P3)

批次匯入頁面提供格式說明與範例，幫助使用者了解支援的輸入格式。

**Why this priority**: 提升使用者體驗，但非核心功能，可在基本功能完成後再加入。

**Independent Test**: 開啟批次匯入頁面，應能看到格式說明或範例連結/區塊。

**Acceptance Scenarios**:

1. **Given** 使用者開啟批次匯入頁面，**When** 查看頁面，**Then** 頁面包含格式說明區塊或「查看範例」按鈕
2. **Given** 使用者點擊「查看範例」或展開說明區塊，**When** 內容展開，**Then** 顯示單字、片語、文法的輸入格式範例
3. **Given** 格式範例已顯示，**When** 使用者查看範例，**Then** 範例包含：英文單字（`belly n. 肚子`）、日文單字（`たべる／食べる　V. 吃`）、片語（`break the habit of ~ 戒掉~的習慣`）

---

### Edge Cases

#### 後端解析

- 空檔案：回傳成功但 successCount=0
- 格式不符的行：跳過並記錄到 failures
- 批次內重複：僅保留第一筆，其餘標記為 duplicates
- 無詞性標記：posTag 設為 null
- 內容超過 500 字元：記錄到 failures
- 備註超過 2000 字元：記錄到 failures
- 全形空格與半形空格混用：皆視為分隔符號
- 日文使用全形空格（　）作為分隔符號

#### 前端介面

- 空白輸入：匯入按鈕停用，不允許提交
- 超長輸入：文字區域無字數上限（由後端逐行檢查），但可考慮顯示行數提示
- 匯入中斷網路：顯示錯誤訊息，允許重試
- 快速連點匯入按鈕：防止重複提交（按鈕在載入中停用）
- 匯入成功後清空表單：讓使用者可繼續匯入下一批
- 全部失敗：結果區域仍顯示統計，強調失敗原因

---

## Requirements *(mandatory)*

### Functional Requirements

#### 後端 API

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

#### 前端介面

- **FR-101**: 前端 MUST 在導覽頁籤中新增「批次匯入」選項
- **FR-102**: 前端 MUST 提供多行文字輸入區域供使用者貼入 Markdown 內容
- **FR-103**: 前端 MUST 提供語言選擇（EN/JP）下拉選單或選項按鈕
- **FR-104**: 前端 MUST 提供預設條目類型選擇（Word/Phrase/Grammar）
- **FR-105**: 前端 MUST 提供「匯入」按鈕，點擊後呼叫 `POST /api/learningrecords/batch-import`
- **FR-106**: 前端 MUST 在匯入進行中顯示載入狀態並停用按鈕
- **FR-107**: 前端 MUST 在匯入完成後顯示結果摘要（成功/重複/失敗數量）
- **FR-108**: 前端 MUST 提供可展開的重複與失敗明細清單
- **FR-109**: 前端 MUST 在 API 錯誤時顯示錯誤訊息
- **FR-110**: 前端 MUST 在匯入成功後清空文字輸入區域（方便連續匯入）
- **FR-111**: 前端 SHOULD 提供格式說明或範例區塊
- **FR-112**: 前端 MUST 在文字區域為空時停用匯入按鈕
- **FR-113**: 前端 MUST 僅支援文字貼上/輸入，不提供檔案上傳
- **FR-114**: 前端 MUST 在有重複或失敗時自動展開對應明細；無重複/失敗時維持收合

### Key Entities

#### 後端

- **BatchImportRequest**: 匯入請求，包含純文字內容、語言類型、條目類型
- **BatchImportResult**: 匯入結果，包含成功/重複/失敗數量與明細
- **ParsedRecord**: 解析後的單筆紀錄，包含 content、posTag、note

#### 前端

- **BatchImportForm (Vue Component)**: 批次匯入表單組件，包含文字輸入、語言選擇、條目類型選擇、匯入按鈕
- **BatchImportResult (Vue Component)**: 匯入結果展示組件，包含統計數字與可展開的明細清單

---

## Success Criteria *(mandatory)*

### Measurable Outcomes

#### 後端

- **SC-001**: 使用者可在 30 秒內完成 100 筆紀錄的批次匯入
- **SC-002**: 重複檢測準確率 100%（同語言、同內容、不區分大小寫）
- **SC-003**: 格式解析成功率 95% 以上（針對符合規範的輸入）
- **SC-004**: 匯入結果摘要包含足夠資訊讓使用者確認匯入狀態

#### 前端

- **SC-101**: 使用者可在 3 步內完成批次匯入操作（切換頁籤 → 貼上內容 → 點擊匯入）
- **SC-102**: 匯入結果在 API 回應後 1 秒內顯示於畫面
- **SC-103**: 使用者可清楚區分成功、重複、失敗的紀錄（透過顏色或圖示）
- **SC-104**: 匯入成功後，使用者可在歷史紀錄頁籤立即看到新匯入的紀錄

---

## Assumptions

- 若檔案內含「單字」「片語」「句型文法」標題，系統會依標題自動判斷 entryType；若無標題，使用者需指定 entryType
- 詞性標記出現在內容與中文意思之間
- 中文意思永遠是最後一個欄位（以中文字元開頭判斷）
- 日文內容可能包含「／」符號（如 `たべる／食べる`），這是日文的常見標記方式
