# 語言學習紀錄系統 - 軟體設計規格書 (SDD)

## 1. 專案概述 (Project Overview)
本系統旨在協助繁體中文使用者在每日學習英日語時，能快速、精確地記錄單字、片語及文法。核心價值在於提供「即時去重」與「歷程回溯」功能，確保學習資料的唯一性與組織性。

---

## 2. 系統架構 (System Architecture)

### 2.1 模組劃分
- **輸入處理模組 (Input Processor)**：負責接收使用者輸入、觸發即時比對邏輯。
- **儲存與檢索模組 (Storage & Query)**：管理本地或雲端資料庫，執行 CRUD 操作。
- **UI 渲染模組 (UI Renderer)**：處理下拉選單動態生成與歷史紀錄列表展示。

---

## 3. 功能規格 (Functional Specifications)

### 3.1 紀錄新增功能 (Data Entry)
* **自由紀錄 (Free Logging)**：使用者可輸入文字內容。
* **即時去重檢查 (Duplicate Check)**：
    * **邏輯**：當輸入欄位失去焦點 (onBlur) 或點擊儲存時，系統檢索資料庫。
    * **反饋**：若內容已存在，系統應提示：「*此內容已於 YYYY-MM-DD 紀錄過*」。
* **文法類別標籤 (Grammar Categorization)**：
    * 提供固定下拉選單，選項包含：
        * `n.` (名詞)
        * `v.` (動詞)
        * `adj.` (形容詞)
        * `adv.` (副詞)
    * 使用者選取後，系統應於該標籤後方開啟文字區域，紀錄具體語法說明。

### 3.2 歷史檢視功能 (History Review)
* **日期回溯**：
    * 提供行事曆或日期選取器 (Date Picker)。
    * 使用者可切換日期查看當天儲存的所有單字、片語及文法。
* **展示欄位**：
    * 時間戳記
    * 類別 (單字/片語/文法)
    * 內容主體
    * 補充說明/詞性

---

## 4. 資料庫設計 (Database Design)

### 4.1 資料表結構: `learning_records`

| 欄位 (Field) | 型態 (Type) | 必填 | 說明 |
| :--- | :--- | :--- | :--- |
| `record_id` | PK (UUID) | Yes | 唯一識別碼 |
| `lang_type` | Enum | Yes | 語言類型 (EN, JP) |
| `entry_type` | Enum | Yes | 紀錄類別 (Word, Phrase, Grammar) |
| `content` | String | Yes | 紀錄的主體文字 |
| `pos_tag` | String | No | 詞性 (n/v/adj/adv)，僅文法與單字使用 |
| `note` | Text | No | 使用者詳細備註 |
| `created_date` | Date | Yes | 儲存日期 (用於檢索歷史) |

---

## 5. 使用者介面需求 (UI Requirements)

### 5.1 繁體中文介面
- 系統所有按鈕、提示語、錯誤訊息均須使用**繁體中文 (zh-TW)**。
- 支援全形標點符號輸入。

### 5.2 操作流程
1. 使用者選擇類別 (單字/片語/文法)。
2. 若選文法，先從下拉選單選擇 `n/v/adj/adv`。
3. 輸入文字，系統同步執行 `Unique_Check(content)`。
4. 點擊「儲存」併入當日紀錄。
5. 切換至「歷史」分頁，可點選日期檢視舊有內容。