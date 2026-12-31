const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');
const app = getApp();
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    windowHeight: app.globalData.windowHeight - app.globalData.statusBarHeight - 44,
    bonus: 0,
    point: "",
    exchangeRule: "",
    exchangeUpperLimit: "",
    //埋点信息
    _st_data: {
      _cp: "wsk_coupon/",
      _signid:0,
      _tit: ""
    }
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      mallId: app.globalData.mallId,
      jifen: app.globalData.jifen
    });
    this.getUserAndMallCard();
    this.getExchangeRule();
  },

  onKeyInput: function (e) {
    console.log(e.detail.value)
    let point = parseInt(e.detail.value);
    if(this.data.exchangeUpperLimit > 0 && point > this.data.exchangeUpperLimit){
      common.showToast(`单次${this.data.jifen}兑换上限为：${this.data.exchangeUpperLimit}${this.data.jifen}`)
      point = this.data.exchangeUpperLimit;
    }
    this.setData({
      point: point
    })
  },

  getMallCard: function(){
    let that = this, $mid = that.mallId;
    var postData = {};
    postData.MallID = $mid;
    postData.ISRealBonus = true;
    common.invokeAPI(api.ApiRootUrl_User + `user/GetMallCard`, postData, {
      successCallback: function (res) {
        that.getUserAndMallCard();
      },
      errorCallback:function(res){
        common.showToast(res.e)
      }
    });
  },

  getUserAndMallCard: function(){
    let that = this, $mid = that.mallId;
    var postData = {};
    postData.MallID = $mid;
    common.invokeAPI(api.ApiRootUrl_User + `user/GetUserAndMallCard`, postData, {
      successCallback: function (res) {
        if(res.d != null){
          that.setData({
            bonus: res.d.Bonus,
            point: ""
          })
        }
      },
      errorCallback:function(res){
        common.showToast(res.e)
      }
    });
  },

  getExchangeRule: function(){
    let that = this, $mid = that.mallId;
    var postData = {};
    postData.MallID = $mid;
    common.invokeAPI(api.ApiRootUrl_Custom + `ZhongDaGuoJi/QueryCouponExchangeRule`, postData, {
      successCallback: function (res) {
        if(res.d){
          that.setData({
            exchangeRule: res.d.ExchangeRule,
            exchangeUpperLimit: res.d.ExchangeUpperLimit,
          })
        }
      },
      errorCallback:function(res){
        common.showToast(res.e)
      }
    });
  },

  excange: function(){
    let that = this, $mid = that.mallId;
    var postData = {};
    postData.Point = that.data.point;
    postData.CouponType = 0;
    postData.MallID = $mid;
    wx.showLoading({
      mask: true,
      title: '兑换中...',
    })
    common.invokeAPI(api.ApiRootUrl_Custom + `ZhongDaGuoJi/PreparePointExchangeCoupon`, postData, {
      successCallback: function (res) {
        if(res.d){
          that.pointExchangeCoupon();
        }
      },
      errorCallback:function(res){
        wx.hideLoading();
        common.showToast(res.e)
      }
    });
  },
  pointExchangeCoupon: function(){
    let that = this, $mid = that.mallId;
    var postData = {};
    postData.Point = that.data.point;
    postData.CouponType = 0;
    postData.MallID = $mid;
    common.invokeAPI(api.ApiRootUrl_Custom + `ZhongDaGuoJi/PointExchangeCoupon`, postData, {
      successCallback: function (res) {
        wx.hideLoading();
        if(res.d){
          common.showToast("兑换成功")
          that.getMallCard();
        }
      },
      errorCallback:function(res){
        wx.hideLoading();
        common.showToast(res.e)
      }
    });
  },
  onShow:function(){

  },

}))