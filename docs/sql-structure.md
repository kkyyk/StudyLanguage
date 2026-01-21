# SQL 結構說明（StudyLanguage）

本文件整理專案目前的資料庫結構，依 EF Core Migration 與實體設定為準。

## 1) 資料表總覽

- **LearningRecords**
  - 專案唯一主要資料表，存放學習紀錄。

## 2) LearningRecords 欄位定義

> 以下型別以 **SQLite migration** 產出為準；若使用 SQL Server，實際型別由 EF Core Provider 進行對應轉換。

| 欄位 | SQLite 型別 | Nullable | 說明 |
|---|---|---|---|
| Id | TEXT | 否 | 主鍵（GUID） |
| LangType | INTEGER | 否 | 語言類型（enum 以 int 儲存） |
| EntryType | INTEGER | 否 | 條目類型（enum 以 int 儲存） |
| Content | TEXT | 否 | 內容（最大 500 字元） |
| PosTag | INTEGER | 是 | 詞性（enum 以 int 儲存；可為 null） |
| Note | TEXT | 是 | 備註（最大 2000 字元） |
| CreatedDate | TEXT | 否 | 建立時間 |
| ModifiedDate | TEXT | 否 | 修改時間 |

### 資料長度與必要性
- `Content`：必填，最大長度 500。
- `Note`：可選，最大長度 2000。
- `LangType`、`EntryType`、`CreatedDate`、`ModifiedDate`：必填。
- `PosTag`：可為 null。

## 3) 索引與約束

### 主鍵
- **PK_LearningRecords**：`Id`

### 唯一索引（去重）
- **IX_LearningRecords_LangType_Content**（唯一）
  - 欄位：`LangType`, `Content`
  - 用途：同語言內容不可重複

### 一般索引（查詢優化）
- **IX_LearningRecords_CreatedDate**
  - 欄位：`CreatedDate`
  - 用途：日期查詢加速

- **IX_LearningRecords_LangType_CreatedDate**
  - 欄位：`LangType`, `CreatedDate`
  - 排序：`LangType` ASC、`CreatedDate` DESC
  - 用途：語言篩選 + 分頁查詢效能

- **IX_LearningRecords_PosTag_CreatedDate**
  - 欄位：`PosTag`, `CreatedDate`
  - 排序：`PosTag` ASC、`CreatedDate` DESC
  - 用途：詞性篩選 + 分頁查詢效能

## 4) Enum 儲存方式

以下欄位皆以 **int** 儲存：
- `LangType`（語言類型）
- `EntryType`（條目類型）
- `PosTag`（詞性；nullable）

## 5) Migration 來源

- `InitialCreate`：建立 `LearningRecords` 與基礎索引
- `AddPagedQueryIndexes`：新增分頁查詢相關索引（LangType/PosTag + CreatedDate）
