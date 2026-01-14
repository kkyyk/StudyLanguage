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
      },
      // T012: US1 語言篩選
      selectedLangType: '',  // ''=全部, 'EN'=英語, 'JP'=日語
      currentPage: 1,
      pageSize: 20,
      // T017-T018: 分頁控制項元數據
      totalCount: 0,
      totalPages: 0,
      hasNextPage: false,
      hasPreviousPage: false,
      // T024: US3 關鍵字搜尋
      searchKeyword: '',
      // T031: US4 詞性篩選
      selectedPosTag: null,  // null=全部, 0-3=詞性, -1=無詞性/片語
      // T040: 並行請求控制
      abortController: null
    };
  },
  
  emits: ['record-updated', 'record-deleted'],
  
  watch: {
    selectedDate() {
      this.currentPage = 1;  // T019: 篩選條件變更時重置到第 1 頁
      this.loadRecords();
    },
    // T012: US1 語言篩選監聽
    selectedLangType() {
      this.currentPage = 1;
      this.loadRecords();
    },
    // T031: US4 詞性篩選監聽
    selectedPosTag() {
      this.currentPage = 1;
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
    
    // 語言篩選選項 (Radio)
    filterLangOptions() {
      return [
        { value: '', label: '全部' },
        { value: 'EN', label: '英語' },
        { value: 'JP', label: '日語' }
      ];
    },
    
    // 詞性篩選選項 (Radio)
    filterPosOptions() {
      const options = [
        { value: null, label: '全部' }
      ];
      // 加入常數定義的詞性
      CONSTANTS.POS_TAG_OPTIONS.forEach(opt => {
        options.push({ value: opt.value, label: opt.label });
      });
      // 加入無詞性選項
      options.push({ value: -1, label: '無詞性' });
      return options;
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
      // T040: 取消前一個未完成的請求
      if (this.abortController) {
        this.abortController.abort();
      }
      
      // 建立新的 AbortController
      this.abortController = new AbortController();
      const signal = this.abortController.signal;
      
      this.isLoading = true;
      this.error = null;
      
      try {
        // T009/T013: 使用新的分頁端點 GET /api/learningrecords/paged
        let url = '/api/learningrecords/paged?';
        const params = new URLSearchParams();
        
        // T012: 語言篩選參數
        if (this.selectedLangType) {
          params.append('langType', this.selectedLangType);
        }
        
        // T031: 詞性篩選參數
        if (this.selectedPosTag !== null) {
          params.append('posTag', this.selectedPosTag);
        }
        
        // T024/T027: 關鍵字搜尋參數
        if (this.searchKeyword && this.searchKeyword.trim()) {
          params.append('keyword', this.searchKeyword.trim());
        }
        
        // 日期篩選
        if (this.selectedDate) {
          params.append('date', this.selectedDate);
        }
        
        // 分頁參數
        params.append('page', this.currentPage);
        params.append('pageSize', this.pageSize);
        
        url += params.toString();
        
        const response = await fetch(url, { signal });
        
        if (response.ok) {
          const pagedResult = await response.json();
          this.records = pagedResult.items || [];
          // T017-T018: 儲存分頁元數據供分頁 UI 使用
          this.totalCount = pagedResult.totalCount || 0;
          this.totalPages = pagedResult.totalPages || 0;
          this.hasNextPage = pagedResult.hasNextPage || false;
          this.hasPreviousPage = pagedResult.hasPreviousPage || false;
        } else {
          this.error = '載入紀錄失敗';
        }
      } catch (error) {
        // T040: 忽略被取消的請求錯誤
        if (error.name === 'AbortError') {
          console.log('請求已取消 (快速切換篩選條件)');
          return;
        }
        
        console.error('載入紀錄失敗:', error);
        this.error = '網路錯誤，請稍後再試';
      } finally {
        this.isLoading = false;
        // 清除 AbortController 參考
        if (this.abortController && !signal.aborted) {
          this.abortController = null;
        }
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
          // T041: 刪除成功後重新載入資料，自動處理頁數調整
          // 如果當前頁已無資料且不是第一頁，則跳轉到前一頁
          const currentPageWillBeEmpty = this.records.length === 1;
          const isNotFirstPage = this.currentPage > 1;
          
          if (currentPageWillBeEmpty && isNotFirstPage) {
            // 當前頁刪除後會變成空頁，跳轉到前一頁
            this.currentPage = Math.max(1, this.currentPage - 1);
          }
          
          // 重新載入資料（loadRecords 會自動更新 totalPages）
          await this.loadRecords();
          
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
    },
    
    // T025-T026: US3 執行搜尋
    performSearch() {
      this.currentPage = 1;
      this.loadRecords();
    },
    
    // T039: 清除全部篩選
    clearAllFilters() {
      this.selectedLangType = '';  // 空字符串代表"全部"
      this.selectedPosTag = null;  // null 代表"全部"
      this.searchKeyword = '';
      this.currentPage = 1;
      this.loadRecords();
    }
  },
  
  template: `
    <div class="record-list-container">
      <!-- 篩選區域 -->
      <div class="record-filters">
        <!-- 第一行：語言與詞性篩選 -->
        <div class="filter-row">
          <div class="filter-group">
            <label>語言篩選：</label>
            <radio-group
              v-model="selectedLangType"
              :options="filterLangOptions"
              name="filterLangType"
            ></radio-group>
          </div>
          
          <div class="filter-group">
            <label>詞性篩選：</label>
            <radio-group
              v-model="selectedPosTag"
              :options="filterPosOptions"
              name="filterPosTag"
            ></radio-group>
          </div>
        </div>
        
        <!-- 第二行：搜尋與其他操作 -->
        <div class="filter-row controls-row">
          <!-- 關鍵字搜尋 -->
          <div class="filter-group search-group">
            <label for="searchKeyword">關鍵字搜尋：</label>
            <div class="search-input-group">
              <input 
                id="searchKeyword"
                v-model="searchKeyword"
                type="text"
                class="form-control"
                placeholder="搜尋 Content 或 Note"
                @keydown.enter="performSearch"
              />
              <button 
                class="btn btn-primary"
                @click="performSearch"
                type="button"
              >
                🔍 搜尋
              </button>
            </div>
          </div>
          
          <div class="right-controls">
            <!-- 每頁筆數 -->
            <div class="filter-group">
              <label for="pageSizeSelector">每頁筆數：</label>
              <select 
                id="pageSizeSelector"
                v-model.number="pageSize"
                @change="currentPage = 1; loadRecords()"
                class="form-control"
              >
                <option value="20">20 筆</option>
                <option value="30">30 筆</option>
                <option value="40">40 筆</option>
                <option value="50">50 筆</option>
              </select>
            </div>
            
            <!-- 清除按鈕 -->
            <div class="filter-group">
              <label class="label-placeholder">&nbsp;</label>
              <button 
                class="btn btn-secondary"
                @click="clearAllFilters"
                type="button"
                title="清除所有篩選條件並重置"
              >
                ✕ 清除篩選
              </button>
            </div>
          </div>
        </div>
      </div>
      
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
        <!-- T019: 分頁資訊與統計 -->
        <div class="record-stats-pagination">
          <div class="record-stats">
            顯示 {{ totalCount === 0 ? 0 : (currentPage - 1) * pageSize + 1 }}-{{ Math.min(currentPage * pageSize, totalCount) }} 筆，共 {{ totalCount }} 筆
          </div>
          
          <!-- T017: 分頁控制項 (上/下頁按鈕、當前頁碼、跳轉輸入框) -->
          <div v-if="totalPages > 1" class="pagination-controls">
            <button 
              class="btn btn-small"
              @click="currentPage--; loadRecords()"
              :disabled="!hasPreviousPage"
              type="button"
            >
              ◀ 上一頁
            </button>
            
            <span class="page-info">
              第 {{ currentPage }} / {{ totalPages }} 頁
            </span>
            
            <button 
              class="btn btn-small"
              @click="currentPage++; loadRecords()"
              :disabled="!hasNextPage"
              type="button"
            >
              下一頁 ▶
            </button>
            
            <!-- T020: 跳轉輸入框 -->
            <div class="page-jump">
              <input 
                type="number"
                v-model.number="currentPage"
                min="1"
                :max="totalPages"
                class="form-control page-input"
                placeholder="跳轉頁碼"
                @keydown.enter="loadRecords()"
              />
              <button 
                class="btn btn-small btn-secondary"
                @click="loadRecords()"
                type="button"
              >
                前往
              </button>
            </div>
          </div>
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
