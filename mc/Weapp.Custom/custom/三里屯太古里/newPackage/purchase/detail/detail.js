const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');
var $Domain_custom_WebSite = getApp().globalData.domain + 'a/custom/'
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    giftInfo: null, //礼品详情数据
    autoplay: true, //是否自动切换
    picList: [],
    currentIndex:0,
    coinName: '积分',
    bonus:'',
    giftAPIDomain: api. ApiRootUrl_Gift, //api域名
    giftWebDomain: getApp().globalData.domain + 'a/gift/', //web域名
    isLogin: true, //表示是否登录
  },

  //滚图
  swiperChange: function (e) {
    this.setData({
      currentIndex: e.detail.current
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
          //新版礼品详情，头图可以轮播
          var photos = []
          let mtlStr = '' //会员专属
          if (res.d.mtl.length > 0) {
            res.d.mtl.forEach(function(item, index, array) {
              mtlStr += item.Name + ','
            })
            mtlStr = mtlStr.substr(0, mtlStr.length - 1)
            giftInfo.mallCardType = mtlStr
          }

          if (giftInfo.Photos && giftInfo.Photos.length > 0) {
            giftInfo.Photos.map(function(item) {
              photos.push({
                src: common.formatImgUrl(item, 750, 750, 1),
              })
            })
          } else {
            photos.push({
              src: common.formatImgUrl(giftInfo.p, 750, 750, 1),
            })
          }

          _this.setData({
            picList: photos,
            autoplay: giftInfo.IsWheelPlanting,
          })
          let coinName = res.d.cn
          let shopjf = res.d.b
          if (!common.isNullOrEmpty(giftInfo.MarketPrice) ){
            giftInfo.MarketPrice=giftInfo.MarketPrice.toFixed(2);
            giftInfo.MarketPrice = common.numSeparateFormat(giftInfo.MarketPrice);
          }
          if (!common.isNullOrEmpty(shopjf) ){
            giftInfo.shopjf = common.numSeparateFormat(shopjf);
          }
          _this.setData({
            giftInfo: giftInfo,
            coinName: coinName,
            cards: giftInfo.mtl,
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
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      coinName: getApp().globalData.jifen,
      jifen: getApp().globalData.jifen,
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
    this.setData({
      isLogin: common.isLogin(),
    })
    if (this.data.isLogin) {
      this.getGiftInfoDetail();
      this.getMallCard();
    }else{
      common.goAuthPage(this.pageUrl);
			return;
    }
  },

  //去注册登录
	gotoauthPage:function(){
		common.goAuthPage(this.pageUrl);
  },

  /*** 自己兑换*/
  click: function() {
    var _this = this
    if (!common.getAuthToken()) {
      let pageUrl = _this.pageUrl
      common.goAuthPage(pageUrl)
      //common.goAuthPage();
    }
    //检查卡等级
    if (!_this.checkCardGrade()) return false
    if(!this.data.giftInfo.NewPeopleCanBuy){
      common.showToast("抱歉，本礼品仅限新注册会员可购买");
      return
    }
    // 直接跳转至兑换页面
    var url = $Domain_custom_WebSite + getApp().globalData.mallId + '/TGL/ClaimConfirm?gid=' + _this.options.gid 
    common.goRoutePage(url, 'navigateTo', false, true)
    return false
  },
  
  checkCardGrade: function() {
    var _this = this
    var canExchange = false
    canExchange = _this.checkVipCard()
    return canExchange
  },
  checkVipCard: function() {
    var _this = this
    var canExchange = _this.data.giftInfo.CanExchange //_this.data.giftInfo.IsNeedVIPCard && !_this.data.giftInfo.UserIsVipCard;
    return canExchange
  },

  //查询会员信息
  getMallCard: function () {
    let _this = this;
    let postData = {
      MallID: getApp().globalData.mallId,
      ISRealBonus: true
    };
    //获取分类
    common.invokeAPI(_this.data.giftAPIDomain + 'giftmanager/GetMallCard', postData, {
      successCallback: function (res) {
        let bonus = res.d.Bonus;
        _this.setData({
          perInforNum: bonus.toString().indexOf(".") > -1 ? bonus.toFixed(2) : bonus,
          bonus:bonus
        })
      },
      errorCallback: function (res) {
        if (res.m == -1 || res.m == -909) // 超时
        {
          _this.setData({
            perInforNum: "0",
          })
        } else {
          _this.setData({
            perInforNum: "0",
          })
          if (res.m == 320) {
            let pageUrl = _this.pageUrl;
            common.goAuthPage(pageUrl);
            //common.goAuthPage()
          }
          if (res.m == 403) {
            var redirect = _this.pageUrl;
            var obcUrl = _this.domain + "a/user/" + getApp().globalData.mallId + "/obc?redirectUrl=" + encodeURIComponent(redirect);
            common.goRoutePage(obcUrl, "redirectTo");
          }
        }
      }
    },1)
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