# 📚 StudyLanguage - 外文自主學習紀錄系統

一個簡潔高效的外語學習紀錄管理系統，支援英文和日文學習內容的記錄與查詢。

## ✨ 功能特色

- 📝 **學習紀錄管理**：新增、編輯、刪除學習紀錄
- 🔍 **智慧去重**：即時檢查重複內容，避免重複記錄
- 🏷️ **分類標籤**：支援單字、片語、文法分類，可選詞性標籤
- 📅 **日期篩選**：按日期查看歷史紀錄
- 🌐 **多語言**：支援英文 (EN) 和日文 (JP)

## 🛠️ 技術架構

- **後端**：ASP.NET Core 8.0
- **資料庫**：SQLite（開發）/ SQL Server（生產）
- **ORM**：Entity Framework Core 8.0
- **前端**：Vue.js 3 (CDN)
- **日誌**：Serilog
- **測試**：xUnit + FluentAssertions + Moq

## 🚀 快速開始

### 系統需求

- .NET 8.0 SDK
- (可選) Docker Desktop

### 本地開發

```bash
# 1. Clone 專案
git clone <repository-url>
cd StudyLanguage

# 2. 還原套件
dotnet restore

# 3. 執行資料庫遷移
cd src/StudyLanguage.Api
dotnet ef database update

# 4. 啟動應用程式
dotnet run

# 5. 開啟瀏覽器
# http://localhost:5050
```

### Docker 部署

```bash
# 使用 Docker Compose 啟動（含 MSSQL）
cd docker
docker-compose up -d

# 查看服務狀態
docker-compose ps

# 停止服務
docker-compose down
```

## 📖 API 文件

啟動應用程式後，可透過 Swagger UI 查看完整 API 文件：

- **開發環境**：http://localhost:5050/swagger
- **生產環境**：http://your-domain/swagger

### 主要端點

| 方法 | 端點 | 描述 |
|------|------|------|
| GET | `/api/learningrecords` | 取得所有紀錄（支援日期篩選） |
| GET | `/api/learningrecords/{id}` | 取得單筆紀錄 |
| POST | `/api/learningrecords` | 新增紀錄 |
| PUT | `/api/learningrecords/{id}` | 更新紀錄 |
| DELETE | `/api/learningrecords/{id}` | 刪除紀錄 |
| POST | `/api/learningrecords/check-duplicate` | 檢查內容是否重複 |
| GET | `/api/learningrecords/dates` | 取得有紀錄的日期列表 |
| GET | `/health` | 健康檢查 |

## 🧪 測試

```bash
# 執行所有測試
dotnet test

# 執行特定測試
dotnet test --filter "FullyQualifiedName~CreateTests"

# 產生測試覆蓋率報告
dotnet test --collect:"XPlat Code Coverage"
```

## 📁 專案結構

```
StudyLanguage/
├── src/
│   ├── StudyLanguage.Core/          # 核心層（實體、介面、列舉）
│   ├── StudyLanguage.Infrastructure/ # 基礎設施層（Repository、Service、EF）
│   └── StudyLanguage.Api/           # API 層（Controllers、DTOs、前端）
├── tests/
│   └── StudyLanguage.Tests/         # 單元測試與整合測試
├── docker/
│   ├── Dockerfile                    # 多階段建置 Dockerfile
│   ├── docker-compose.yml           # Docker Compose 配置
│   └── .dockerignore                # Docker ignore 配置
└── specs/                           # 需求規格文件
```

## 📊 資料模型

### LearningRecord 學習紀錄

| 欄位 | 類型 | 描述 |
|------|------|------|
| Id | Guid | 唯一識別碼 |
| LangType | Enum | 語言類型 (EN/JP) |
| EntryType | Enum | 條目類型 (Word/Phrase/Grammar) |
| Content | string | 學習內容（最多 500 字元） |
| PosTag | Enum? | 詞性標籤 (Noun/Verb/Adjective/Adverb) |
| Note | string | 備註（最多 2000 字元） |
| CreatedDate | DateTime | 建立時間 |
| ModifiedDate | DateTime | 修改時間 |

## 🔧 設定檔

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=studylanguage.db"
  },
  "DatabaseProvider": "Sqlite",
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information"
    }
  }
}
```

### 環境變數

| 變數 | 描述 | 預設值 |
|------|------|--------|
| `ASPNETCORE_ENVIRONMENT` | 執行環境 | Development |
| `DatabaseProvider` | 資料庫類型 | Sqlite |
| `ConnectionStrings__DefaultConnection` | 連接字串 | - |

## 📄 授權

MIT License

## 🤝 貢獻

歡迎提交 Issue 和 Pull Request！

## 📅 更新日誌

### 2026-01-14 前端模組化重構

- **新增共用模組**：
  - `constants.js` - 集中管理語言、類型、詞性選項常數與輔助方法
  - `RadioGroup.js` - 可複用的單選按鈕群組組件
- **組件重構**：
  - `RecordForm.js` 與 `RecordList.js` 改用共用模組，減少重複程式碼
  - 選項標籤統一由 `CONSTANTS` 模組提供，便於後續維護
- **程式碼優化**：
  - 移除冗餘的內嵌 Radio Button HTML，改用 `<radio-group>` 組件
  - 選項資料與顯示邏輯分離，提升可讀性

### 2026-01-14 前端優化更新

- **UI 調整**：
  - 新增紀錄表單中，**提交按鈕** 與 **語言類型** 欄位已移至最上方，方便操作。
  - 將下拉式選單 (Select) 全面改為 **單選按鈕 (Radio Buttons)**，減少點擊次數。
  - 「內容」與「備註」欄位調整至語言選項下方。
- **列表編輯優化**：
  - 同步調整編輯模式佈局，欄位順序與新增表單保持一致。
  - 編輯模式中移除了詞性標籤的「未指定」選項。
  - 支援 **Ctrl + Enter** 快速儲存編輯。
- **預設值優化**：
  - 新增紀錄時，**詞性標籤** 預設為 **名詞 (Noun)**，不再預設為未指定。
- **操作優化**：
  - 支援 **Ctrl + Enter** 快速提交表單。
  - 必填欄位增加紅色星號標示。
