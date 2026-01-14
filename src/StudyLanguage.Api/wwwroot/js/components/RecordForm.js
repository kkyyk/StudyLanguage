// RecordForm.js - 學習紀錄表單組件
// T037: 新增學習紀錄表單，含字元計數顯示與 500 字元上限驗證

const RecordForm = {
  data() {
    return {
      form: {
        langType: 0,      // 0=EN, 1=JP
        entryType: 0,     // 0=Word, 1=Phrase, 2=Grammar
        content: '',
        posTag: 0,        // 0=Noun(Default), 1=Verb, 2=Adjective, 3=Adverb
        note: ''
      },
      isSubmitting: false,
      submitError: null,
      submitSuccess: false,
      // T048: 即時去重檢查狀態
      isDuplicateChecking: false,
      duplicateWarning: null,
      existingRecordDate: null
    };
  },
  
  computed: {
    // 計算內容字元數
    contentLength() {
      return this.form.content.length;
    },
    
    // 計算備註字元數
    noteLength() {
      return this.form.note.length;
    },
    
    // 內容是否超過上限
    contentExceedsLimit() {
      return this.contentLength > 500;
    },
    
    // 備註是否超過上限
    noteExceedsLimit() {
      return this.noteLength > 2000;
    },
    
    // 是否顯示詞性選單（僅 Word 或 Grammar 需要）
    showPosTag() {
      return this.form.entryType === 0 || this.form.entryType === 2;
    },
    
    // 表單是否有效
    isFormValid() {
      return this.form.content.trim().length > 0 &&
             !this.contentExceedsLimit &&
             !this.noteExceedsLimit;
    }
  },
  
  watch: {
    // 當條目類型改變時，自動調整詞性標籤
    'form.entryType'(newVal) {
      if (newVal === 1) { // Phrase
        this.form.posTag = null;
      } else { 
        // Word or Grammar: 預設為名詞 (0)
        this.form.posTag = 0;
      }
    }
  },
  
  methods: {
    // T048: 即時去重檢查
    async checkDuplicate() {
      const content = this.form.content.trim();
      
      // 如果內容為空，清除警告
      if (content.length === 0) {
        this.duplicateWarning = null;
        this.existingRecordDate = null;
        return;
      }
      
      this.isDuplicateChecking = true;
      
      try {
        const response = await fetch('/api/learningrecords/check-duplicate', {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json'
          },
          body: JSON.stringify({
            content: content,
            langType: this.form.langType,
            excludeId: null
          })
        });
        
        if (response.ok) {
          const result = await response.json();
          
          if (result.isDuplicate) {
            this.duplicateWarning = '此內容已存在';
            this.existingRecordDate = result.existingRecordDate;
          } else {
            this.duplicateWarning = null;
            this.existingRecordDate = null;
          }
        }
      } catch (error) {
        console.error('去重檢查失敗:', error);
        // 檢查失敗不影響使用者繼續輸入
      } finally {
        this.isDuplicateChecking = false;
      }
    },
    
    async submitForm() {
      if (!this.isFormValid || this.isSubmitting) {
        return;
      }
      
      this.isSubmitting = true;
      this.submitError = null;
      this.submitSuccess = false;
      
      try {
        const response = await fetch('/api/learningrecords', {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json'
          },
          body: JSON.stringify({
            langType: this.form.langType,
            entryType: this.form.entryType,
            content: this.form.content,
            posTag: this.showPosTag ? this.form.posTag : null,
            note: this.form.note || ''
          })
        });
        
        if (response.ok) {
          this.submitSuccess = true;
          this.resetForm();
          
          // 3 秒後隱藏成功訊息
          setTimeout(() => {
            this.submitSuccess = false;
          }, 3000);
          
          // 觸發自訂事件通知父組件
          this.$emit('record-created');
        } else {
          const errorData = await response.json().catch(() => ({}));
          this.submitError = errorData.title || '新增失敗，請稍後再試';
        }
      } catch (error) {
        console.error('提交失敗:', error);
        this.submitError = '網路錯誤，請檢查連線';
      } finally {
        this.isSubmitting = false;
      }
    },
    
    resetForm() {
      this.form.langType 0; // 重置為名詞
      this.form.entryType = 0;
      this.form.content = '';
      this.form.posTag = null;
      this.form.note = '';
      // T048: 清除去重警告
      this.duplicateWarning = null;
      this.existingRecordDate = null;
    },
    
    // T048: 格式化日期顯示
    formatDate(dateString) {
      if (!dateString) return '';
      const date = new Date(dateString);
      return date.toLocaleDateString('zh-TW', {
        year: 'numeric',
        month: '2-digit',
        day: '2-digit'
      });
    }
  },
  
  template: `
    <div class="record-form-container">
      <h2>📝 新增學習紀錄</h2>
      
      <!-- 成功訊息 -->
      <div v-if="submitSuccess" class="alert alert-success">
        ✓ 紀錄新增成功！
      </div>
      
      <!-- 錯誤訊息 -->
      <div v-if="submitError" class="alert alert-error">
        ✗ {{ submitError }}
      </div>
      
      <form @submit.prevent="submitForm" @keydown.ctrl.enter="submitForm" class="record-form">
        
        <!-- 提交按鈕區塊 (移至最上方) -->
        <div class="form-actions" style="margin-top: 0; margin-bottom: 20px;">
          <button 
            type="submit" 
            class="btn btn-primary"
            :disabled="!isFormValid || isSubmitting"
            title="快捷鍵: Ctrl + Enter"
          >
            <span v-if="isSubmitting">提交中...</span>
            <span v-else>✓ 新增紀錄</span>
          </button>
          <button 
            type="button" 
            class="btn btn-secondary"
            @click="resetForm"
            :disabled="isSubmitting"
          >
            清除
          </button>
        </div>

        <!-- 語言類型 (移至最上方) -->
        <div class="form-group">
          <label>語言類型 <span class="required">*</span></label>
          <div class="radio-group">
            <label class="radio-label">
              <input 
                type="radio" 
                v-model.number="form.langType"
                :value="0"
                name="langType"
                required
              />
              <span>英文 (EN)</span>
            </label>
            <label class="radio-label">
              <input 
                type="radio" 
                v-model.number="form.langType"
                :value="1"
                name="langType"
                required
              />
              <span>日文 (JP)</span>
            </label>
          </div>
        </div>

        <!-- 學習內容 -->
        <div class="form-group">
          <label for="content">
            學習內容 <span class="required">*</span>
            <span 
              class="char-counter" 
              :class="{ 'char-counter-warning': contentLength > 450, 'char-counter-error': contentExceedsLimit }"
            >
              {{ contentLength }} / 500
            </span>
          </label>
          <textarea 
            id="content" 
            v-model="form.content"
            @blur="checkDuplicate"
            class="form-control"
            :class="{ 'input-error': contentExceedsLimit }"
            rows="3"
            placeholder="輸入要學習的單字、片語或文法... (Ctrl+Enter 快速提交)"
            required
          ></textarea>
          <small v-if="contentExceedsLimit" class="error-text">
            內容不得超過 500 個字元
          </small>
          <!-- T048: 去重警告訊息 -->
          <small v-if="duplicateWarning" class="duplicate-warning">
            ⚠️ {{ duplicateWarning }}
            <span v-if="existingRecordDate">
              （已於 {{ formatDate(existingRecordDate) }} 新增）
            </span>
          </small>
        </div>
        
        <!-- 備註 -->
        <div class="form-group">
          <label for="note">
            備註
            <span 
              class="char-counter" 
              :class="{ 'char-counter-warning': noteLength > 1800, 'char-counter-error': noteExceedsLimit }"
            >
              {{ noteLength }} / 2000
            </span>
          </label>
          <textarea 
            id="note" 
            v-model="form.note"
            class="form-control"
            :class="{ 'input-error': noteExceedsLimit }"
            rows="4"
            placeholder="輸入例句、用法說明、助記方法等..."
          ></textarea>
          <small v-if="noteExceedsLimit" class="error-text">
            備註不得超過 2000 個字元
          </small>
        </div>
        
        <!-- 條目類型 -->
        <div class="form-group">
          <label>條目類型 <span class="required">*</span></label>
          <div class="radio-group">
            <label class="radio-label">
              <input 
                type="radio" 
                v-model.number="form.entryType"
                :value="0"
                name="entryType"
                required
              />
              <span>單字 (Word)</span>
            </label>
            <label class="radio-label">
              <input 
                type="radio" 
                v-model.number="form.entryType"
                :value="1"
                name="entryType"
                required
              />
              <span>片語 (Phrase)</span>
            </label>
            <label class="radio-label">
              <input 
                type="radio" 
                v-model.number="form.entryType"
                :value="2"
                name="entryType"
                required
              />
              <span>文法 (Grammar)</span>
            </label>
          </div>
        </div>
        
        <!-- 詞性標籤（條件顯示）-->
        <div v-if="showPosTag" class="form-group">
          <label>詞性標籤</label>
          <div class="radio-group">
            <!-- 移除 "未指定" 選項，強制選擇 -->
            <label class="radio-label">
              <input 
                type="radio" 
                v-model.number="form.posTag"
                :value="0"
                name="posTag"
              />
              <span>名詞 (Noun)</span>
            </label>
            <label class="radio-label">
              <input 
                type="radio" 
                v-model.number="form.posTag"
                :value="1"
                name="posTag"
              />
              <span>動詞 (Verb)</span>
            </label>
            <label class="radio-label">
              <input 
                type="radio" 
                v-model.number="form.posTag"
                :value="2"
                name="posTag"
              />
              <span>形容詞 (Adjective)</span>
            </label>
            <label class="radio-label">
              <input 
                type="radio" 
                v-model.number="form.posTag"
                :value="3"
                name="posTag"
              />
              <span>副詞 (Adverb)</span>
            </label>
          </div>
        </div>
        
      </form>
    </div>
  `
};

// 導出組件供其他模組使用
if (typeof module !== 'undefined' && module.exports) {
  module.exports = RecordForm;
}
