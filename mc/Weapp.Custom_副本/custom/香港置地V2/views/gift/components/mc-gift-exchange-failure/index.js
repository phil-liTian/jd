Component({
  properties: {
    show: {
      type: Boolean,
      value: false,
      observer(value) {
        if (!value) return
        const info = wx.getWindowInfo ? wx.getWindowInfo() : wx.getSystemInfoSync()
        const scale = info.windowWidth / 393
        this.setData({ top: Math.min(200 * scale, Math.max(20 * scale, (info.windowHeight - 356 * scale) / 2)) })
      },
    },
  },
  data: { top: 0 },
  methods: {
    blockTouch() {},
    close() { this.triggerEvent('close') },
    detail() { this.triggerEvent('detail') },
  },
})
