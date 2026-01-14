# 📚 StudyLanguage - 外文自主學習紀錄系統

一個簡潔高效的外語學習紀錄管理系統，支援英文和日文學習內容的記錄與查詢。

## ✨ 功能特色

### 基礎功能
- 📝 **學習紀錄管理**：新增、編輯、刪除學習紀錄
- 🔍 **智慧去重**：即時檢查重複內容，避免重複記錄
- 🏷️ **分類標籤**：支援單字、片語、文法分類，可選詞性標籤
- 🌐 **多語言**：支援英文 (EN) 和日文 (JP)

### 查詢與篩選 (Feature 002)
- 📄 **分頁瀏覽**：支援 20-50 筆/頁的分頁顯示
- 🌍 **語言篩選**：快速篩選英文或日文紀錄
- 🔤 **詞性篩選**：依名詞、動詞、形容詞、副詞或無詞性篩選
- 🔎 **關鍵字搜尋**：在內容 (Content) 或備註 (Note) 中模糊搜尋
- 🗓️ **日期篩選**：按日期查看歷史紀錄
- 🧹 **快速清除**：一鍵清除所有篩選條件
- ⚡ **即時查詢**：每次查詢皆從資料庫即時讀取，確保資料一致性
- 🚀 **效能優化**：透過資料庫索引優化，10,000 筆資料查詢 <2 秒

## 🛠️ 技術架構

- **後端**：ASP.NET Core 8.0
- **資料庫**：SQLite（開發）/ SQL Server（生產）
- **ORM**：Entity Framework Core 8.0
- **前端**：Vue.js 3（無 build，靜態檔案，本地載入）
- **日誌**：Serilog
- **測試**：xUnit + FluentAssertions + Moq

## 📌 專案內容

本專案是一個「前後端同倉庫、可本地或 Docker 部署」的外文自主學習紀錄系統：後端提供 REST API 與靜態檔案服務，前端以 SPA 形式掛載在同一個 ASP.NET Core 應用程式中。

### 架構分層（以 src/ 為準）

- **API 層**：`src/StudyLanguage.Api/`
  - `Program.cs` 負責 DI、EF Provider 切換、Swagger、Static Files 與 SPA fallback（`MapFallbackToFile("index.html")`）
  - `Controllers/` 提供 CRUD、去重檢查、日期清單與健康檢查端點
  - `wwwroot/` 內含前端頁面與 Vue 組件，啟動後由同一站台直接提供
- **Core 層**：`src/StudyLanguage.Core/`
  - 定義 `LearningRecord` 實體、列舉（語言/類型/詞性）與服務/Repository 介面
- **Infrastructure 層**：`src/StudyLanguage.Infrastructure/`
  - EF Core `AppDbContext`、`LearningRecordRepository`（資料存取）
  - `LearningRecordService`（業務規則、時間戳、日誌、PosTag 驗證）

### 前端組成（以 wwwroot/ 為準）

- 入口頁面：`src/StudyLanguage.Api/wwwroot/index.html`
- Vue 應用：`src/StudyLanguage.Api/wwwroot/js/app.js`
- 主要組件：`RecordForm`（新增）、`DatePicker`（日期篩選）、`RecordList`（列表/編輯/刪除）
- 共用模組：`constants.js`（選項常數/Label helper）、`RadioGroup.js`（radio UI 元件）

## 🧠 前端（Vue）內容流程與應用（以本專案為準）

本專案前端採用 **Vue 3（無 build、本地載入）**：

- 使用 `index.html` 直接以 `<script>` 載入 `vue.global.js` 與各個組件檔案（不是 Vite/webpack 專案）
- 每個組件以「單一 JS 檔」輸出一個 Vue component 物件（例如 `const DatePicker = { ... }`）
- `app.js` 透過 `createApp({...})` 建立根應用，並用 `app.component(...)` 註冊全域組件

### 1) 應用啟動與頁籤切換

- 入口：`index.html` 會依序載入：
  - `constants.js`（前端選項與 label helper）
  - `components/*.js`（各組件）
  - `app.js`（建立 Vue App 並 mount 到 `#app`）
- 根狀態（Root state）在 `app.js`：
  - `activeTab`: 控制顯示「新增」或「歷史」頁籤（用 `v-show` 切換）
  - `selectedDate`: 歷史查詢的日期條件（透過 props 傳給 `DatePicker` 與 `RecordList`）

### 2) 組件溝通方式（props / emits）

本專案沒有使用 Vuex/Pinia，全靠 **props 下傳** + **事件上拋 (emits)** 來串接流程：

- `DatePicker`
  - props: `selectedDate`
  - emits: `date-selected`
  - 行為：使用者選日期 → `this.$emit('date-selected', dateOrNull)` → 根應用更新 `selectedDate`
- `RecordList`
  - props: `selectedDate`
  - emits: `record-updated`, `record-deleted`
  - 行為：當 props 或篩選條件變更 → watcher 觸發 `loadRecords()` 重新查詢
- `RecordForm`
  - emits: `record-created`
  - 行為：新增成功 → 通知根應用 → 根應用協調重新載入列表與日期選單

### 3) 歷史查詢的資料流（最常用）

1. 切到「歷史紀錄」頁籤：根應用可觸發 `RecordList.loadRecords()`（避免第一次進入空白）
2. `DatePicker.mounted()` 呼叫 `GET /api/learningrecords/dates` 載入日期下拉清單
3. 使用者選日期：`DatePicker` 透過 `date-selected` 把值丟回根應用
4. 根應用更新 `selectedDate` 後，`RecordList` 的 watcher 會自動重查 `GET /api/learningrecords/paged`
5. `RecordList` 收到結果後更新：
  - `records`（頁面顯示資料）
  - `totalCount/totalPages/hasNextPage/hasPreviousPage`（分頁 UI）

### 4) 前端查詢的關鍵實作點

- QueryString 組裝：使用 `URLSearchParams()`，只在有篩選條件時 append
- 競爭條件處理：`RecordList` 使用 `AbortController`，快速切換篩選時會取消前一次查詢
- 預設值策略（重要）：
  - 日期：用 `null` 表示「所有日期」，送 API 時 **不帶** `date` 參數
  - 語言：用空字串 `''` 表示「全部」，送 API 時 **不帶** `langType` 參數

## 🔌 Vue 對應 Web API 的方式（本專案）

本專案使用原生 `fetch` 呼叫後端 API（同站台 `/api/...` 路徑），沒有 axios。

### 常見互動 → API 對應表

| UI 行為 | Vue 組件/方法 | API | 備註 |
|---|---|---|---|
| 載入日期清單 | `DatePicker.loadAvailableDates()` | `GET /api/learningrecords/dates` | 回傳 `DateTime[]`（前端轉成 `YYYY-MM-DD` 顯示） |
| 分頁查詢（含篩選） | `RecordList.loadRecords()` | `GET /api/learningrecords/paged` | QueryString：`langType`/`posTag`/`keyword`/`date`/`page`/`pageSize` |
| 新增紀錄 | `RecordForm.submit()` | `POST /api/learningrecords` | JSON body；成功後 emits `record-created` |
| 即時去重檢查 | `RecordForm.checkDuplicate()` | `POST /api/learningrecords/check-duplicate` | onBlur 觸發；回傳是否重複與日期 |
| 更新紀錄 | `RecordList.saveEdit()` | `PUT /api/learningrecords/{id}` | JSON body；409 表示內容重複 |
| 刪除紀錄 | `RecordList.confirmDelete()` | `DELETE /api/learningrecords/{id}` | 204 表示成功 |

### 分頁查詢的前端組裝範例

```js
const params = new URLSearchParams();
if (selectedLangType) params.append('langType', selectedLangType);
if (selectedPosTag !== null) params.append('posTag', selectedPosTag);
if (keyword?.trim()) params.append('keyword', keyword.trim());
if (selectedDate) params.append('date', selectedDate);
params.append('page', currentPage);
params.append('pageSize', pageSize);
const url = '/api/learningrecords/paged?' + params.toString();
```

### POST/PUT 的 JSON Body 範例

```js
await fetch('/api/learningrecords', {
  method: 'POST',
  headers: { 'Content-Type': 'application/json' },
  body: JSON.stringify(payload)
});
```

## 🏗️ Vue 架構全覽（本專案）

這一段不是通用的 Vue 教科書，而是「以本專案寫法」整理出完整架構，方便你後續維護/擴充。

### 1) 技術選型與限制

- **Vue 版本**：Vue 3（使用 `vue.global.js`）
- **無 build/無 bundler**：沒有 Vite/Webpack、沒有單檔元件 `.vue`
  - 優點：部署簡單（跟著 API 一起發佈靜態檔即可）
  - 限制：
    - 沒有 ESModule import/export（目前用全域變數 + 依序載入）
    - `<script>` 載入順序很重要（先 constants → components → app）

### 2) 資料夾與檔案角色

- `src/StudyLanguage.Api/wwwroot/index.html`
  - SPA 入口頁、載入順序、掛載點 `#app`
- `src/StudyLanguage.Api/wwwroot/js/app.js`
  - Root app：全域狀態（`activeTab`, `selectedDate`）、跨組件協調、事件處理
- `src/StudyLanguage.Api/wwwroot/js/constants.js`
  - 前端選項常數（語言/類型/詞性）與 label helper（避免各組件重複）
- `src/StudyLanguage.Api/wwwroot/js/components/*.js`
  - 每個檔案一個 Vue component 物件（Options API）
  - 由 `app.js` 註冊成全域組件後在 `index.html` 中使用

### 3) Options API 使用方式（本專案慣例）

每個 component 大致遵循這個結構：

- `props`: 從父層接收狀態（例：`selectedDate`）
- `data()`: 組件內部狀態（例：`records`, `isLoading`, `selectedLangType`）
- `computed`: 衍生資料（例：`formattedDates`、選項清單）
- `watch`: 監聽狀態變化並觸發副作用（例：篩選條件改變就 `loadRecords()`）
- `methods`: 行為（呼叫 API、emit 事件、更新 UI）
- `template`: 使用 template string 內嵌 HTML（綁定 `v-model`、`v-if`、事件等）

### 4) 狀態放哪裡？（Root vs Component）

本專案的狀態分層是：

- Root（`app.js`）
  - 放「跨組件共享」或「需要協調」的狀態：
    - `activeTab`（頁籤）
    - `selectedDate`（DatePicker 與 RecordList 共用）
- Component（各自 data）
  - 放「只影響自己」的 UI/查詢狀態：
    - `RecordList`: `selectedLangType`, `selectedPosTag`, `searchKeyword`, 分頁狀態、`AbortController`
    - `DatePicker`: `availableDates`, `isLoading`, `error`
    - `RecordForm`: 表單欄位、去重警告狀態

這種做法的好處是：不用 Vuex/Pinia 也能清楚分責；缺點是跨組件協調要靠 emits + refs。

### 5) 組件通訊與事件規格

- 子 → 父：使用 `emits` + `this.$emit(...)`
  - `DatePicker`：`date-selected`（payload 為 `string` 或 `null`）
  - `RecordForm`：`record-created`
  - `RecordList`：`record-updated` / `record-deleted`
- 父 → 子：props +（少量）`ref` 呼叫方法
  - 例：新增/刪除後，Root 透過 `this.$refs.datePicker.loadAvailableDates()` 讓日期清單刷新

### 6) Template 常見指令（你會一直用到）

- `v-model`：表單雙向綁定（input/select/radio）
- `v-if / v-else-if / v-else`：Loading/Error/Empty 狀態切換
- `v-for`：列表渲染（records、日期選項）
- `@click / @change / @keydown.enter`：事件綁定
- `:value / :disabled / :key`：屬性綁定

### 7) 非同步呼叫與錯誤處理模式

- `fetch` + `async/await`
- Loading 與錯誤訊息：通常用 `isLoading` / `error` 控制畫面
- 競爭條件：`RecordList` 用 `AbortController` 取消前次請求，避免快速切換篩選造成舊回應覆蓋新狀態

### 8) 擴充功能時的建議做法

- 新增一個新 UI 行為時，優先決定：
  - 這是 root 狀態（跨組件）？還是 component 狀態（只影響自己）？
- 新增新選項/label：優先加到 `constants.js`，再由各組件引用
- 新增新 API 呼叫：
  - 在對應的組件內新增一個 method（例如 `loadSomething()`）
  - 需要多組件共用時，再考慮抽一個 `wwwroot/js/api.js`（目前尚未建立）

## 🐛 Vue 除錯指南（本專案）

### 1) 最快定位：看 Network + Console

1. 打開瀏覽器 DevTools → Network
2. 進入「歷史紀錄」頁籤，觀察是否呼叫：
  - `/api/learningrecords/dates`
  - `/api/learningrecords/paged?...`
3. 點開 request URL 檢查 query string 是否符合預期（例如日期為所有日期時不應帶 `date=`）
4. Console 看是否有 `AbortError`（快速切換時正常）或其他例外

### 2) 在 VS Code 下中斷點（推薦位置）

- 日期相關：`DatePicker.selectDate`、`DatePicker.loadAvailableDates`
- 分頁查詢：`RecordList.loadRecords`（看 params 是怎麼 append）
- 篩選觸發：`RecordList` 的 `watch`（確認哪個 state 變更導致 reload）
- 新增/去重：`RecordForm.checkDuplicate`、`RecordForm.submit`

### 3) 常見 bug 排查清單

- `select` 顯示不符合預期：檢查 `:value` 是否與 `<option value>` 型別一致（字串/數字/null）
- 篩選送錯參數：確認「全部」/「所有日期」的 sentinel 值（本專案：日期 `null`、語言 `''`）
- 快速切換篩選後列表閃爍：確認 `AbortController` 是否正常 abort 舊請求
- 後端回 400/409/500：先看 response body（本專案通常會回 `{ error: ... }` 或 conflict 訊息）

## 🧩 功能（行為以 src/ + tests/ 為準）

### 1) 新增學習紀錄（US1）

- 前端在「新增紀錄」頁籤填寫：語言（EN/JP）、類型（Word/Phrase/Grammar）、內容、備註
- 提交後呼叫 `POST /api/learningrecords`，成功回傳 `201 Created` 並重置表單
- 內容與備註有長度限制：內容 500、備註 2000（由後端 DTO 的 DataAnnotations 驗證）

### 2) 即時去重檢查（US2）

- 前端在內容欄位離開焦點時呼叫 `POST /api/learningrecords/check-duplicate`
- 若重複，回傳 `isDuplicate=true` 並附帶 `existingRecordDate`（tests 亦驗證不區分大小寫）
- 新增或更新時若內容與同語言既有紀錄重複，API 會回傳 `409 Conflict`

### 3) 歷史紀錄檢視與分頁查詢（US3 + Feature 002）

- `DatePicker` 透過 `GET /api/learningrecords/dates` 取得「有紀錄的日期」清單
- 選擇日期後，`RecordList` 透過 `GET /api/learningrecords/paged` 載入紀錄
- **分頁控制**：支援上/下頁、頁碼跳轉、每頁 20-50 筆選擇
- **多條件篩選**：
  - 語言類型 (langType)：EN/JP/全部
  - 詞性 (posTag)：名詞/動詞/形容詞/副詞/無詞性/全部
  - 關鍵字 (keyword)：模糊搜尋 Content 或 Note 欄位
  - 日期 (date)：指定日期篩選
- **即時資料**：使用 `AsNoTracking()` 確保每次查詢皆讀取最新資料
- **並行控制**：使用 `AbortController` 避免快速切換篩選時的競爭條件
- 列表支援進入編輯模式與刪除

### 4) 編輯 / 刪除（US3）

- 編輯：`PUT /api/learningrecords/{id}`
  - 若找不到紀錄回 `404 Not Found`
  - 若更新內容與其他紀錄重複回 `409 Conflict`（排除自己：excludeId 由後端邏輯處理）
- 刪除：`DELETE /api/learningrecords/{id}`，成功回 `204 No Content`；不存在回 `404 Not Found`

### 5) 詞性標籤規則（US4）

- 類型為 `Phrase` 時，`PosTag` 必須為 `null`（tests 覆蓋：Phrase 帶 PosTag 會回 `400 Bad Request`）
- 類型為 `Word` / `Grammar` 時，`PosTag` 可選；前端預設為「名詞」

### 6) 健康檢查

- `GET /health` 回傳基本狀態資訊（另有 `/health/detailed` 供檢視環境資訊）

## 🔄 系統流程（摘要）

### 新增流程

1. 使用者在 `RecordForm` 輸入內容，onBlur 觸發去重檢查（`POST /api/learningrecords/check-duplicate`）
2. 提交時呼叫 `POST /api/learningrecords`
3. Controller 先做 ModelState 驗證 → 再做去重檢查（同語言、內容不區分大小寫）
4. Service 執行 PosTag 規則驗證（Phrase 必須為 null）並設定 `CreatedDate/ModifiedDate`（UTC）
5. Repository 寫入資料庫，API 回 `201`，前端重置表單並通知 app 重新載入日期清單

### 歷史查詢流程

1. 切到「歷史紀錄」頁籤時：`DatePicker` 載入 dates → 使用者選日
2. `RecordList` 以日期查詢 `GET /api/learningrecords?date=...`，後端以 `CreatedDate` 的 date-only 範圍過濾

### 編輯/刪除流程

- 編輯：`RecordList` 送出 `PUT` → 後端檢查存在/去重/PosTag → 更新 `ModifiedDate` → 回傳更新後資料
- 刪除：`RecordList` 送出 `DELETE` → 後端檢查存在 → 刪除成功回 `204` → 前端同步更新列表並重新載入日期清單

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
| GET | `/api/learningrecords/paged` | **分頁查詢**（支援語言/詞性/關鍵字/日期篩選） |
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

### 2026-01-14 Feature 002: 歷史紀錄增強功能

**新增功能**:
- ✅ 分頁查詢 API (`GET /api/learningrecords/paged`)
- ✅ 語言類型篩選（EN/JP/全部）
- ✅ 詞性篩選（名詞/動詞/形容詞/副詞/無詞性/全部）
- ✅ 關鍵字搜尋（模糊比對 Content/Note，支援 Enter 鍵）
- ✅ 清除全部篩選按鈕
- ✅ 分頁控制 UI（上/下頁、頁碼跳轉、每頁筆數選擇器）

**技術優化**:
- ✅ 資料庫索引優化（LangType+CreatedDate、PosTag+CreatedDate 複合索引）
- ✅ 即時無緩存查詢（AsNoTracking + 無 ResponseCache）
- ✅ 前端並行請求控制（AbortController 避免競爭條件）
- ✅ 分頁刪除邊界處理（自動調整頁碼）
- ✅ 結構化日誌記錄（Serilog）
- ✅ 完整 API 文件（Swagger XML 註解）

**測試覆蓋**:
- 新增 28 個 Contract 測試
- 新增 38 個 Unit 測試
- 新增 5 個 Integration 測試
- 新增 10 個 Performance 測試
- **總測試數**: 139/139 通過 ✅

**效能指標**:
- 10,000 筆資料查詢效能 <2 秒 ✅
- 支援語言/詞性/關鍵字混合篩選 ✅
- 分頁切換響應時間 <1 秒 ✅

MIT License

## 🤝 貢獻

歡迎提交 Issue 和 Pull Request！

## 📅 更新日誌

### 2026-01-14 README 補充專案說明

- 新增「專案內容 / 功能 / 系統流程」段落，依 `src/` 與 `tests/` 的實作與測試行為整理
- 更正前端描述為「Vue.js 3 無 build、本地載入、由 ASP.NET Core 靜態檔案提供」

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

### 2026-01-14 前端 UI 優化與 Bug 修復

- **UI 佈局調整**：
  - 歷史紀錄篩選區域改為 Flex 佈局，整理欄位排列以提升操作體驗。
- **互動優化**：
  - **語言篩選** 與 **詞性篩選** 從下拉選單 (Select) 改為 **單選按鈕 (Radio Buttons)**，減少點擊次數。
- **Bug 修復**：
  - 修復語言篩選 API (paged) 在資料庫層面無法正確翻譯 `ToString()` 導致的 500 錯誤。
  - 修復日期與語言篩選預設值處理問題，確保"所有日期"和"全部"選項正確顯示與運作。
  - 修復 Vue select 元素動態綁定空值的問題，改用靜態屬性確保正確匹配。

### 2026-01-14 開發環境優化

- **VS Code 設定**：
  - 新增 `.vscode/launch.json` - 提供 4 種偵錯設定（web/attach/API-only/production）
  - 新增 `.vscode/tasks.json` - 提供 11 種常用任務（build/test/EF migrations 等）
  - 更新 `.vscode/settings.json` - 優化 .NET 專案設定與檔案排除規則
  - 更新 `.gitignore` - 允許提交 VS Code debug 設定檔但忽略個人設定

