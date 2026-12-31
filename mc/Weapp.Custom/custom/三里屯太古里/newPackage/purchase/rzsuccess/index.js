const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    giftInfo: null, //礼品详情数据
    giftAPIDomain: api. ApiRootUrl_Gift, //api域名
    giftWebDomain: getApp().globalData.domain + 'a/gift/', //web域名
    archlistUrl:`${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}/mycoupon/index`,  //券列表
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      coinName: getApp().globalData.jifen,
      jifen: getApp().globalData.jifen,
    })
  },

  /* 获取礼品详情 */
  getGiftInfoDetail: function() {
    let _this = this
    var postData = {
      mid: getApp().globalData.mallId,
      gid: _this.options.gid,
      m: common.getUid(),
    }
    wx.showLoading({
      title: '',
      mask: true,
    })
    common.invokeAPI(
      _this.data.giftAPIDomain + 'giftmanager/GetGiftInfoDetail',
      postData, {
        successCallback: function(res) {
          wx.hideLoading()
          let giftInfo = res.d
          giftInfo.p = common.formatImgUrl(giftInfo.p, 270, 270,4)
          if (giftInfo.iht) {
            giftInfo.tn = common.formatImgUrl(giftInfo.tn, 270, 270, 4)
          }
          giftInfo.formatBonus = common.numSeparateFormat( giftInfo.DiscountPrice.Bonus);

          _this.setData({
            giftInfo: giftInfo,
          })
        },
        errorCallback: function(res) {
          wx.hideLoading()
          if (res.m == 320) {
            let pageUrl = _this.pageUrl
            common.goAuthPage(pageUrl)
            //common.goAuthPage();
          }
          common.showToast(
            typeof res.e == 'undefined' ? '网络异常,请重试' : res.e
          )
        },
      },
      1
    )
  },

  //查询会员信息
  getMallCard: function () {
    let self = this
    var url = api.ApiRootUrl_User + 'user/GetUserAndMallCard'
    var data = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(url, data, {
      successCallback: function(res) {
        if (res != null && res.d != null) {
          let NickName = res.d.NickName;
          let giftInfo=self.data.giftInfo
          giftInfo.NickName=NickName
          self.setData({
            giftInfo:giftInfo
          })
        }
      },
    })
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
      this.getGiftInfoDetail();
      this.getMallCard();
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {

  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {

  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {

  },

  /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function () {

  }
}))