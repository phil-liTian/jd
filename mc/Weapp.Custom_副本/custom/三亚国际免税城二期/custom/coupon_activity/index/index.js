// views/promotion/detail/index.js
const common = require('../../../utils/common.js');
const api = require('../../../utils/config/api.js');
const master = require("../../../utils/app/master.js");
var $SiteMyCoupon = ""; //http://m-t.mallcoo.cn/a/custom/
var $SiteDomain_MyCoupon_WebSite = ""; //m-t.mallcoo.cn/a/coupon/10057
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    backgroundValue: 'rgba(255, 255, 255, 0)',
    APIDomain: getApp().globalData.domain + 'api/custom/', //api域名
    WebDomain: getApp().globalData.domain + 'a/custom/', //web域名
    detailData:{},
    customQuanData:{},
    btnShow:1,
    buttonText:"",
    allDisabled:"",
    isReceivePop:false
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function(options) {
    let _this = this;
    _this.setData({
      ActivityId:options.id,
      Code:options.code
    })
    _this.getActivityDetail();
  },

  onShow: function(){
    $SiteMyCoupon = this.domain + "a/custom/";
    $SiteDomain_MyCoupon_WebSite = this.domain + "a/coupon/" + this.mallId;
  },
  getActivityDetail(){
    let _this = this;
    let postData = {
      ActivityId: _this.data.ActivityId,
      Code:_this.data.Code,
      Mallid: getApp().globalData.mallId,
    };
    common.invokeAPI(_this.data.APIDomain+'/SYGJ/GetActivityDetail', postData, {
      successCallback: function (res) {
        if (res.d) {
          let resData = res.d;
          resData.MainImg = common.formatImgUrl(resData.MainImg,750, 340, 1, 80, '_raw');
          _this.setData({
            detailData:resData
          })
          _this.handelGoods(resData.CouponIds);
          let TimeStatus = resData.TimeStatus;
          let CountStatus = resData.CountStatus;
          let CodeStatus = resData.CodeStatus;
          let IsReceive = resData.IsReceive;
          let allDisabled = "";
          let buttonText = "";
          if(TimeStatus==1){     
            buttonText = "一键领取";
          }else if(TimeStatus == 2){
            buttonText = "活动已结束";
            allDisabled = "disabled";
          }else{
            buttonText = "活动未开始";
            allDisabled = "disabled";
          }
          if(!CountStatus){
            allDisabled = "disabled";
            buttonText = "当前活动已达参与上限";
          }
          if(!CodeStatus){
            allDisabled = "disabled";
            buttonText = "当前活动码无效";
          }
          if(IsReceive){
            allDisabled = "disabled";
            buttonText = "您已参与过此活动";
          }
          _this.setData({
            buttonText,
            allDisabled,
          })
        }else{
          _this.setData({
            btnShow:0
          })
        }
      },
      errorCallback: function (res) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },
  handelGoods: function(data) {
    if (data != null && data.length > 0) {
      let quanList = data.map(item => {
        return {
          ID: item.CouponId,
          showCustomText: true,
          quanText: "X"+item.Count,
        }
      })
      this.setData({
        customQuanData: {
          maxDisplay: 2, //最大展示条数
          quanList
        }
      })
    }
  },
  handleReceiveAll(){
    let _this = this;
    let TimeStatus = _this.data.detailData.TimeStatus;
    if(TimeStatus){
      let postData = {
        ActivityId: _this.data.ActivityId,
        Code:_this.data.Code,
        Mallid: getApp().globalData.mallId,
        UID: common.getUid(),
        CardNo:""
      };
      common.invokeAPI(_this.data.APIDomain+'/SYGJ/Receive', postData, {
        successCallback: function (res) {
          if (res.d) {
            let resData = res.d;
            _this.setData({
              isReceivePop: true,
              allDisabled:"disabled",
              buttonText:"您已参与过此活动"
            })
          }
        },
        errorCallback: function (res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    }else{
      return
    }
  },
  /**
   * 关闭领取弹框
   */
  closeReceivePop: function(){
    this.setData({
      isReceivePop: false
    })
  },
  //取消回调函数
  cancelCallBack() {

    this.setData({
      isReceivePop: false,
    })
  },
  

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function() {

  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function() {

  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function() {

  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function() {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function() {

  },

  

  /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function() {
    
  }
}))