Component({
  properties: {
    right: {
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
  },

  methods: {
    onGiftTap(e) {
      // 礼品兑换：使用权益的 redirectUrl
      this.triggerEvent('righttap', { redirectUrl: this.data.right.redirectUrl })
    },

    onAdTap() {
      const url = this.data.right.adImageRedirectUrl
      if (!url) return
      this.triggerEvent('righttap', { redirectUrl: url })
    },

    onEarnTap() {
      this.triggerEvent('righttap', { redirectUrl: this.data.right.redirectUrl })
    },

    onMoreTap() {
      this.triggerEvent('righttap', { redirectUrl: this.data.right.redirectUrl })
    },
  },
})
