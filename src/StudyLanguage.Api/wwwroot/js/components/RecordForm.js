// RecordForm.js - 學習紀錄表單組件
// T037: 新增學習紀錄表單，含字元計數顯示與 500 字元上限驗證

const RecordForm = {
  data() {
    return {
      form: {
        langType: 0,      // 0=EN, 1=JP
        entryType: 0,     // 0=Word, 1=Phrase, 2=Grammar
        content: '',
        posTag: null,     // 0=Noun, 1=Verb, 2=Adjective, 3=Adverb
        note: ''
      },
      isSubmitting: false,
      submitError: null,
      submitSuccess: false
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
    // 當條目類型改變時，清除詞性標籤（如果是 Phrase）
    'form.entryType'(newVal) {
      if (newVal === 1) { // Phrase
        this.form.posTag = null;
      }
    }
  },
  
  methods: {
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
      this.form.langType = 0;
      this.form.entryType = 0;
      this.form.content = '';
      this.form.posTag = null;
      this.form.note = '';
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
      
      <form @submit.prevent="submitForm" class="record-form">
        <!-- 語言類型 -->
        <div class="form-group">
          <label for="langType">語言類型 <span class="required">*</span></label>
          <select 
            id="langType" 
            v-model.number="form.langType"
            class="form-control"
            required
          >
            <option :value="0">英文 (EN)</option>
            <option :value="1">日文 (JP)</option>
          </select>
        </div>
        
        <!-- 條目類型 -->
        <div class="form-group">
          <label for="entryType">條目類型 <span class="required">*</span></label>
          <select 
            id="entryType" 
            v-model.number="form.entryType"
            class="form-control"
            required
          >
            <option :value="0">單字 (Word)</option>
            <option :value="1">片語 (Phrase)</option>
            <option :value="2">文法 (Grammar)</option>
          </select>
        </div>
        
        <!-- 詞性標籤（條件顯示）-->
        <div v-if="showPosTag" class="form-group">
          <label for="posTag">詞性標籤</label>
          <select 
            id="posTag" 
            v-model.number="form.posTag"
            class="form-control"
          >
            <option :value="null">-- 未指定 --</option>
            <option :value="0">名詞 (Noun)</option>
            <option :value="1">動詞 (Verb)</option>
            <option :value="2">形容詞 (Adjective)</option>
            <option :value="3">副詞 (Adverb)</option>
          </select>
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
            class="form-control"
            :class="{ 'input-error': contentExceedsLimit }"
            rows="3"
            placeholder="輸入要學習的單字、片語或文法..."
            required
          ></textarea>
          <small v-if="contentExceedsLimit" class="error-text">
            內容不得超過 500 個字元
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
        
        <!-- 提交按鈕 -->
        <div class="form-actions">
          <button 
            type="submit" 
            class="btn btn-primary"
            :disabled="!isFormValid || isSubmitting"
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
      </form>
    </div>
  `
};

// 導出組件供其他模組使用
if (typeof module !== 'undefined' && module.exports) {
  module.exports = RecordForm;
}
