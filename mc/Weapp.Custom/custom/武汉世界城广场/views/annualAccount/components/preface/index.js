
Component({
  properties: {
    loadingText: {
      type: String,
    },
    loadingImage: {
      type: String,
    },
  },
  options: {
    addGlobalClass: true,
  },
  data: {
    windowHeight: wx.getSystemInfoSync().windowHeight,
  },
})
