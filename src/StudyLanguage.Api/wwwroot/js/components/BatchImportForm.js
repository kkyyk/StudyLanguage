// BatchImportForm.js - 批次匯入表單組件
// T042-T056: 批次匯入前端介面、結果展示與格式範例

const BatchImportForm = {
  emits: ['import-completed'],

  data() {
    return {
      content: '',
      langType: 0,
      entryType: 0,
      isImporting: false,
      showExamples: false,
      result: null,
      error: null,
      duplicatesExpanded: false,
      failuresExpanded: false
    };
  },

  computed: {
    langOptions() {
      return CONSTANTS.LANG_OPTIONS;
    },

    entryTypeOptions() {
      return CONSTANTS.ENTRY_TYPE_OPTIONS;
    },

    isFormValid() {
      return this.content.trim().length > 0;
    },

    lineCount() {
      if (this.content.trim().length === 0) return 0;
      return this.content
        .split(/\r?\n/)
        .filter(line => line.trim().length > 0)
        .length;
    },

    hasDuplicates() {
      return this.result?.duplicateCount > 0;
    },

    hasFailures() {
      return this.result?.failedCount > 0;
    }
  },

  methods: {
    toggleExamples() {
      this.showExamples = !this.showExamples;
    },

    resetForm() {
      this.content = '';
      this.result = null;
      this.error = null;
      this.duplicatesExpanded = false;
      this.failuresExpanded = false;
    },

    toggleDuplicates() {
      this.duplicatesExpanded = !this.duplicatesExpanded;
    },

    toggleFailures() {
      this.failuresExpanded = !this.failuresExpanded;
    },

    async submitImport() {
      if (!this.isFormValid || this.isImporting) {
        return;
      }

      this.isImporting = true;
      this.error = null;
      this.result = null;

      try {
        const response = await fetch('/api/learningrecords/batch-import', {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json'
          },
          body: JSON.stringify({
            content: this.content,
            langType: this.langType,
            defaultEntryType: this.entryType
          })
        });

        if (response.ok) {
          const data = await response.json();
          this.result = data;
          this.duplicatesExpanded = data.duplicateCount > 0;
          this.failuresExpanded = data.failedCount > 0;
          this.content = '';
          this.$emit('import-completed');
        } else {
          const errorData = await response.json().catch(() => ({}));
          const errorMessages = errorData.errors?.content?.join('、');
          this.error = errorMessages || errorData.title || errorData.detail || '匯入失敗，請稍後再試';
        }
      } catch (error) {
        console.error('批次匯入失敗:', error);
        this.error = '網路錯誤，請檢查連線';
      } finally {
        this.isImporting = false;
      }
    }
  },

  template: `
    <div class="batch-import-container">
      <h2>📥 批次匯入學習紀錄</h2>

      <!-- 錯誤訊息 -->
      <div v-if="error" class="alert alert-error">
        ✗ {{ error }}
      </div>

      <form @submit.prevent="submitImport" class="batch-import-form">
        <!-- 語言類型 -->
        <div class="form-group">
          <label>語言 <span class="required">*</span></label>
          <radio-group
            v-model="langType"
            :options="langOptions"
            name="batchLangType"
            :full-label="true"
            :required="true"
            :disabled="isImporting"
          ></radio-group>
        </div>

        <!-- 預設條目類型 -->
        <div class="form-group">
          <label>類型 <span class="required">*</span></label>
          <radio-group
            v-model="entryType"
            :options="entryTypeOptions"
            name="batchEntryType"
            :full-label="true"
            :required="true"
            :disabled="isImporting"
          ></radio-group>
        </div>

        <!-- 內容輸入 -->
        <div class="form-group">
          <label for="batchContent">
            📝 內容（每行一筆紀錄）
            <span class="char-counter">共 {{ lineCount }} 行</span>
          </label>
          <textarea
            id="batchContent"
            class="form-control batch-import-textarea"
            v-model="content"
            placeholder="belly n. 肚子\napple n. 蘋果\n..."
            :disabled="isImporting"
          ></textarea>
        </div>

        <!-- 格式範例 -->
        <div class="example-toggle">
          <button type="button" class="btn btn-secondary" @click="toggleExamples">
            {{ showExamples ? '隱藏格式範例' : '💡 查看格式範例' }}
          </button>
        </div>

        <div v-if="showExamples" class="examples-panel">
          <h3>📌 格式範例</h3>
          <div class="example-block">
            <strong>單字</strong>
            <pre>belly n. 肚子
run v. 跑步</pre>
          </div>
          <div class="example-block">
            <strong>片語</strong>
            <pre>break the habit of ~ 戒掉~的習慣
pick up groceries 買菜，買雜貨</pre>
          </div>
          <div class="example-block">
            <strong>文法</strong>
            <pre>used to + V. 以前(常常、習慣)做某事</pre>
          </div>
        </div>

        <!-- 匯入按鈕 -->
        <div class="form-actions">
          <button type="submit" class="btn btn-primary" :disabled="!isFormValid || isImporting">
            <span v-if="isImporting">匯入中...</span>
            <span v-else>📥 匯入</span>
          </button>
          <button type="button" class="btn btn-secondary" @click="resetForm" :disabled="isImporting">
            清除
          </button>
        </div>
      </form>

      <!-- 匯入結果 -->
      <div v-if="result" class="import-result">
        <h3>📊 匯入結果</h3>
        <div class="result-summary">
          <span class="result-success">✅ 成功：{{ result.successCount }} 筆</span>
          <span class="result-warning">⚠️ 重複：{{ result.duplicateCount }} 筆</span>
          <span class="result-error">❌ 失敗：{{ result.failedCount }} 筆</span>
        </div>

        <div v-if="hasDuplicates" class="result-details">
          <button type="button" class="details-toggle" @click="toggleDuplicates">
            {{ duplicatesExpanded ? '▼' : '▶' }} 重複明細 ({{ result.duplicateCount }})
          </button>
          <ul v-show="duplicatesExpanded" class="detail-list">
            <li v-for="item in result.duplicates" :key="item.lineNumber" class="detail-item">
              <span class="detail-line">Line {{ item.lineNumber }}:</span>
              <span class="detail-text">{{ item.originalLine }}</span>
              <span class="detail-reason">→ {{ item.reason }}</span>
            </li>
          </ul>
        </div>

        <div v-if="hasFailures" class="result-details">
          <button type="button" class="details-toggle" @click="toggleFailures">
            {{ failuresExpanded ? '▼' : '▶' }} 失敗明細 ({{ result.failedCount }})
          </button>
          <ul v-show="failuresExpanded" class="detail-list">
            <li v-for="item in result.failures" :key="item.lineNumber" class="detail-item">
              <span class="detail-line">Line {{ item.lineNumber }}:</span>
              <span class="detail-text">{{ item.originalLine }}</span>
              <span class="detail-reason">→ {{ item.reason }}</span>
            </li>
          </ul>
        </div>
      </div>
    </div>
  `
};

// 導出組件供其他模組使用
if (typeof module !== 'undefined' && module.exports) {
  module.exports = BatchImportForm;
}

if (typeof window !== 'undefined') {
  window.BatchImportForm = BatchImportForm;
}
