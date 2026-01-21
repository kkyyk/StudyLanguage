// app.js - Vue 3 應用程式主檔案
// T071: 整合所有組件（NavTabs, RecordForm, RecordList, DatePicker, ConfirmDialog）

const { createApp } = Vue;

const app = createApp({
    data() {
        return {
            activeTab: 'add', // 'add' | 'history' | 'import'
            selectedDate: null
        };
    },
    
    methods: {
        handleTabChange(newTab) {
            this.activeTab = newTab;
            
            // 切換至歷史紀錄時載入列表
            if (newTab === 'history') {
                this.$refs.recordList?.loadRecords();
            }
        },
        
        handleDateSelected(date) {
            this.selectedDate = date;
        },
        
        handleRecordCreated() {
            // 新增成功後，如果在歷史紀錄頁籤，重新載入列表
            if (this.activeTab === 'history') {
                this.$refs.recordList?.loadRecords();
            }
            
            // 重新載入日期選擇器
            this.$refs.datePicker?.loadAvailableDates();
        },
        
        handleRecordUpdated() {
            // 更新成功後重新載入列表
            this.$refs.recordList?.loadRecords();
        },
        
        handleRecordDeleted() {
            // 刪除成功後重新載入列表與日期選擇器
            this.$refs.recordList?.loadRecords();
            this.$refs.datePicker?.loadAvailableDates();
        },

        handleImportCompleted() {
            // 匯入成功後重新載入日期選擇器（切換到歷史紀錄時可立即顯示）
            this.$refs.datePicker?.loadAvailableDates();
        }
    },
    
    mounted() {
        console.log('外文自主學習紀錄系統已載入 ✓');
    }
});

// 註冊全域組件
app.component('RadioGroup', RadioGroup);
app.component('NavTabs', NavTabs);
app.component('RecordForm', RecordForm);
app.component('RecordList', RecordList);
app.component('DatePicker', DatePicker);
app.component('ConfirmDialog', ConfirmDialog);
app.component('BatchImportForm', window.BatchImportForm);

// 掛載應用程式到 #app 元素
app.mount('#app');
