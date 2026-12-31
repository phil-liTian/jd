
Component({
  properties: {
    detail: {
      type: Object,
    },
  },
  options: {
    addGlobalClass: true,
  },
  data: {
    windowHeight: wx.getSystemInfoSync().windowHeight,
  },
})
