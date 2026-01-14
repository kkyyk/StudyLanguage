// DatePicker.js - 日期選擇器組件
// T069: 顯示有紀錄的日期並支援篩選

const DatePicker = {
  props: {
    selectedDate: {
      type: String,
      default: null
    }
  },
  
  data() {
    return {
      availableDates: [],
      isLoading: false,
      error: null
    };
  },
  
  emits: ['date-selected'],
  
  computed: {
    // 將 null 轉換為空字符串，讓 select 正確選中"所有日期"
    selectValue() {
      return this.selectedDate ?? '';
    },
    
    formattedDates() {
      return this.availableDates.map(dateStr => {
        const date = new Date(dateStr);
        return {
          value: dateStr.split('T')[0], // YYYY-MM-DD
          label: date.toLocaleDateString('zh-TW', {
            year: 'numeric',
            month: '2-digit',
            day: '2-digit',
            weekday: 'short'
          })
        };
      }).sort((a, b) => b.value.localeCompare(a.value)); // 最新日期在前
    }
  },
  
  async mounted() {
    await this.loadAvailableDates();
  },
  
  methods: {
    async loadAvailableDates() {
      this.isLoading = true;
      this.error = null;
      
      try {
        const response = await fetch('/api/learningrecords/dates');
        
        if (response.ok) {
          this.availableDates = await response.json();
        } else {
          this.error = '無法載入日期列表';
        }
      } catch (error) {
        console.error('載入日期失敗:', error);
        this.error = '網路錯誤，請稍後再試';
      } finally {
        this.isLoading = false;
      }
    },
    
    selectDate(dateValue) {
      // 將空字符串轉換為 null（代表"所有日期"）
      const actualValue = dateValue === '' ? null : dateValue;
      this.$emit('date-selected', actualValue);
    },
    
    clearFilter() {
      this.$emit('date-selected', null);
    }
  },
  
  template: `
    <div class="date-picker">
      <label for="dateFilter">📅 選擇日期</label>
      
      <div v-if="isLoading" class="date-picker-loading">
        載入中...
      </div>
      
      <div v-else-if="error" class="date-picker-error">
        {{ error }}
      </div>
      
      <div v-else-if="formattedDates.length === 0" class="date-picker-empty">
        尚無任何學習紀錄
      </div>
      
      <div v-else class="date-picker-selector">
        <select 
          id="dateFilter"
          :value="selectValue"
          @change="selectDate($event.target.value)"
          class="form-control"
        >
          <option :value="">-- 所有日期 --</option>
          <option 
            v-for="date in formattedDates" 
            :key="date.value"
            :value="date.value"
          >
            {{ date.label }}
          </option>
        </select>
        
        <button 
          v-if="selectedDate"
          @click="clearFilter"
          class="btn btn-secondary btn-small"
          type="button"
        >
          清除篩選
        </button>
      </div>
    </div>
  `
};

// 導出組件供其他模組使用
if (typeof module !== 'undefined' && module.exports) {
  module.exports = DatePicker;
}
