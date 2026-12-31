const { frontBaseUrl } = require("../../../extra/apis/apiConfig.js")
const master = require("../../../utils/app/master.js")
const common = require("../../../utils/common.js")
const app = getApp()

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      url: `${app.domain}/${frontBaseUrl}/aichat/index?mallId=${app.globalData.mallId}`,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      // 微信小程序环境中特有的埋点参数传递给H5（地理位置、场景值）
      wx.setNavigationBarColor({
        frontColor: "#000000", // 前景颜色，包括标题和按钮
        backgroundColor: "#f3f9ff", // 背景颜色
        animation: {
          duration: 400,
          timingFunc: "easeIn",
        },
      })
      let _uuid = common.getCookie("_uuid")
      let _token = common.getCookie("_token")
      let url = `${app.globalData.domain}${frontBaseUrl}/aichat/index?mallId=${app.globalData.mallId}&uuid=${_uuid}&token=${_token}`
      if (options.autoSendText) {
        url += `&autoSendText=${options.autoSendText}`
      }
      this.setData({
        url,
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {
      //设置页面栈
      var pages = getCurrentPages() // 当前页面
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function(options) {},
  }),
)
