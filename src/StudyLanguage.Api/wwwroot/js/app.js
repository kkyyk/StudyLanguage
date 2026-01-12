const { createApp } = Vue;

const app = createApp({
    data() {
        return {
            message: '歡迎使用外文自主學習紀錄系統'
        };
    },
    mounted() {
        console.log('Vue app mounted successfully');
    }
});

app.mount('#app');
