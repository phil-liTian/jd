// views/applyerror/index.js
const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      iconType: 'warn',
      iconColor: '#fd6a5f',
      statusText: '',
      describeText: '',
      isCustomSlot: true,
      callbackurl: '',

      isIphoneX: getApp().globalData.isIphoneX || false,
      headerHeight: getApp().globalData.statusBarHeight + 44,
      scrollBodyHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44),
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function() {},

    finish: function() {
      if (!common.isNullOrEmpty(this.data.callbackurl)) {
        common.goRoutePage(decodeURIComponent(this.data.callbackurl))
      } else {
        wx.navigateBack({
          delta: 2,
        })
      }
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      this.setData({
        statusText: this.options.title,
        describeText: this.options.msg,
        callbackurl: this.options.callbackurl,
      })
    },
  }),
)
