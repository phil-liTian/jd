// pages/Transfer/index.ts
const common = require("../../../utils/common.js")
Page({
  /**
   * 页面的初始数据
   */
  data: {
    path: "",
    appId: "",
    type: "",
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad(option) {
    if (option) {
      this.setData({ ...option })
      this.openLink()
    }
  },
  openLink() {
    const { path, appId, type } = this.data
    if (!path) {
      return
    }
    const pathName = decodeURIComponent(this.data.path)
    if (type === "navigateToMiniProgram") {
      wx.navigateToMiniProgram({
        path: pathName,
        appId,
      })
    }
    if (type === "openOfficialAccountArticle") {
      wx.openOfficialAccountArticle({
        url: pathName,
      })
    }
  },
  goback: function() {
    if (getCurrentPages().length > 1) {
      if (
        getCurrentPages()[getCurrentPages().length - 2].route ==
        "pages/index/index"
      ) {
        common.goRoutePage(getApp().globalData.homePageUrl, "reLaunch")
      } else {
        wx.navigateBack()
      }
    } else {
      common.goRoutePage(getApp().globalData.homePageUrl, "reLaunch")
    }
  },
})
