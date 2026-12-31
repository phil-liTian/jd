const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');
var $Domain_custom_WebSite = getApp().globalData.domain + 'a/custom/'
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    giftInfo: {},
    address: null,
    giftAPIDomain: api. ApiRootUrl_Gift, //api域名
    giftWebDomain: getApp().globalData.domain + "a/gift/", //web域名
    isAgree:true, //默认同意协议
    protocolUrl:'', //协议地址
    isDisabled:false,//按钮是否可用   true表示不可用
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      discountID: common.isNullOrEmpty(this.options.did) ? '' : this.options.did,
      jifen: getApp().globalData.jifen,
    })
 },
  
  //获取协议地址
  Getprotocol:function(){
    var _this=this;
    var postData = {
      MallID: getApp().globalData.mallId,
      ConfigKey: "TGL_MallExtentionConfig"
    }
    common.invokeAPI(getApp().globalData.domain+"api/custom/MallExtentionConfig/GetMallExtentionConfig", postData, {
        successCallback: function (res) {
            var ConfigValue = JSON.parse(res.d.ConfigValue);
            _this.setData({
              protocolUrl:ConfigValue.ProtocolUrl,
            })
        },
        errorCallback: function (res) {
        }
    });
  },
  /**
   * 获取礼品详情
   */
  getGiftInfoDetail: function () {
    let _this = this;
    var postData = {
      mid: getApp().globalData.mallId,
      gid: _this.options.gid,
      m: common.getUid(),
			did: _this.data.discountID
    };
    common.invokeAPI(_this.data.giftAPIDomain + 'giftmanager/GetGiftInfoDetail', postData, {
      successCallback: function (res) {
        let giftInfo = res.d;
        giftInfo.p = common.formatImgUrl(giftInfo.p, 270, 270,4)
        if (giftInfo.iht) {
          giftInfo.tn = common.formatImgUrl(giftInfo.tn, 270, 270, 4)
        }

        //认购时间
        giftInfo.ExchangeStartTime=giftInfo.ExchangeStartTime.substring(0,10).replace(/\-/g,'.');
        giftInfo.ExchangeEndTime=giftInfo.ExchangeEndTime.substring(0,10).replace(/\-/g,'.');

        if (!common.isNullOrEmpty(giftInfo.MarketPrice)){
          giftInfo.MarketPrice=giftInfo.MarketPrice.toFixed(2);
          giftInfo.MarketPrice= common.numSeparateFormat(giftInfo.MarketPrice);
        }
        
				// if (giftInfo.IsVipPrice) {
        giftInfo.formatBonus = common.numSeparateFormat(giftInfo.DiscountPrice.Bonus);
        _this.setData({
          giftInfo: res.d,//礼品数据
        })
        _this.getMallCard();
      },
      errorCallback: function (res) {
        if (res.m == 320) {
          let pageUrl = _this.pageUrl;
          common.goAuthPage(pageUrl);
         // common.goAuthPage();
        }
        common.showToast(typeof (res.e) == 'undefined' ? "网络异常,请重试" : res.e);
      }
    });
  },

  /*** 获取会员卡信息*/
  getMallCard: function () {
    let _this = this
    let postData = {
      MallID: getApp().globalData.mallId,
      ISRealBonus: true,
    }
    wx.showLoading({
      title: '',
      mask: true,
    });
    common.invokeAPI(
      _this.data.giftAPIDomain + 'giftmanager/GetMallCard',
      postData,
      {
        successCallback: function (res) {
          wx.hideLoading();
          var checkBouns = Math.max(
            res.d.Bonus,
            res.d.CacheBonus
          )
          checkBouns=common.numSeparateFormat( checkBouns);
          _this.setData({
            bonus: checkBouns,
          })
        },
        errorCallback: function (res) {
          wx.hideLoading();
          
          if (res.e == '未开通线上会员卡或已冻结') {
            _this.notVip()
          } else {
            common.showToast(
              typeof res.e == 'undefined' ? '网络异常,请重试' : res.e
            )
          }
        },
      },
      1
    )
  },

  //是否同意协议
  showAgree(){
    this.setData({
      isAgree:!this.data.isAgree
    })
  },

  /*** 确认兑换*/
  click:function(){
    var _this = this;
    //判断是否登录
    if (!common.getAuthToken()) {
      let pageUrl = _this.pageUrl;
      common.goAuthPage(pageUrl);
      return;
    }
    if(_this.data.isDisabled){//判断按钮是否是disabled
      return;
    }
    
    _this.setData({
      isDisabled:true 
    })//兑换中的时候设置为true，防止多次提交

    var postData = { 
      mid: getApp().globalData.mallId, 
      gid: _this.options.gid, 
      c: 1,
      s: "11", 
      cbu: _this.data.giftWebDomain + getApp().globalData.mallId + "/result?oid=", 
      exp: _this.data.address ,
      did: _this.data.discountID
    };
    common.invokeAPI(_this.data.giftAPIDomain+ "giftmanager/DoExchange", postData, {
       successCallback: function (res) {
         // 清掉cookie
         wx.removeStorage({
           key: '_SelShippingAddress',
           success(res) {
             console.log(res.data)
           }
         })
         let result = res;
         
         //判断是否同意用户协议
          if(_this.data.isAgree){
            if (common.isNullOrEmpty(result.pid)){
              // 直接跳转至兑换页面
              var url = $Domain_custom_WebSite + getApp().globalData.mallId + '/TGL/ClaimPurchase?gid=' + _this.options.gid 
              common.goRoutePage(url, 'navigateTo', false, true)
            }
        }else{
            common.showToast("请先同意认购权兑换协议");
            return;
        }
        
       },
       errorCallback: function (res) {
        _this.setData({
          isDisabled: false
        })
        if (res.m == 0){
          common.showToast(res.e);
        }
       }
     }, 1);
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
    this.Getprotocol();//获取用户协议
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