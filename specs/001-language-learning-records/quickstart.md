# Quickstart: 外文自主學習紀錄系統

快速啟動指南，讓你在 5 分鐘內開始開發或部署系統。

---

## 📋 Prerequisites

### 開發環境

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) 或 [VS Code](https://code.visualstudio.com/) + C# 擴充套件
- Git

### Docker 部署（可選）

- [Docker Desktop](https://www.docker.com/products/docker-desktop/)

---

## 🚀 快速開始（開發模式）

### 1. Clone 專案

```bash
git clone <repository-url>
cd StudyLanguage
```

### 2. 還原套件並建置

```bash
dotnet restore
dotnet build
```

### 3. 初始化資料庫（SQLite）

```bash
cd src/StudyLanguage.Api
dotnet ef database update
```

### 4. 啟動應用程式

```bash
dotnet run
```

### 5. 開啟瀏覽器

前往 `http://localhost:5000` 即可使用系統。

---

## 🐳 Docker 部署（MSSQL）

### 1. 建置並啟動容器

```bash
docker-compose up -d --build
```

### 2. 檢查狀態

```bash
docker-compose ps
```

### 3. 存取應用程式

前往 `http://localhost:5000`

### 4. 停止容器

```bash
docker-compose down
```

### 5. 完整清除（含資料）

```bash
docker-compose down -v
```

---

## 📁 專案結構

```
src/
├── StudyLanguage.Api/          # Web API 主專案
│   ├── wwwroot/                # Vue.js 前端 (SPA)
│   └── Controllers/            # API Controllers
├── StudyLanguage.Core/         # 業務邏輯
└── StudyLanguage.Infrastructure/  # 資料存取

tests/
├── StudyLanguage.Api.Tests/    # 整合測試
├── StudyLanguage.Core.Tests/   # 單元測試
└── StudyLanguage.Contract.Tests/  # 契約測試
```

---

## 🧪 執行測試

### 全部測試

```bash
dotnet test
```

### 單元測試

```bash
dotnet test tests/StudyLanguage.Core.Tests
```

### 契約測試

```bash
dotnet test tests/StudyLanguage.Contract.Tests
```

---

## ⚙️ 配置說明

### 資料庫切換

編輯 `appsettings.json`：

```json
{
  "DatabaseProvider": "Sqlite",  // 或 "SqlServer"
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=studylanguage.db"
  }
}
```

### 環境變數（Docker）

| 變數 | 說明 | 預設值 |
|------|------|--------|
| `ASPNETCORE_ENVIRONMENT` | 執行環境 | Production |
| `DatabaseProvider` | 資料庫類型 | SqlServer |
| `ConnectionStrings__DefaultConnection` | 連線字串 | - |

---

## 🔌 API 端點

| Method | Endpoint | 說明 |
|--------|----------|------|
| GET | `/api/learningrecords` | 取得紀錄列表 |
| POST | `/api/learningrecords` | 新增紀錄 |
| GET | `/api/learningrecords/{id}` | 取得單筆紀錄 |
| PUT | `/api/learningrecords/{id}` | 更新紀錄 |
| DELETE | `/api/learningrecords/{id}` | 刪除紀錄 |
| POST | `/api/learningrecords/check-duplicate` | 去重檢查 |
| GET | `/api/learningrecords/dates` | 取得有紀錄的日期 |

完整 API 文件請參考 `specs/001-language-learning-records/contracts/openapi.yaml`

---

## 🎯 User Stories 對應

| User Story | API 端點 | 前端組件 |
|------------|----------|----------|
| US1: 新增學習紀錄 | POST `/api/learningrecords` | RecordForm.js |
| US2: 即時去重檢查 | POST `/api/learningrecords/check-duplicate` | RecordForm.js |
| US3: 歷史紀錄檢視 | GET `/api/learningrecords?date=` | RecordList.js |
| US4: 詞性標籤選擇 | (前端邏輯) | RecordForm.js |

---

## 🛠️ 常見問題

### Q: 資料庫遷移失敗？

```bash
# 重新建立遷移
dotnet ef migrations remove
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### Q: Docker 容器無法連線 MSSQL？

等待 MSSQL 完全啟動（約 30 秒），或檢查 `docker-compose logs db`。

### Q: 前端修改後沒反應？

清除瀏覽器快取或使用無痕模式。開發時建議停用快取。

---

## 📚 相關文件

- [spec.md](spec.md) - 功能規格
- [plan.md](plan.md) - 實作計畫
- [research.md](research.md) - 技術研究
- [data-model.md](data-model.md) - 資料模型
- [contracts/openapi.yaml](contracts/openapi.yaml) - API 契約
