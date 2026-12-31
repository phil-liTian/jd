const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      giftInfo: null, //礼品详情数据
      giftAPIDomain: api.ApiRootUrl_Gift, //api域名
      giftWebDomain: getApp().globalData.domain + 'a/gift/', //web域名
      orderlistUrl: `${getApp().globalData.domain}a/gift/${getApp().globalData.mallId}/record`, //兑换列表
      topImg: '',
      error: '',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      let error = options.error ? decodeURIComponent(options.error) : ''
      let topImg = error
        ? 'https://i1.mallcoo.cn/sp_mall/79g1y8bc-ec46-444e-a5a9-bc4bf6302f4a.png'
        : 'https://i1.mallcoo.cn/sp_mall/74g6ycd1-bd10-4931-b672-ddbc67798771.png'
      this.setData({
        _oid: options.oid,
        jifen: getApp().globalData.jifen,
        error,
        topImg,
      })
    },

    //跳转到订单详情
    gotoOdetail() {
      var url = `${getApp().globalData.domain}a/gift/${getApp().globalData.mallId}/recorddetail?rid=${this.data._oid}`
      common.goRoutePage(url)
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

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
    onShareAppMessage: function() {},
  }),
)
