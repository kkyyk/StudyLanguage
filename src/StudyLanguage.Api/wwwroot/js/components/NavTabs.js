// NavTabs.js - 頁籤切換組件
// T067: 支援「新增紀錄」與「歷史紀錄」兩個頁籤切換

const NavTabs = {
  props: {
    activeTab: {
      type: String,
      required: true,
      default: 'add'
    }
  },
  
  emits: ['tab-change'],
  
  methods: {
    switchTab(tabName) {
      if (tabName !== this.activeTab) {
        this.$emit('tab-change', tabName);
      }
    }
  },
  
  template: `
    <div class="nav-tabs">
      <button 
        class="nav-tab"
        :class="{ active: activeTab === 'add' }"
        @click="switchTab('add')"
      >
        ➕ 新增紀錄
      </button>
      <button 
        class="nav-tab"
        :class="{ active: activeTab === 'history' }"
        @click="switchTab('history')"
      >
        📋 歷史紀錄
      </button>
      <button 
        class="nav-tab"
        :class="{ active: activeTab === 'import' }"
        @click="switchTab('import')"
      >
        📥 批次匯入
      </button>
    </div>
  `
};

// 導出組件供其他模組使用
if (typeof module !== 'undefined' && module.exports) {
  module.exports = NavTabs;
}
