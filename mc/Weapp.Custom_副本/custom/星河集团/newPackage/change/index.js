const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      mid: 0,
      url: ''
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.setData({
        mid: options.mid ? options.mid : 0,
        url: options.url ? decodeURIComponent(options.url) : ''
      })

    },

    goback: function () {
      wx.navigateBack()
      if (getCurrentPages().length == 1) { //说明当前是第一页
        common.goRoutePage(getApp().globalData.homePageUrl, "reLaunch");
      } else {
        wx.navigateBack()
      }
    },

    goto: function () {
      if (this.data.mid > 0 && this.data.url) {
        getApp().globalData.mallId = this.data.mid
        common.setCookie('selectMallId', this.data.mid)
        common.goRoutePage(this.data.url, "reLaunch")
      }
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () { },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () { },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () { },

  }),
)
