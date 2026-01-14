// constants.js - 共用常數定義
// 集中管理語言、類型、詞性選項，便於維護與多組件共用

const CONSTANTS = {
  // 語言類型選項
  LANG_OPTIONS: [
    { value: 0, label: '英文', labelFull: '英文 (EN)' },
    { value: 1, label: '日文', labelFull: '日文 (JP)' }
  ],
  
  // 條目類型選項
  ENTRY_TYPE_OPTIONS: [
    { value: 0, label: '單字', labelFull: '單字 (Word)' },
    { value: 1, label: '片語', labelFull: '片語 (Phrase)' },
    { value: 2, label: '文法', labelFull: '文法 (Grammar)' }
  ],
  
  // 詞性標籤選項
  POS_TAG_OPTIONS: [
    { value: 0, label: '名詞', labelFull: '名詞 (Noun)' },
    { value: 1, label: '動詞', labelFull: '動詞 (Verb)' },
    { value: 2, label: '形容詞', labelFull: '形容詞 (Adjective)' },
    { value: 3, label: '副詞', labelFull: '副詞 (Adverb)' }
  ],
  
  // 輔助方法：取得語言標籤
  getLangLabel(value) {
    const option = this.LANG_OPTIONS.find(o => o.value === value);
    return option ? option.label : '—';
  },
  
  // 輔助方法：取得類型標籤
  getTypeLabel(value) {
    const option = this.ENTRY_TYPE_OPTIONS.find(o => o.value === value);
    return option ? option.label : '—';
  },
  
  // 輔助方法：取得詞性標籤
  getPosLabel(value) {
    if (value === null || value === undefined) return '—';
    const option = this.POS_TAG_OPTIONS.find(o => o.value === value);
    return option ? option.label : '—';
  }
};

// 導出供其他模組使用
if (typeof module !== 'undefined' && module.exports) {
  module.exports = CONSTANTS;
}
