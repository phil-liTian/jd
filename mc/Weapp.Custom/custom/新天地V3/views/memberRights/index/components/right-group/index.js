Component({
  properties: {
    category: {
      type: Object,
      value: {},
    },
    selectedCardLevelBg: {
      type: String,
      value: '',
    },
    // 卡级主题: silver | gold | platinum | blackGold
    cardLevel: {
      type: String,
      value: 'gold',
    },
    showTitle: {
      type: Boolean,
      value: true,
    },
  },

  methods: {
    onRightTap (e) {
      this.triggerEvent('righttap', e.detail)
    },
  },
})
