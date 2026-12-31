// views/activity/joininfor/infoconfirm.js
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');

const app = getApp();

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    promotionID: -1,
    sessionID: -1,
    activityInfo:{},
    promotionStartTime:"",
    tips:"",
    bonus:"",
    scoreUnit:"none",
    scoreUnitDec:"积分+",
    price:"none",
    priceUnit:"none",
    bonus1:"",
    bonus1Dec:"",
    scoreUnit1: "none",
    scoreUnit1Dec: "积分+ ",
    price1: "none",
    priceUnit1: "none",
    signUpDec: "立即报名",
    signUpStyle: ""
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    let promotionID = options.id;
    let sessionID = "";
    if (options.sessionid) {
      sessionID = options.sessionid;
    }
    this.setData({
      promotionID: promotionID,
      sessionID: sessionID,
      scoreUnitDec: getApp().globalData.jifen + "+",
      scoreUnit1Dec: getApp().globalData.jifen + "+ ",
    })
    this.getActivityInfoConfirm();
  },

  getActivityInfoConfirm:function(){
    let promotionID = this.data.promotionID;
    let sessionID = this.data.sessionID;
    let activityInfo = this.data.activityInfo;
    let promotionStartTime = this.data.promotionStartTime;
    let tips = this.data.tips;
    let bonus = this.data.bonus;
    let scoreUnit = this.data.scoreUnit;
    let scoreUnitDec = this.data.scoreUnitDec;
    let price = this.data.price;
    let priceUnit = this.data.priceUnit;
    let bonus1 = this.data.bonus1;
    let bonus1Dec = this.data.bonus1Dec;
    let scoreUnit1 = this.data.scoreUnit1;
    let scoreUnit1Dec = this.data.scoreUnit1Dec;
    let price1 = this.data.price1;
    let priceUnit1 = this.data.priceUnit1;

    let postData = {
      MallID: getApp().globalData.mallId,
      PromotionID: promotionID,
      SessionID: sessionID
    }
    let that  = this;
    common.invokeAPI(api.ApiRootUrl_Hui_Activity + 'ActivityInfoConfirm', postData, {
      successCallback: function (res) {
        if (res && res.d) {
          activityInfo = res.d;
          promotionStartTime = res.d.StartTime;
          var sessionDate = common.dateFormat(res.d.SessionStartTime, 'yyyy年MM月dd日');
          var sessionStartTime = common.dateFormat(res.d.SessionStartTime, 'HH:mm');
          var sessionEndTime = common.dateFormat(res.d.SessionEndTime, 'HH:mm');
          activityInfo.sessionDate = sessionDate;
          activityInfo.times = sessionStartTime + "-" + sessionEndTime;
          var type = res.d.PayType;
          if (type == 0) {
            bonus1Dec = '免费参与';
          } else if (type == 1) {
            //积分支付
            scoreUnit = "";
            scoreUnitDec = getApp().globalData.jifen
            
            bonus1Dec = res.d.DeductionBonus;
            scoreUnit1 = "";
            scoreUnit1Dec = getApp().globalData.jifen
            tips = '（若未报名成功，则会返还' + getApp().globalData.jifen+ '）';
          } else if (type == 2) {
            //金额支付
            bonus = "none";
            price = "";
            priceUnit = "";

            bonus1 = "none";
            price1 = "";
            priceUnit1 = "";
            tips = '（若未报名成功，则会返还金额）';
          } else if (type == 3) {
            //混合支付
            scoreUnit = "";
            price = "";
            priceUnit = "";

            bonus1Dec = res.d.DeductionBonus;
            scoreUnit1 = "";
            price1 = "";
            priceUnit1 = "";
            tips = '（若未报名成功，则会返还支付金额和' + getApp().globalData.jifen + '）';
          }
          that.setData({
            promotionStartTime: promotionStartTime,
            activityInfo: activityInfo,
            tips: tips,
            bonus: bonus,
            scoreUnit: scoreUnit,
            scoreUnitDec: scoreUnitDec,
            price: price,
            priceUnit: priceUnit,
            bonus1: bonus1,
            bonus1Dec: bonus1Dec,
            scoreUnit1: scoreUnit1,
            scoreUnit1Dec: scoreUnit1Dec,
            price1: price1,
            priceUnit1: priceUnit1,
          })
        }
      },
      errorCallback: function (res) {
        wx.showModal({
          content: res.e,
          success: function (res) {
            if (res.confirm) { //这里是点击了确定以后
              let promotion = that.domain + "a/hui/" + getApp().globalData.mallId + "/promotion/index?t=1";
              common.goRoutePage(promotion);
            } else { }
          }
        }) 
      }
    });
  },

  signUp: function (){
    if (this.data.signUpStyle == "disabled") { return }
    let signInfo = wx.getStorageSync("SignInfo");
    if (common.isNullOrEmpty(signInfo)){
      this.signPost();
    } else {
      this.signPostWithInfo(signInfo);
    }
  },

  signPostWithInfo: function (signInfo) {
    let promotionID = this.data.promotionID;
    let sessionID = this.data.sessionID;
    let signUpDec = "提交中...";
    let signUpStyle = "disabled";
    this.setData({
      signUpDec: signUpDec,
      signUpStyle: signUpStyle
    })
    let that = this;
    var postData = {
      MallID: getApp().globalData.mallId,
      PromotionID: promotionID,
      PromotionName: this.data.activityInfo.PromotionName,
      PromotionStartTime: this.data.promotionStartTime,
      SignUpInfo: signInfo,
      SessionID: sessionID
    };
    console.log(JSON.stringify(postData));
    common.invokeAPI(api.ApiRootUrl_Hui_Activity + "ActivitySignUpWithSignInfo", postData, {
      successCallback: function (res) {
        console.log(JSON.stringify(res));
        if (res && res.d && res.d.SignResult) {
          var isFree = false;
          //判断是否是无积分无金额报名
          if (!res.d.IsNeedDeduBonus && !res.d.IsNeedFee) {
            isFree = true;
          }

          if (res.d.IsNeedFee) {
            var parUrl = res.d.PayUrl;
            let id = that.getQueryString(parUrl,"id");
            that.popPay.accquireOrderInfo(id);
            let signUpDetail = that.domain + "a/hui/" + getApp().globalData.mallId + '/activity/SignUpDetail?id=' + promotionID + '&oid=' + res.d.OrderID + '&sessionid=' + res.d.SessionID;
            that.setData({
              isShow: true,
              signUpDetail: signUpDetail
            });
            return;
          }
          var signUpResult = that.domain + "a/hui/" + getApp().globalData.mallId + '/activity/SignUpResult?id=' + promotionID + '&success=true&oid=' + res.d.OrderID + '&sessionid=' + res.d.SessionID;
          wx.removeStorageSync("SignInfo");
          common.goRoutePage(signUpResult);

        } else {
          that.showFail(res, "提交失败");
        }
      },
      errorCallback: function (res) {
        if (res.m == 329) {
          wx.showModal({
            content: '您还没有绑定手机号，无法报名此活动。是否去绑定手机号？',
            success: function (res) {
              if (res.confirm) { //这里是点击了确定以后
                let redirectUrl = that.domain + "a/hui/" + getApp().globalData.mallId + "/activity/detailV2?id=" + that.data.promotionID;
                let Bindmobile = that.domain + "a/user/" + getApp().globalData.mallId + "/bindmobile?redirectUrl=" + redirectUrl;
                common.goRoutePage(Bindmobile);
              } else { }
            }
          }) 
        }
        else if (res.m == 403) {
          wx.showModal({
            content: '您还不是会员，无法报名此活动。是否先去开通会员卡？',
            success: function (res) {
              if (res.confirm) { //这里是点击了确定以后
                let redirectUrl = that.domain + "a/hui/" + getApp().globalData.mallId + "/activity/detailV2?id=" + that.data.promotionID;
								let Obc = that.domain + "a/user/" + getApp().globalData.mallId + "/obc?redirectUrl=" + redirectUrl;
                common.goRoutePage(Obc);
              } else { }
            }
          }) 
        }
        else {
          that.showFail(res);
        }
      }
    });
  },

  getQueryString: function (parUrl, name) {
    var reg = new RegExp("(^|&)" + name + "=([^&]*)(&|$)", "i");
    var num = parUrl.indexOf("?");
    parUrl = parUrl.substr(num + 1).match(reg);;
    if (parUrl != null) return unescape(parUrl[2]); 
    return null;
  },

  closepal: function () {
    this.setData({
      isShow: false,
    })
    let signUpDetail = this.data.signUpDetail;
    if (!common.isNullOrEmpty(signUpDetail)) {
      common.goRoutePage(signUpDetail);
    }
  },

  signPost: function () {
    let promotionID = this.data.promotionID;
    let sessionID = this.data.sessionID;
    let signUpDec = "提交中...";
    let signUpStyle = "disabled";
    this.setData({
      signUpDec: signUpDec,
      signUpStyle: signUpStyle
    })
    let that = this;
    var postData = {
      MallID: getApp().globalData.mallId,
      PromotionID: promotionID,
      PromotionName: this.data.activityInfo.PromotionName,
      PromotionStartTime: this.data.promotionStartTime,
      SessionID: sessionID
    };
    common.invokeAPI(api.ApiRootUrl_Hui_Activity + "SignUp", postData, {
      successCallback: function (res) {
        if (res && res.d && res.d.SignResult) {
          var isFree = false; 
          //判断是否是无积分无金额报名
          if (!res.d.IsNeedDeduBonus && !res.d.IsNeedFee) {
            isFree = true;
          }
          if (res.d.IsNeedFee) {
            var parUrl = res.d.PayUrl;
            let id = that.getQueryString(parUrl, "id");
            let signUpDetail = that.domain + "a/hui/" + getApp().globalData.mallId + '/activity/SignUpDetail?id=' + promotionID + '&oid=' + res.d.OrderID + '&sessionid=' + res.d.SessionID;
            that.popPay.accquireOrderInfo(id);
            that.setData({
              isShow: true,
              signUpDetail: signUpDetail
            });
            return;
          }
          var signUpResult = that.domain + "a/hui/" + getApp().globalData.mallId + '/activity/SignUpResult?id=' + promotionID + '&success=true&oid=' + res.d.OrderID + '&sessionid=' + res.d.SessionID;
          common.goRoutePage(signUpResult);
        } else {
          that.showFail(res, "提交失败");
        }
      },
      errorCallback: function (res) {
        if (res.m == 329) {
          wx.showModal({
            content: '您还没有绑定手机号，无法报名此活动。是否去绑定手机号？',
            success: function (res) {
              if (res.confirm) { //这里是点击了确定以后
                let redirectUrl = that.domain + "a/hui/" + getApp().globalData.mallId + "/activity/detailV2?id=" + that.data.promotionID;
                let Bindmobile = that.domain + "a/user/" + getApp().globalData.mallId + "/bindmobile?redirectUrl=" + redirectUrl;
                common.goRoutePage(Bindmobile);
              } else { }
            }
          })
        }
        else if (res.m == 403) {
          wx.showModal({
            content: '您还不是会员，无法报名此活动。是否先去开通会员卡？',
            success: function (res) {
              if (res.confirm) { //这里是点击了确定以后
                let redirectUrl = that.domain + "a/hui/" + getApp().globalData.mallId + "/activity/detailV2?id=" + that.data.promotionID;
         								 that.domain + "a/user/" + getApp().globalData.mallId + "/obc?redirectUrl=" + redirectUrl;
                common.goRoutePage(Obc);
              } else { }
            }
          })
        }
        else {
          that.showFail(res);
        }
      }
    });

  },
  showFail: function (res, message) {
    if (message) {
      wx.showToast({
        icon: 'none',
        duration: 2000,
        title: message,
      });
    } else {
      if (res.m == 505) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: "所有剩余场次您均已报名参与",
        });
      } else if (res.m == 508) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: "太火爆了，所有场次均已报满",
        });
      } else if (res.m == 520) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: "来晚了一步，所有场次报名时间已结束",
        });
      } else if (res.m == 523) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: "您的" + getApp().globalData.jifen + "不足，无法报名",
        });
      } else {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg
        });
      }
    }
    this.setData({
      signUpDec: "提交失败",
      btnStartStyle: "disabled"
    })
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {
    this.popPay = this.selectComponent("#popPay");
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

}))