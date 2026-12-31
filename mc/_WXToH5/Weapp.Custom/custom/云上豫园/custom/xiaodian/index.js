const master = require("../../utils/app/master.js");
const common = require("../../utils/common.js");
const siteCommon = require('../../utils/config/site.js')
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    cardNo: "",
    shopid: "",
    deviceid: "",
    uid:"",
    mobile:"",
  },
  //跳转小电
  gotoXiaoDian: function () {
    if (!common.isLogin()) {//没有登录
     this.gotoLogin();
    } else if (!this.data.cardNo) {
      this.gotoObc()
    } else {
      wx.navigateToMiniProgram({
        appId: 'wx2d4bbccf6006b283',//小电充电小程序的appid，固定值请勿修改
        path: `pages/powerBank/loan/confirm?q=${encodeURIComponent(`https://b.dian.so/lhc/b/${this.data.deviceid}`)}&xdAppid=123c2694292247aeb46d9e7af&tid=${this.data.uid}&mobile=${this.data.mobile}`,  //xxx替换成对应的设备号,xdAppid、tid、mobile必传
        extraData: {},
        success(res) { }
      })
    }
  },
  //获取data
  getOpsData:function(){
    var data = {"ShopID": this.data.shopid,"DeviceID": this.data.deviceid};
    return JSON.stringify(data)
  },
  //跳转登录
  gotoLogin:function(){
    common.goAuthPage(`${this.pageUrl}&_ops_id=20002&_ops_data=${encodeURIComponent(this.getOpsData())}`)
  },
  //跳转开卡
  gotoObc:function(){
    var obcurl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(`${this.pageUrl}&_ops_id=20002&_ops_data=${encodeURIComponent(this.getOpsData())}`)}`;
    common.goRoutePage(obcurl)
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    if (options.shopid && options.deviceid) {
      this.setData({
        shopid: options.shopid,
        deviceid: options.deviceid
      })
    } else {
      wx.showModal({
        title: "",
        content: "参数错误",
        confirmText:"返回",
        showCancel:false,
        success: function (res) {
          if (res.confirm) { //这里是点击了确定以后
            if (getCurrentPages().length == 1) { //说明当前是第一页
              common.goRoutePage(getApp().globalData.homePageUrl, "reLaunch");
            } else {
              wx.navigateBack()
            }
          } else { //这里是点击了取消以后
            console.log('用户点击取消')
          }
        }
      })
    }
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
    var isLogin = common.isLogin()
    if (isLogin) {
      this.getUserAndMallCard();
    }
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
  //用户和会员卡信息
  getUserAndMallCard: function () {
    let _this = this;
    var postData = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(getApp().globalData.domain + 'api/user/user/GetUserAndMallCard', postData, {
      successCallback: function (res) {
        if(res&&res.d){
          _this.setData({
            cardNo:res.d.CardNo,
            mobile:common.getCookie(siteCommon.Cookie_Mobile),
            uid:common.getUid()
          }) 
        }
      },
      errorCallback: function (res) {

      },
      tokenInvalid:function(){
          _this.gotoLogin()
      }
    });
  },
}))

