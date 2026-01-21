# Research: 批次匯入學習紀錄

**Feature**: 003-batch-import | **Date**: 2026-01-21

## 研究任務清單

基於 Technical Context 中的需求，研究以下項目：

1. 解析規則設計（格式解析）
2. 詞性標記對應規則
3. 中文字元判斷
4. 效能考量（批次處理）
5. 既有架構整合方式

---

## 1. 解析規則設計

### Decision: 使用多階段解析器

**Rationale**: 
- 輸入格式變化多（單字有詞性、片語可能沒有、文法較複雜）
- 使用 Regex 配合狀態機，分階段處理：
  1. 行分割與過濾（空行、標題行）
  2. 詞性識別
  3. 中文備註分離
  4. Content 與 Note 提取

**Alternatives considered**:
- 單一 Regex 解析全部格式 → 太複雜、難維護
- 自定義 Parser combinator → 過度工程，違反 KISS 原則

### 解析流程設計

```
Input Line: "belly n. 肚子"
     │
     ▼
Step 1: Normalize spaces（全形→半形）
     │  Result: "belly n. 肚子"
     ▼
Step 2: Find PosTag marker（n./v./adj./adv./名詞/動詞/形容詞/副詞）
     │  Result: posTag="Noun", remaining="belly 肚子"
     ▼
Step 3: Split by first Chinese character
     │  Result: content="belly", note="肚子"
     ▼
Output: ParsedRecord { Content="belly", PosTag=Noun, Note="肚子" }
```

### 片語特殊處理

```
Input Line: "break the habit of ~ 戒掉~的習慣"
     │
     ▼
Step 1: Normalize spaces
     │
     ▼
Step 2: Find PosTag marker → Not found
     │
     ▼
Step 3: Split by first Chinese character
     │  Result: content="break the habit of ~", note="戒掉~的習慣"
     ▼
Output: ParsedRecord { Content="break the habit of ~", PosTag=null, Note="戒掉~的習慣" }
```

---

## 2. 詞性標記對應規則

### Decision: 支援縮寫與中文，不區分大小寫

**Rationale**: 使用者可能使用各種格式，需要靈活支援。

**對應表**:

| 輸入格式 | 對應 PartOfSpeech |
|----------|-------------------|
| `n.` / `N.` | Noun |
| `名詞` | Noun |
| `v.` / `V.` | Verb |
| `動詞` | Verb |
| `adj.` / `Adj.` / `ADJ.` | Adjective |
| `形容詞` | Adjective |
| `adv.` / `Adv.` / `ADV.` | Adverb |
| `副詞` | Adverb |
| （無標記） | null |

**Regex Pattern**:
```csharp
private static readonly Regex PosTagPattern = new(
    @"\b(n\.|v\.|adj\.|adv\.|名詞|動詞|形容詞|副詞)\b",
    RegexOptions.IgnoreCase | RegexOptions.Compiled);
```

**Alternatives considered**:
- 僅支援英文縮寫 → 使用者可能習慣用中文
- 支援更多詞性（prep., conj.）→ 目前 Enum 僅有四種，暫不擴充

---

## 3. 中文字元判斷

### Decision: 使用 Unicode 範圍判斷

**Rationale**: 中文字元有明確的 Unicode 範圍，可精確識別。

**實作方式**:
```csharp
private static bool IsChinese(char c)
{
    // CJK Unified Ideographs: U+4E00 - U+9FFF
    // CJK Extension A: U+3400 - U+4DBF
    return (c >= '\u4E00' && c <= '\u9FFF') ||
           (c >= '\u3400' && c <= '\u4DBF');
}
```

**分割邏輯**:
- 找到第一個中文字元的位置
- 該位置之前為 Content，之後為 Note
- 需要 Trim 空白

**Alternatives considered**:
- 使用最後一個空格分割 → 片語內有空格會失敗
- 使用正規表達式匹配 → 效能較差

---

## 4. 效能考量

### Decision: 批次資料庫操作，單次交易

**Rationale**: 
- 目標 100 筆在 30 秒內（SC-001）
- 單筆 insert 效率低，批次 insert 效能好

**實作策略**:
1. 解析階段：同步處理，記憶體中操作（快）
2. 重複檢測：一次查詢所有既有 Content（減少 DB round-trip）
3. 批次新增：使用 `AddRangeAsync` + 單次 `SaveChangesAsync`

**效能預估**:
- 解析 100 行：< 10ms（純記憶體操作）
- 查詢既有紀錄：< 100ms（索引查詢）
- 批次新增 100 筆：< 500ms（單次交易）
- 總計：< 1 秒（遠低於 30 秒限制）

**Alternatives considered**:
- 平行解析 → 過度工程，100 筆不需要
- 分批提交（每 10 筆）→ 增加複雜度，效能反而較差

---

## 5. 既有架構整合

### Decision: 遵循現有模式，新增元件

**Rationale**: 專案已有成熟的分層架構，新功能應遵循相同模式。

**整合點**:

| 層級 | 新增項目 | 複用項目 |
|------|----------|----------|
| Core | `IBatchImportService`, Models | `LearningRecord`, Enums |
| Infrastructure | `BatchImportService`, `RecordParser` | `ILearningRecordRepository` |
| Api | DTOs, Controller endpoint | `LearningRecordsController` |

**DI 註冊**:
```csharp
// Program.cs
services.AddScoped<IBatchImportService, BatchImportService>();
services.AddSingleton<IRecordParser, RecordParser>();  // 無狀態，可單例
```

**Alternatives considered**:
- 建立新 Controller (`BatchImportController`) → 功能相關，放在同一 Controller 更清晰
- 新增 Repository 方法 → 複用既有 `AddAsync`，不需新方法

---

## 6. Markdown 標題自動判斷 entryType

### Decision: 解析 `##` 標題行，維護當前 entryType 狀態

**Rationale**: 使用者習慣用 Markdown 標題區分不同類型的紀錄。

**標題對應**:

| 標題文字 | entryType |
|----------|-----------|
| `## 單字` / `## Word` / `## Words` | Word |
| `## 片語` / `## Phrase` / `## Phrases` | Phrase |
| `## 文法` / `## Grammar` / `## 句型` | Grammar |

**解析邏輯**:
```csharp
if (line.StartsWith("##"))
{
    var title = line.TrimStart('#').Trim().ToLowerInvariant();
    currentEntryType = title switch
    {
        "單字" or "word" or "words" => EntryType.Word,
        "片語" or "phrase" or "phrases" => EntryType.Phrase,
        "文法" or "grammar" or "句型" => EntryType.Grammar,
        _ => currentEntryType  // 無法識別則維持原狀態
    };
    continue;  // 標題行不產生紀錄
}
```

**Alternatives considered**:
- 僅支援中文標題 → 英文標題也常見
- 支援任意層級標題（#, ###）→ 增加複雜度，## 最常用

---

## 總結

所有研究項目已完成，無 NEEDS CLARIFICATION 項目。

| 項目 | 決策 | 複雜度 |
|------|------|--------|
| 解析規則 | 多階段解析器 | 低 |
| 詞性對應 | Regex + Dictionary | 低 |
| 中文判斷 | Unicode 範圍 | 低 |
| 效能策略 | 批次操作 + 單次交易 | 低 |
| 架構整合 | 遵循既有模式 | 低 |
| 標題判斷 | 狀態機維護 currentEntryType | 低 |
