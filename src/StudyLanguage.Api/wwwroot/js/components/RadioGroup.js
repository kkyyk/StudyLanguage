// RadioGroup.js - 可複用的單選按鈕群組組件
// 統一處理語言、類型、詞性等選項的顯示與互動

const RadioGroup = {
  props: {
    // 當前選中的值
    modelValue: {
      type: [Number, String, null],
      default: null
    },
    // 選項列表 [{ value, label, labelFull }]
    options: {
      type: Array,
      required: true
    },
    // Radio name 屬性 (用於分組)
    name: {
      type: String,
      required: true
    },
    // 是否使用完整標籤 (含英文)
    fullLabel: {
      type: Boolean,
      default: false
    },
    // 是否必填
    required: {
      type: Boolean,
      default: false
    },
    // 是否禁用
    disabled: {
      type: Boolean,
      default: false
    }
  },
  
  emits: ['update:modelValue'],
  
  methods: {
    onChange(value) {
      this.$emit('update:modelValue', value);
    },
    
    getLabel(option) {
      return this.fullLabel ? option.labelFull : option.label;
    }
  },
  
  template: `
    <div class="radio-group">
      <label 
        v-for="option in options" 
        :key="option.value"
        class="radio-label"
      >
        <input 
          type="radio"
          :name="name"
          :value="option.value"
          :checked="modelValue === option.value"
          :required="required"
          :disabled="disabled"
          @change="onChange(option.value)"
        />
        <span>{{ getLabel(option) }}</span>
      </label>
    </div>
  `
};

// 導出組件供其他模組使用
if (typeof module !== 'undefined' && module.exports) {
  module.exports = RadioGroup;
}
