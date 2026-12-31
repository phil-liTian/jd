Component({
  options: {
    multipleSlots: true,
  },
  properties: {
    title: {
      type: String,
      value: '',
    },
    bgColor: {
      type: String,
      value: '#FAF9F6',
    },
    showBack: {
      type: Boolean,
      value: true,
    },
  },
  data: {
    statusBarHeight: 0,
    navHeight: 44,
  },
  lifetimes: {
    attached() {
      const sysInfo = wx.getSystemInfoSync()
      this.setData({
        statusBarHeight: sysInfo.statusBarHeight || 20,
      })
    },
  },
  methods: {
    onBack() {
      const pages = getCurrentPages()
      if (pages.length > 1) {
        wx.navigateBack()
      } else {
        wx.switchTab({ url: '/pages/index/index' })
      }
    },
  },
})
