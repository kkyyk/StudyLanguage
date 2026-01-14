# Data Model: 外文自主學習紀錄系統

**Date**: 2026-01-12  
**Feature**: 001-language-learning-records

## Entity Overview

本系統包含一個核心實體和三個列舉型別。

---

## Core Entity: LearningRecord

### Description

學習紀錄是系統的核心實體，代表使用者記錄的一筆學習內容（單字、片語或文法）。

### Attributes

| Field | Type | Required | Description | Constraints |
|-------|------|----------|-------------|-------------|
| `id` | UUID (Guid) | Yes | 唯一識別碼 | Primary Key, Auto-generated |
| `lang_type` | Enum | Yes | 語言類型 | EN, JP |
| `entry_type` | Enum | Yes | 紀錄類別 | Word, Phrase, Grammar |
| `content` | String | Yes | 主體內容 | Max 500 chars, Not empty |
| `pos_tag` | Enum | No | 詞性標籤 | N, V, Adj, Adv; 僅 Word/Grammar 可用 |
| `note` | String | No | 備註說明 | Max 2000 chars |
| `created_date` | DateTime | Yes | 建立日期 | Auto-set on create, Immutable |
| `modified_date` | DateTime | Yes | 最後編輯時間 | Auto-update on edit |

### Business Rules

1. **去重規則**: 同一 `lang_type` 下，`content`（不區分大小寫）必須唯一
2. **詞性規則**: `pos_tag` 僅在 `entry_type` 為 Word 或 Grammar 時可設定；Phrase 時必須為 null
3. **時間戳記**: 新建時 `modified_date = created_date`；編輯時僅更新 `modified_date`
4. **內容驗證**: `content` 不可為空白或僅含空白字元

### Indexes

| Index Name | Columns | Type | Purpose |
|------------|---------|------|---------|
| `PK_LearningRecords` | `id` | Primary | 主鍵 |
| `IX_LearningRecords_LangType_Content` | `lang_type`, `content` | Unique (case-insensitive) | 去重檢查 |
| `IX_LearningRecords_CreatedDate` | `created_date` | Non-unique | 日期查詢 |

---

## Enumerations

### LanguageType

語言類型，標識紀錄所屬的目標語言。

| Value | Code | Display (zh-TW) |
|-------|------|-----------------|
| 0 | EN | 英語 |
| 1 | JP | 日語 |

### EntryType

紀錄類別，區分紀錄的性質。

| Value | Code | Display (zh-TW) |
|-------|------|-----------------|
| 0 | Word | 單字 |
| 1 | Phrase | 片語 |
| 2 | Grammar | 文法 |

### PartOfSpeech

詞性標籤，標識單字或文法的詞性分類。

| Value | Code | Display (zh-TW) | Abbreviation |
|-------|------|-----------------|--------------|
| 0 | Noun | 名詞 | n. |
| 1 | Verb | 動詞 | v. |
| 2 | Adjective | 形容詞 | adj. |
| 3 | Adverb | 副詞 | adv. |

---

## C# Entity Definition

```csharp
// StudyLanguage.Core/Entities/LearningRecord.cs
namespace StudyLanguage.Core.Entities;

public class LearningRecord
{
    public Guid Id { get; set; }
    public LanguageType LangType { get; set; }
    public EntryType EntryType { get; set; }
    public string Content { get; set; } = string.Empty;
    public PartOfSpeech? PosTag { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
}

// StudyLanguage.Core/Enums/LanguageType.cs
namespace StudyLanguage.Core.Enums;

public enum LanguageType
{
    EN = 0,  // 英語
    JP = 1   // 日語
}

// StudyLanguage.Core/Enums/EntryType.cs
namespace StudyLanguage.Core.Enums;

public enum EntryType
{
    Word = 0,     // 單字
    Phrase = 1,   // 片語
    Grammar = 2   // 文法
}

// StudyLanguage.Core/Enums/PartOfSpeech.cs
namespace StudyLanguage.Core.Enums;

public enum PartOfSpeech
{
    Noun = 0,       // n. 名詞
    Verb = 1,       // v. 動詞
    Adjective = 2,  // adj. 形容詞
    Adverb = 3      // adv. 副詞
}
```

---

## EF Core Configuration

```csharp
// StudyLanguage.Infrastructure/Data/AppDbContext.cs
namespace StudyLanguage.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public DbSet<LearningRecord> LearningRecords => Set<LearningRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LearningRecord>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Content)
                .IsRequired()
                .HasMaxLength(500);
            
            entity.Property(e => e.Note)
                .HasMaxLength(2000);
            
            entity.Property(e => e.LangType)
                .IsRequired()
                .HasConversion<int>();
            
            entity.Property(e => e.EntryType)
                .IsRequired()
                .HasConversion<int>();
            
            entity.Property(e => e.PosTag)
                .HasConversion<int?>();
            
            entity.Property(e => e.CreatedDate)
                .IsRequired();
            
            entity.Property(e => e.ModifiedDate)
                .IsRequired();
            
            // 去重索引 (case-insensitive handled at query level)
            entity.HasIndex(e => new { e.LangType, e.Content })
                .IsUnique()
                .HasDatabaseName("IX_LearningRecords_LangType_Content");
            
            // 日期查詢索引
            entity.HasIndex(e => e.CreatedDate)
                .HasDatabaseName("IX_LearningRecords_CreatedDate");
        });
    }
}
```

---

## Database Schema (SQL)

### SQLite

```sql
CREATE TABLE LearningRecords (
    Id TEXT PRIMARY KEY,
    LangType INTEGER NOT NULL,
    EntryType INTEGER NOT NULL,
    Content TEXT NOT NULL,
    PosTag INTEGER NULL,
    Note TEXT NULL,
    CreatedDate TEXT NOT NULL,
    ModifiedDate TEXT NOT NULL
);

CREATE UNIQUE INDEX IX_LearningRecords_LangType_Content 
ON LearningRecords (LangType, Content COLLATE NOCASE);

CREATE INDEX IX_LearningRecords_CreatedDate 
ON LearningRecords (CreatedDate);
```

### MSSQL

```sql
CREATE TABLE LearningRecords (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    LangType INT NOT NULL,
    EntryType INT NOT NULL,
    Content NVARCHAR(500) NOT NULL,
    PosTag INT NULL,
    Note NVARCHAR(2000) NULL,
    CreatedDate DATETIME2 NOT NULL,
    ModifiedDate DATETIME2 NOT NULL
);

CREATE UNIQUE INDEX IX_LearningRecords_LangType_Content 
ON LearningRecords (LangType, Content);

CREATE INDEX IX_LearningRecords_CreatedDate 
ON LearningRecords (CreatedDate);
```

---

## DTO Definitions

```csharp
// StudyLanguage.Api/DTOs/LearningRecordDto.cs
namespace StudyLanguage.Api.DTOs;

public record LearningRecordDto(
    Guid Id,
    LanguageType LangType,
    EntryType EntryType,
    string Content,
    PartOfSpeech? PosTag,
    string? Note,
    DateTime CreatedDate,
    DateTime ModifiedDate
);

public record CreateLearningRecordDto(
    LanguageType LangType,
    EntryType EntryType,
    string Content,
    PartOfSpeech? PosTag,
    string? Note
);

public record UpdateLearningRecordDto(
    LanguageType LangType,
    EntryType EntryType,
    string Content,
    PartOfSpeech? PosTag,
    string? Note
);

public record DuplicateCheckResultDto(
    bool IsDuplicate,
    DateTime? OriginalDate,
    string? Message
);
```

---

## State Transitions

```
[New] --Create--> [Active] --Edit--> [Active] --Delete--> [Deleted]
                     │
                     └── modified_date updated on each edit
```

學習紀錄沒有複雜的狀態機，僅有存在與刪除兩種狀態（永久刪除，無軟刪除）。
