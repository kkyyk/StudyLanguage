# Quick Start: 批次匯入學習紀錄

**Feature**: 003-batch-import | **Date**: 2026-01-21

## 概覽

此功能允許使用者透過 API 批次匯入學習紀錄，支援 Markdown 格式的純文字內容。

---

## 前端操作（批次匯入頁面）

1. 開啟系統後點擊「📥 批次匯入」頁籤
2. 選擇語言（英文/日文）與預設類型（單字/片語/文法）
3. 在文字區域貼上或輸入內容（每行一筆紀錄）
4. 點擊「📥 匯入」，等待結果顯示

**結果說明**：
- ✅ 成功、⚠️ 重複、❌ 失敗數量會顯示於摘要
- 若有重複或失敗，明細會自動展開
- 僅支援文字貼上/輸入，不提供檔案上傳

---

## API 端點

```
POST /api/learningrecords/batch-import
Content-Type: application/json
```

---

## 基本使用範例

### 匯入英文單字

```json
{
  "content": "## 單字\nbelly n. 肚子\napple n. 蘋果\nrun v. 跑步",
  "langType": 0
}
```

### 匯入日文單字

```json
{
  "content": "## 單字\nたべる／食べる　V. 吃\nのむ　v. 喝",
  "langType": 1
}
```

### 匯入片語

```json
{
  "content": "## 片語\nbreak the habit of ~ 戒掉~的習慣\npick up groceries 買菜，買雜貨",
  "langType": 0
}
```

### 無標題時指定類型

```json
{
  "content": "belly n. 肚子\napple n. 蘋果",
  "langType": 0,
  "defaultEntryType": 0
}
```

---

## 支援格式

### 單字格式

```
內容 詞性. 中文意思
```

範例：
- `belly n. 肚子`
- `run v. 跑步`
- `beautiful adj. 美麗的`
- `quickly adv. 快速地`

### 片語格式

```
片語內容 中文意思
```

範例：
- `break the habit of ~ 戒掉~的習慣`
- `pick up groceries 買菜，買雜貨`

### 文法格式

```
句型結構 中文說明
```

範例：
- `used to + V. 以前(常常、習慣)做某事`

---

## 詞性標記

支援以下格式（不區分大小寫）：

| 縮寫 | 中文 | 對應詞性 |
|------|------|----------|
| n. | 名詞 | Noun |
| v. | 動詞 | Verb |
| adj. | 形容詞 | Adjective |
| adv. | 副詞 | Adverb |

---

## Markdown 標題

使用 `##` 標題自動判斷條目類型：

```markdown
## 單字
belly n. 肚子
apple n. 蘋果

## 片語
break the habit of ~ 戒掉~的習慣

## 文法
used to + V. 以前做某事
```

支援的標題：
- 單字: `## 單字` / `## Word` / `## Words`
- 片語: `## 片語` / `## Phrase` / `## Phrases`
- 文法: `## 文法` / `## Grammar` / `## 句型`

---

## 回應格式

```json
{
  "successCount": 3,
  "duplicateCount": 1,
  "failedCount": 1,
  "duplicates": [
    {
      "lineNumber": 4,
      "originalLine": "apple n. 蘋果",
      "reason": "資料庫已存在",
      "parsedContent": "apple",
      "parsedNote": "蘋果"
    }
  ],
  "failures": [
    {
      "lineNumber": 5,
      "originalLine": "invalid",
      "reason": "格式無法解析",
      "parsedContent": null,
      "parsedNote": null
    }
  ],
  "createdRecords": [
    {
      "id": "550e8400-e29b-41d4-a716-446655440000",
      "langType": 0,
      "entryType": 0,
      "content": "belly",
      "posTag": 0,
      "note": "肚子",
      "createdDate": "2026-01-21T10:30:00",
      "modifiedDate": "2026-01-21T10:30:00"
    }
  ]
}
```

---

## 錯誤處理

### 空內容

```json
// 400 Bad Request
{
  "title": "驗證錯誤",
  "status": 400,
  "errors": {
    "content": ["Content 不可為空"]
  }
}
```

### 格式無法解析

不會回傳錯誤，會記錄在 `failures` 陣列中。

---

## 限制

- Content 最大 500 字元
- Note 最大 2000 字元
- 超過限制的紀錄會記錄在 `failures` 中

---

## cURL 範例

```bash
curl -X POST http://localhost:5000/api/learningrecords/batch-import \
  -H "Content-Type: application/json" \
  -d '{
    "content": "## 單字\nbelly n. 肚子\napple n. 蘋果",
    "langType": 0
  }'
```

---

## 注意事項

1. **重複檢測**：同語言、同內容（不區分大小寫）視為重複
2. **空行處理**：空行會被自動跳過
3. **全形空格**：全形空格（　）與半形空格皆視為分隔符號
4. **日文特殊字元**：支援「／」符號（如 `たべる／食べる`）
