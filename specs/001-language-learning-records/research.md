# Research: 外文自主學習紀錄系統

**Date**: 2026-01-12  
**Feature**: 001-language-learning-records

## Research Tasks

本研究解決 Technical Context 中的技術選型問題，並記錄最佳實踐。

---

## 1. ASP.NET Core 8.0 Web API 架構選擇

### Decision: 使用 Controller-based API（非 Minimal APIs）

**Rationale**:
- 使用者明確要求不使用 Minimal APIs
- Controller-based 提供更清晰的程式碼組織結構
- 更適合中大型專案的維護和擴展
- 內建支援 API 版本控制、過濾器、屬性路由

**Alternatives Considered**:
- Minimal APIs: 更簡潔但組織性較差，不符合使用者要求
- FastEndpoints: 第三方框架，增加學習曲線

**Best Practices**:
```csharp
// 使用 [ApiController] 屬性自動模型驗證
[ApiController]
[Route("api/[controller]")]
public class LearningRecordsController : ControllerBase
{
    // 依賴注入服務
    private readonly ILearningRecordService _service;
    
    // 明確的 HTTP 方法屬性
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<LearningRecordDto>), 200)]
    public async Task<IActionResult> GetAll() { }
}
```

---

## 2. Entity Framework Core 多資料庫支援策略

### Decision: 使用 EF Core Provider 模式 + 配置切換

**Rationale**:
- EF Core 原生支援多種資料庫 Provider
- 透過 `appsettings.json` 配置切換，無需改動程式碼
- SQLite 適合開發/測試，MSSQL 適合 Docker 生產環境

**Implementation Pattern**:
```csharp
// Program.cs 中根據配置選擇 Provider
var dbProvider = builder.Configuration.GetValue<string>("DatabaseProvider");

if (dbProvider == "SqlServer")
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(connectionString));
}
else
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlite(connectionString));
}
```

**Configuration**:
```json
// appsettings.Development.json (SQLite)
{
  "DatabaseProvider": "Sqlite",
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=studylanguage.db"
  }
}

// appsettings.Production.json (MSSQL in Docker)
{
  "DatabaseProvider": "SqlServer",
  "ConnectionStrings": {
    "DefaultConnection": "Server=db;Database=StudyLanguage;User=sa;Password=..."
  }
}
```

**Alternatives Considered**:
- Dapper: 更輕量但需手寫 SQL，跨資料庫支援較差
- ADO.NET: 過於底層，開發效率低

---

## 3. Vue.js 3 CDN 整合方式（無 Vue CLI）

### Decision: 使用 Vue 3 CDN + 單檔組件（Options API）

**Rationale**:
- 使用者不熟悉 Vue CLI，避免建置工具複雜度
- CDN 方式零配置，直接在 HTML 中引入
- Options API 比 Composition API 更直觀易懂
- 靜態檔案部署於 ASP.NET Core `wwwroot` 目錄

**Implementation Pattern**:
```html
<!-- index.html -->
<!DOCTYPE html>
<html lang="zh-TW">
<head>
    <meta charset="UTF-8">
    <title>外文自主學習紀錄系統</title>
    <script src="https://unpkg.com/vue@3/dist/vue.global.js"></script>
</head>
<body>
    <div id="app">
        <nav-tabs :active-tab="activeTab" @change="activeTab = $event"></nav-tabs>
        <record-form v-if="activeTab === 'add'" @saved="loadRecords"></record-form>
        <record-list v-if="activeTab === 'history'" :records="records"></record-list>
    </div>
    <script src="js/components/NavTabs.js"></script>
    <script src="js/components/RecordForm.js"></script>
    <script src="js/components/RecordList.js"></script>
    <script src="js/app.js"></script>
</body>
</html>
```

```javascript
// js/app.js
const { createApp } = Vue;

const app = createApp({
    data() {
        return {
            activeTab: 'add',
            records: []
        };
    },
    methods: {
        async loadRecords() {
            const response = await fetch('/api/learningrecords');
            this.records = await response.json();
        }
    },
    mounted() {
        this.loadRecords();
    }
});

// 註冊組件
app.component('nav-tabs', NavTabs);
app.component('record-form', RecordForm);
app.component('record-list', RecordList);

app.mount('#app');
```

**Alternatives Considered**:
- Vue CLI / Vite: 需要 Node.js 建置，使用者不熟悉
- React CDN: 同樣可行，但 Vue 語法更直觀
- jQuery: 過時，不適合 SPA 架構

---

## 4. 去重檢查效能優化

### Decision: 資料庫索引 + 不區分大小寫比對

**Rationale**:
- 使用 `LOWER()` 函數或 `COLLATE NOCASE`（SQLite）實現不區分大小寫
- 在 `(lang_type, LOWER(content))` 建立複合索引加速查詢
- 查詢在 1 秒內完成（SC-002 要求）

**Implementation**:
```csharp
// LearningRecordService.cs
public async Task<LearningRecord?> CheckDuplicate(string content, LanguageType langType, Guid? excludeId = null)
{
    var query = _context.LearningRecords
        .Where(r => r.LangType == langType && r.Content.ToLower() == content.ToLower());
    
    if (excludeId.HasValue)
        query = query.Where(r => r.Id != excludeId.Value);
    
    return await query.FirstOrDefaultAsync();
}
```

```sql
-- SQLite Migration
CREATE INDEX IX_LearningRecords_LangType_Content 
ON LearningRecords (LangType, Content COLLATE NOCASE);

-- MSSQL Migration  
CREATE INDEX IX_LearningRecords_LangType_Content 
ON LearningRecords (LangType, Content);
-- MSSQL 預設即為 case-insensitive collation
```

---

## 5. 結構化日誌（Serilog）配置

### Decision: Serilog + JSON 格式 + Correlation ID

**Rationale**:
- 符合 Constitution III（Structured Observability）要求
- Serilog 是 .NET 生態系最成熟的結構化日誌框架
- 支援多種 Sink（Console、File、Seq 等）

**Implementation**:
```csharp
// Program.cs
builder.Host.UseSerilog((context, config) =>
{
    config
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext()
        .Enrich.WithCorrelationId()
        .WriteTo.Console(new JsonFormatter());
});

// 中介軟體加入 Correlation ID
app.Use(async (context, next) =>
{
    var correlationId = context.Request.Headers["X-Correlation-ID"].FirstOrDefault() 
        ?? Guid.NewGuid().ToString();
    context.Response.Headers["X-Correlation-ID"] = correlationId;
    
    using (LogContext.PushProperty("CorrelationId", correlationId))
    {
        await next();
    }
});
```

---

## 6. Docker 部署配置

### Decision: Multi-stage Build + Docker Compose

**Rationale**:
- Multi-stage build 減少最終映像大小
- Docker Compose 協調 API + MSSQL 容器

**Dockerfile** (Multi-stage Build):
```dockerfile
# ============================================
# Stage 1: Build
# ============================================
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# 複製 solution 和專案檔案（利用 Docker 快取）
COPY ["src/StudyLanguage.Api/StudyLanguage.Api.csproj", "src/StudyLanguage.Api/"]
COPY ["src/StudyLanguage.Core/StudyLanguage.Core.csproj", "src/StudyLanguage.Core/"]
COPY ["src/StudyLanguage.Infrastructure/StudyLanguage.Infrastructure.csproj", "src/StudyLanguage.Infrastructure/"]

# 還原 NuGet 套件
RUN dotnet restore "src/StudyLanguage.Api/StudyLanguage.Api.csproj"

# 複製所有原始碼
COPY . .

# 建置專案
WORKDIR "/src/src/StudyLanguage.Api"
RUN dotnet build "StudyLanguage.Api.csproj" -c Release -o /app/build

# ============================================
# Stage 2: Publish
# ============================================
FROM build AS publish
RUN dotnet publish "StudyLanguage.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# ============================================
# Stage 3: Runtime
# ============================================
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# 設定非 root 使用者（安全性最佳實踐）
RUN adduser --disabled-password --gecos '' appuser && chown -R appuser /app
USER appuser

# 複製發布成品
COPY --from=publish /app/publish .

# 設定環境變數
ENV ASPNETCORE_URLS=http://+:80
ENV ASPNETCORE_ENVIRONMENT=Production

# 健康檢查
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
    CMD curl -f http://localhost:80/health || exit 1

# 暴露連接埠
EXPOSE 80

# 啟動應用程式
ENTRYPOINT ["dotnet", "StudyLanguage.Api.dll"]
```

**docker-compose.yml**:
```yaml
version: '3.8'

services:
  # ============================================
  # API 服務
  # ============================================
  api:
    build:
      context: .
      dockerfile: docker/Dockerfile
    container_name: studylanguage-api
    ports:
      - "5000:80"
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - DatabaseProvider=SqlServer
      - ConnectionStrings__DefaultConnection=Server=db;Database=StudyLanguage;User=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True
    depends_on:
      db:
        condition: service_healthy
    networks:
      - studylanguage-network
    restart: unless-stopped

  # ============================================
  # MSSQL 資料庫服務
  # ============================================
  db:
    image: mcr.microsoft.com/mssql/server:2022-latest
    container_name: studylanguage-db
    environment:
      - ACCEPT_EULA=Y
      - SA_PASSWORD=YourStrong@Passw0rd
      - MSSQL_PID=Express
    ports:
      - "1433:1433"
    volumes:
      - mssql_data:/var/opt/mssql
    networks:
      - studylanguage-network
    healthcheck:
      test: /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "YourStrong@Passw0rd" -C -Q "SELECT 1" || exit 1
      interval: 10s
      timeout: 3s
      retries: 10
      start_period: 30s
    restart: unless-stopped

# ============================================
# 網路配置
# ============================================
networks:
  studylanguage-network:
    driver: bridge

# ============================================
# 資料卷配置
# ============================================
volumes:
  mssql_data:
    driver: local
```

**docker-compose.override.yml** (開發環境覆蓋):
```yaml
version: '3.8'

services:
  api:
    build:
      context: .
      dockerfile: docker/Dockerfile
      target: build  # 使用 build 階段，支援熱重載
    volumes:
      - ./src:/src  # 掛載原始碼
    environment:
      - ASPNETCORE_ENVIRONMENT=Development
      - DOTNET_USE_POLLING_FILE_WATCHER=1
    command: ["dotnet", "watch", "run", "--project", "src/StudyLanguage.Api/StudyLanguage.Api.csproj"]
```

**.dockerignore**:
```
# Git
.git
.gitignore

# IDE
.vs
.vscode
*.user
*.suo

# Build outputs
**/bin
**/obj
**/out

# Test results
**/TestResults

# Documentation (not needed in image)
docs/
specs/
*.md

# Docker
docker-compose*.yml
Dockerfile*
.dockerignore

# Misc
*.log
.env
```

---

## Summary of Decisions

| Topic | Decision | Key Rationale |
|-------|----------|---------------|
| Backend Framework | ASP.NET Core 8.0 Controller-based | 使用者要求，組織性佳 |
| ORM | Entity Framework Core 8.0 | 多資料庫支援，型別安全 |
| Database | SQLite (dev) / MSSQL (prod) | 配置切換，零改動 |
| Frontend | Vue.js 3 CDN (Options API) | 無需建置工具，直觀 |
| Logging | Serilog + JSON | 結構化日誌標準 |
| Deployment | Docker Compose | MSSQL + API 協調 |

---

## Unresolved Items

無。所有技術選型已確定。
