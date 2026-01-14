// ConfirmDialog.js - 確認對話框組件
// T070: 刪除確認對話框

const ConfirmDialog = {
  props: {
    show: {
      type: Boolean,
      required: true,
      default: false
    },
    title: {
      type: String,
      default: '確認操作'
    },
    message: {
      type: String,
      required: true
    },
    confirmText: {
      type: String,
      default: '確認'
    },
    cancelText: {
      type: String,
      default: '取消'
    },
    confirmClass: {
      type: String,
      default: 'btn-danger'
    }
  },
  
  emits: ['confirm', 'cancel'],
  
  methods: {
    handleConfirm() {
      this.$emit('confirm');
    },
    
    handleCancel() {
      this.$emit('cancel');
    },
    
    handleOverlayClick(event) {
      // 點擊遮罩層關閉對話框
      if (event.target === event.currentTarget) {
        this.handleCancel();
      }
    }
  },
  
  template: `
    <Transition name="modal">
      <div 
        v-if="show"
        class="modal-overlay"
        @click="handleOverlayClick"
      >
        <div class="modal-dialog">
          <div class="modal-header">
            <h3>{{ title }}</h3>
            <button 
              class="modal-close"
              @click="handleCancel"
              type="button"
            >
              ✕
            </button>
          </div>
          
          <div class="modal-body">
            <p>{{ message }}</p>
          </div>
          
          <div class="modal-footer">
            <button 
              class="btn btn-secondary"
              @click="handleCancel"
              type="button"
            >
              {{ cancelText }}
            </button>
            <button 
              class="btn"
              :class="confirmClass"
              @click="handleConfirm"
              type="button"
            >
              {{ confirmText }}
            </button>
          </div>
        </div>
      </div>
    </Transition>
  `
};

// 導出組件供其他模組使用
if (typeof module !== 'undefined' && module.exports) {
  module.exports = ConfirmDialog;
}
