const master = require('../../../utils/app/master.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      //埋点信息
      _st_data: {
        _cp: 'wsk_custom/hj/agreement',
        _signid: 0,
        _tit: '荟聚服务协议',
      },
      scrollHeight: getApp().globalData.windowHeight,
      headBarHeight: getApp().globalData.statusBarHeight + 44,
      agreementInfo: ''
    },
    onLoad: async function() {
      const agreementInfo = wx.getStorageSync('_agreementInfo') || ''
      this.setData({
        agreementInfo: agreementInfo
      })
    },
    onReady: function() {},
  }),
)