# Data Model: 批次匯入學習紀錄

**Feature**: 003-batch-import | **Date**: 2026-01-21

## 概覽

本功能不需要新增資料庫表格，使用既有的 `LearningRecords` 表。新增的是應用層模型（Models）用於請求處理與結果回傳。

---

## 既有實體（不異動）

### LearningRecord

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| Id | Guid | PK, Required | 唯一識別碼 |
| LangType | LanguageType (enum) | Required | 語言類型 (EN=0, JP=1) |
| EntryType | EntryType (enum) | Required | 紀錄類別 (Word=0, Phrase=1, Grammar=2) |
| Content | string | Required, MaxLength(500) | 主體內容 |
| PosTag | PartOfSpeech? (enum) | Optional | 詞性標籤 (Noun=0, Verb=1, Adjective=2, Adverb=3) |
| Note | string? | Optional, MaxLength(2000) | 備註說明 |
| CreatedDate | DateTime | Required | 建立日期 |
| ModifiedDate | DateTime | Required | 最後編輯時間 |

**驗證規則**（既有）:
- Phrase 類型的 PosTag 必須為 null

---

## 新增模型

### BatchImportRequest

> 位置: `src/StudyLanguage.Core/Models/BatchImportRequest.cs`

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| Content | string | Required | Markdown 格式的純文字內容 |
| LangType | LanguageType | Required | 語言類型 |
| DefaultEntryType | EntryType? | Optional | 預設條目類型（無標題時使用） |

**驗證規則**:
- Content 不可為空或僅空白
- 若無 Markdown 標題且 DefaultEntryType 為 null，則使用 Word 作為預設值

---

### ParsedRecord

> 位置: `src/StudyLanguage.Core/Models/ParsedRecord.cs`

| Field | Type | Description |
|-------|------|-------------|
| LineNumber | int | 原始行號（1-based） |
| OriginalLine | string | 原始行文字 |
| Content | string | 解析後的主體內容 |
| PosTag | PartOfSpeech? | 解析後的詞性 |
| Note | string? | 解析後的備註 |
| EntryType | EntryType | 條目類型（來自標題或預設值） |

**狀態**:
- 此模型為解析中間結果，不直接持久化

---

### BatchImportResult

> 位置: `src/StudyLanguage.Core/Models/BatchImportResult.cs`

| Field | Type | Description |
|-------|------|-------------|
| SuccessCount | int | 成功匯入筆數 |
| DuplicateCount | int | 重複筆數 |
| FailedCount | int | 失敗筆數 |
| Duplicates | List&lt;DuplicateItem&gt; | 重複明細 |
| Failures | List&lt;FailureItem&gt; | 失敗明細 |
| CreatedRecords | List&lt;LearningRecord&gt; | 成功建立的紀錄 |

---

### DuplicateItem

> 位置: `src/StudyLanguage.Core/Models/BatchImportResult.cs`（內嵌類別）

| Field | Type | Description |
|-------|------|-------------|
| LineNumber | int | 原始行號 |
| OriginalLine | string | 原始行文字 |
| Reason | string | 重複原因（如「批次內重複」或「資料庫已存在」） |
| ParsedContent | string? | 解析後的 Content |
| ParsedNote | string? | 解析後的 Note |

---

### FailureItem

> 位置: `src/StudyLanguage.Core/Models/BatchImportResult.cs`（內嵌類別）

| Field | Type | Description |
|-------|------|-------------|
| LineNumber | int | 原始行號 |
| OriginalLine | string | 原始行文字 |
| Reason | string | 失敗原因 |
| ParsedContent | string? | 解析後的 Content（如有） |
| ParsedNote | string? | 解析後的 Note（如有） |

**常見失敗原因**:
- 「格式無法解析」
- 「Content 超過 500 字元」
- 「Note 超過 2000 字元」
- 「解析結果為空」

---

## 狀態轉換

```
輸入文字行
    │
    ├─── [空行/標題行] ──→ 跳過
    │
    ├─── [解析失敗] ────→ FailureItem
    │
    └─── [解析成功]
            │
            ├─── [Content > 500] ──→ FailureItem
            │
            ├─── [Note > 2000] ────→ FailureItem
            │
            ├─── [批次內重複] ────→ DuplicateItem
            │
            ├─── [DB 已存在] ─────→ DuplicateItem
            │
            └─── [有效] ──────────→ LearningRecord → 儲存
```

---

## 索引建議

無需新增索引。重複檢測使用既有的 `Content` + `LangType` 查詢，建議確認有以下索引：

```sql
CREATE INDEX IX_LearningRecords_Content_LangType 
ON LearningRecords (Content, LangType);
```

如果沒有，可在未來效能調優時加入。
