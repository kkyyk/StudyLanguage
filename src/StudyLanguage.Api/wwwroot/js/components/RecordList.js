// RecordList.js - 學習紀錄列表組件
// T068: 顯示紀錄列表，支援編輯與刪除
// 已重構：使用 RadioGroup 組件與 CONSTANTS 常數模組

const RecordList = {
  props: {
    selectedDate: {
      type: String,
      default: null
    }
  },
  
  data() {
    return {
      records: [],
      isLoading: false,
      error: null,
      editingRecord: null,
      deleteConfirm: {
        show: false,
        recordId: null,
        recordContent: ''
      }
    };
  },
  
  emits: ['record-updated', 'record-deleted'],
  
  watch: {
    selectedDate() {
      this.loadRecords();
    },
    // T078: 當編輯中的類型變更為 Phrase 時，自動清除詞性標籤
    'editingRecord.entryType': function(newVal) {
      if (this.editingRecord) {
        if (newVal === 1) { // Phrase
          this.editingRecord.posTag = null;
        } else if (this.editingRecord.posTag === null) {
          // 若切換為 Word/Grammar 且目前無詞性，預設為名詞
          this.editingRecord.posTag = 0;
        }
      }
    }
  },
  
  computed: {
    // 使用共用常數
    langOptions() {
      return CONSTANTS.LANG_OPTIONS;
    },
    
    entryTypeOptions() {
      return CONSTANTS.ENTRY_TYPE_OPTIONS;
    },
    
    posTagOptions() {
      return CONSTANTS.POS_TAG_OPTIONS;
    },
    
    groupedRecords() {
      // 按語言和類型分組
      const groups = {
        EN: { Word: [], Phrase: [], Grammar: [] },
        JP: { Word: [], Phrase: [], Grammar: [] }
      };
      
      this.records.forEach(record => {
        const langKey = record.langType === 0 ? 'EN' : 'JP';
        const typeKey = ['Word', 'Phrase', 'Grammar'][record.entryType];
        groups[langKey][typeKey].push(record);
      });
      
      return groups;
    },
    
    hasRecords() {
      return this.records.length > 0;
    },
    
    // 編輯模式是否顯示詞性
    showEditPosTag() {
      return this.editingRecord && this.editingRecord.entryType !== 1;
    }
  },
  
  async mounted() {
    await this.loadRecords();
  },
  
  methods: {
    async loadRecords() {
      this.isLoading = true;
      this.error = null;
      
      try {
        let url = '/api/learningrecords';
        if (this.selectedDate) {
          url += `?date=${this.selectedDate}`;
        }
        
        const response = await fetch(url);
        
        if (response.ok) {
          this.records = await response.json();
        } else {
          this.error = '載入紀錄失敗';
        }
      } catch (error) {
        console.error('載入紀錄失敗:', error);
        this.error = '網路錯誤，請稍後再試';
      } finally {
        this.isLoading = false;
      }
    },
    
    startEdit(record) {
      this.editingRecord = { ...record };
      // 確保 Word/Grammar 類型有預設詞性
      if (this.editingRecord.entryType !== 1 && this.editingRecord.posTag === null) {
        this.editingRecord.posTag = 0;
      }
    },
    
    cancelEdit() {
      this.editingRecord = null;
    },
    
    async saveEdit() {
      if (!this.editingRecord) return;
      
      // T078: 確保 Phrase 類型的 posTag 為 null
      const posTag = this.editingRecord.entryType === 1 ? null : this.editingRecord.posTag;
      
      try {
        const response = await fetch(`/api/learningrecords/${this.editingRecord.id}`, {
          method: 'PUT',
          headers: {
            'Content-Type': 'application/json'
          },
          body: JSON.stringify({
            langType: this.editingRecord.langType,
            entryType: this.editingRecord.entryType,
            content: this.editingRecord.content,
            posTag: posTag,
            note: this.editingRecord.note || ''
          })
        });
        
        if (response.ok) {
          const updatedRecord = await response.json();
          const index = this.records.findIndex(r => r.id === updatedRecord.id);
          if (index !== -1) {
            this.records.splice(index, 1, updatedRecord);
          }
          this.editingRecord = null;
          this.$emit('record-updated', updatedRecord);
        } else if (response.status === 409) {
          alert('此內容已存在於其他紀錄中');
        } else {
          alert('更新失敗，請稍後再試');
        }
      } catch (error) {
        console.error('更新紀錄失敗:', error);
        alert('網路錯誤，請稍後再試');
      }
    },
    
    showDeleteConfirm(record) {
      this.deleteConfirm = {
        show: true,
        recordId: record.id,
        recordContent: record.content
      };
    },
    
    cancelDelete() {
      this.deleteConfirm = {
        show: false,
        recordId: null,
        recordContent: ''
      };
    },
    
    async confirmDelete() {
      const recordId = this.deleteConfirm.recordId;
      this.cancelDelete();
      
      try {
        const response = await fetch(`/api/learningrecords/${recordId}`, {
          method: 'DELETE'
        });
        
        if (response.status === 204) {
          this.records = this.records.filter(r => r.id !== recordId);
          this.$emit('record-deleted', recordId);
        } else {
          alert('刪除失敗，請稍後再試');
        }
      } catch (error) {
        console.error('刪除紀錄失敗:', error);
        alert('網路錯誤，請稍後再試');
      }
    },
    
    formatDate(dateString) {
      const date = new Date(dateString);
      return date.toLocaleString('zh-TW', {
        year: 'numeric',
        month: '2-digit',
        day: '2-digit',
        hour: '2-digit',
        minute: '2-digit'
      });
    },
    
    getLangLabel(langType) {
      return CONSTANTS.getLangLabel(langType);
    },
    
    getTypeLabel(entryType) {
      return CONSTANTS.getTypeLabel(entryType);
    },
    
    getPosLabel(posTag) {
      return CONSTANTS.getPosLabel(posTag);
    }
  },
  
  template: `
    <div class="record-list-container">
      <div v-if="isLoading" class="record-list-loading">
        ⏳ 載入中...
      </div>
      
      <div v-else-if="error" class="alert alert-error">
        {{ error }}
      </div>
      
      <div v-else-if="!hasRecords" class="record-list-empty">
        <p>📭 目前沒有學習紀錄</p>
        <p v-if="selectedDate" class="text-muted">請選擇其他日期或切換至「新增紀錄」頁籤</p>
      </div>
      
      <div v-else class="record-list">
        <div class="record-stats">
          共 {{ records.length }} 筆紀錄
        </div>
        
        <div class="record-items">
          <div 
            v-for="record in records" 
            :key="record.id"
            class="record-item"
          >
            <!-- 檢視模式 -->
            <div v-if="!editingRecord || editingRecord.id !== record.id" class="record-view">
              <div class="record-header">
                <span class="record-badge lang-badge">{{ getLangLabel(record.langType) }}</span>
                <span class="record-badge type-badge">{{ getTypeLabel(record.entryType) }}</span>
                <span v-if="record.posTag !== null" class="record-badge pos-badge">
                  {{ getPosLabel(record.posTag) }}
                </span>
                <span class="record-date">{{ formatDate(record.createdDate) }}</span>
              </div>
              
              <div class="record-content">
                <strong>{{ record.content }}</strong>
              </div>
              
              <div v-if="record.note" class="record-note">
                {{ record.note }}
              </div>
              
              <div class="record-actions">
                <button 
                  class="btn btn-small btn-secondary"
                  @click="startEdit(record)"
                  type="button"
                >
                  ✏️ 編輯
                </button>
                <button 
                  class="btn btn-small btn-danger"
                  @click="showDeleteConfirm(record)"
                  type="button"
                >
                  🗑️ 刪除
                </button>
              </div>
            </div>
            
            <!-- 編輯模式 (使用 RadioGroup 組件) -->
            <div v-else class="record-edit" @keydown.ctrl.enter="saveEdit">
              
              <div class="form-group">
                <label>語言 <span class="required">*</span></label>
                <radio-group
                  v-model="editingRecord.langType"
                  :options="langOptions"
                  :name="'editLangType' + editingRecord.id"
                ></radio-group>
              </div>

              <div class="form-group">
                <label>內容 <span class="required">*</span></label>
                <input 
                  v-model="editingRecord.content" 
                  type="text"
                  class="form-control"
                  maxlength="500"
                  required
                />
              </div>
              
              <div class="form-group">
                <label>備註</label>
                <textarea 
                  v-model="editingRecord.note"
                  class="form-control"
                  rows="3"
                  maxlength="2000"
                ></textarea>
              </div>
              
              <div class="form-group">
                <label>類型 <span class="required">*</span></label>
                <radio-group
                  v-model="editingRecord.entryType"
                  :options="entryTypeOptions"
                  :name="'editEntryType' + editingRecord.id"
                ></radio-group>
              </div>
              
              <div v-if="showEditPosTag" class="form-group">
                <label>詞性</label>
                <radio-group
                  v-model="editingRecord.posTag"
                  :options="posTagOptions"
                  :name="'editPosTag' + editingRecord.id"
                ></radio-group>
              </div>
              
              <div class="record-actions">
                <button 
                  class="btn btn-small btn-primary"
                  @click="saveEdit"
                  type="button"
                  title="快捷鍵: Ctrl + Enter"
                >
                  💾 儲存
                </button>
                <button 
                  class="btn btn-small btn-secondary"
                  @click="cancelEdit"
                  type="button"
                >
                  ✕ 取消
                </button>
              </div>
            </div>
          </div>
        </div>
      </div>
      
      <!-- 刪除確認對話框 -->
      <ConfirmDialog
        :show="deleteConfirm.show"
        title="確認刪除"
        :message="'確定要刪除「' + deleteConfirm.recordContent + '」嗎？此操作無法復原。'"
        confirm-text="刪除"
        cancel-text="取消"
        confirm-class="btn-danger"
        @confirm="confirmDelete"
        @cancel="cancelDelete"
      />
    </div>
  `
};

// 導出組件供其他模組使用
if (typeof module !== 'undefined' && module.exports) {
  module.exports = RecordList;
}
