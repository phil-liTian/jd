Component({
  properties: {
    content: {
      type: String,
      value: '',
    },
  },

  data: {
    pageStyle: '',
  },

  lifetimes: {
    ready () {
      try {
        const res = wx.getSystemInfoSync()
        const windowHeight = res.windowHeight
        const statusBarHeight = res.statusBarHeight
        const height = windowHeight - statusBarHeight - 44
        this.setData({
          pageStyle: `height: calc(${height}px - 88rpx - 120rpx - var(--safe-bottom))`,
        })
      } catch (e) {}
    },
  },
})
