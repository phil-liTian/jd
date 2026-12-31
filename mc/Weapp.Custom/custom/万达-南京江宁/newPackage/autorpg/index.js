// custom/autorpg/index.js
const master = require("../../utils/app/master.js");
const common = require("../../utils/common.js");
// const centerUtil = require("/centerPageData.js");
const app = getApp()
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    isactive:false,
    isShowAgreement:false,
    isShowcode:false,
    memberData:[],
  },

  //获取用户信息
  getUserAndMallCard: function() {
    var self = this
    let postData = {
      MallID: app.globalData.mallId,
    }
    common.invokeAPI(app.globalData.domain + "api/user/user/GetUserAndMallCard", postData, {
      successCallback: function (res) {
        if (res != null && res.d != null) {
          var data = res.d
          data.CardPhoto = common.formatImgUrl(data.CardPhoto, 654, 386, 1, 80, '_raw');
          data.Mobile = self.formatMobile(data.Mobile);
          self.setData({
            userdata: data,
          })
        }
      }
    })
  },

   /**
   * 藏电话号码中间四位
   */
  formatMobile: function(mobile) {
    if (common.isNullOrEmpty(mobile)) {
      return mobile
    } else {
      let reg = /(\d{3})\d{4}(\d{4})/
      return mobile.replace(reg, '$1****$2')
    }
  },
  //是否授权
  checktap:function(){
    this.setData({
      isactive:!this.data.isactive
    })
  },
  //显示会员授权协议
  showAgreement:function(){
    this.setData({
      isShowAgreement:true,
    })
  },
  //获取会员授权协议
  getAgreement:function(){
    var self = this
    let postData = {
      MallID: app.globalData.mallId,
    }
    common.invokeAPI(app.globalData.domain + "api/custom/WD/GetWDAgreement", postData, {
      successCallback: function (res) {
        if (res != null && res.d != null) {
          var data = res.d
          self.setData({
            usermeg: data,
          })
        }
      },
      errorCallback: function (res) {
        if(res.m == 0){
          self.setData({
            confirmTitle:res.e?res.e:res.errMsg,
            isShowAgreement:false,
          })
        }
      },
    })
  },
  //接受
  confirmCallBack:function(){
    this.setData({
      isactive:true,
    })
  },
  //不接受并返回
  cancelCallBack:function(){
    this.setData({
      isShowAgreement:false,
      isactive:false,
    })
    this.rejectAuthor();
  },
  //暂不授权
  rejectAuthor:function(){
    wx.navigateBack({
      delta: 1
    })
  },
  //授权开通会员
  gotoAuthor:function(){
    if (this.data.isactive){
      this.setData({
        isShowcode:true,
      })
    }else{
      common.showToast('请先同意会员授权协议');
    }
  },
  //展示二维码、条形码
  getMallCard: function() {
    let self = this;
    var postData = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(self.domain + 'api/user/MallCard/Get', postData, {
      successCallback: function(res) {
        let data = res.d;
        if (data != null) {
          let barCode = data.BarCode;
          let qrCode = data.QrCode;
          let vCode = data.VerificationCode;
          let refreshTime = data.RefreshTime;
          let barCodeUrl = data.BarCode;
          let qrCodeUrl = data.QrCode;
          if (!common.isNullOrEmpty(barCode)) {
            barCodeUrl = self.domain + "a/home/" + getApp().globalData.mallId + "/service/CreateBarCode?code=" + barCode + "&w=710&h=140";
          }
          if (!common.isNullOrEmpty(qrCode)) {
            qrCodeUrl = self.domain + "a/home/" + getApp().globalData.mallId + "/service/CreateQrCode?code=" + qrCode + "&w=440&h=440";
          }
          data.barCodeUrl = barCodeUrl;
          data.qrCodeUrl = qrCodeUrl;

          self.setData({
            memberData: data
          })
        }
      },
      errorCallback: function(res) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg
        });
      }
    });
  },
  //关闭二维码，条形码
  codeClose: function() {
    let codeJson = this.data.codeJson;
    codeJson.codeHide = true;
    this.setData({
      codeJson: codeJson
    })
  },
  changeCodeStatus:function(){
    this.setData({
      isShowcode:false,
    })
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.getUserAndMallCard(); //我的信息
    this.getAgreement(); //授权协议
    this.getMallCard(); //二维码条形码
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
})
)