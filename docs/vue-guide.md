# Vue 前端詳細文件（StudyLanguage）

本文件整理「以本專案寫法為準」的 Vue 3 前端流程、與 Web API 對應方式、架構全覽與除錯指南。

- 專案總覽請先看 README：[`README.md`](../README.md)

---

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

---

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

---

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

每個 component 大致遵循這個結結構：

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

---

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
