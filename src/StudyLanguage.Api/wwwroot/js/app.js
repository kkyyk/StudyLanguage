// app.js - Vue.js 應用程式主檔案
// T039: 整合 RecordForm 組件至主應用程式

const { createApp } = Vue;

const app = createApp({
    data() {
        return {
            appTitle: '📚 外文自主學習紀錄系統',
            recordCount: 0
        };
    },
    
    methods: {
        // 當紀錄新增成功時觸發
        handleRecordCreated() {
            this.recordCount++;
            console.log('紀錄新增成功！總數:', this.recordCount);
        }
    },
    
    mounted() {
        console.log('外文自主學習紀錄系統已載入 ✓');
    }
});

// 註冊 RecordForm 組件
app.component('record-form', RecordForm);

// 掛載應用程式到 #app 元素
app.mount('#app');
