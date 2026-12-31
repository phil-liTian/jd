const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const app = getApp()

Page(
  master.build({
    data: {
      minHeight: app.globalData.windowHeight - (app.globalData.statusBarHeight + 44),
    },

    onLoad: function () {

    },

    goBack () {
      wx.navigateBack({
        delta: 1
      })
    }
  })
)