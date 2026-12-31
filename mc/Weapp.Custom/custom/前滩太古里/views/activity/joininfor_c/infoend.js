// views/activity/joininfor/infoend.js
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
    oid: -1,
    success: false,
    result:"",
    info:"",
    checkDetailStyle:"",
    ADPicList:""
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
    let oid = options.oid;
    let success = options.success;
    this.setData({
      promotionID: promotionID,
      sessionID: sessionID,
      success: success,
      oid: oid
    })
    this.getActivityInfo();
    this.getFocusPhotos();
  },

  getActivityInfo: function(){
    let result = this.data.result;
    let info = this.data.info;
    let success = this.data.success;
    let checkDetailStyle = this.data.checkDetailStyle;
    let that = this;
    var postData = {
      MallID: getApp().globalData.mallId,
      PromotionID: this.data.promotionID,
      UserToken: common.getAuthToken()
    };
    common.invokeAPI(api.ApiRootUrl_Hui_Activity + "GetActivityInfo", postData, {
      successCallback: function (res) {
        if (res != null && res.d != null) {
          //分享
          let _free = true;
          let _bonus = false;
          let _price = false;
          let _audit = false;
          if (res.d.IsDeductionBonus) {
            _free = false;
            _bonus = true;
          }
          if (res.d.IsNeedFee) {
            _free = false;
            _price = true;
          }
          if (res.d.IsAudit) {
            _audit = true;
          }
          if (_free) {
            //无积分无金额
            if (_audit) {
              //需要审核
              result = '提交成功';
              info = '请耐心等待审核结果';
            } else {
              //无需审核
              result = '报名成功';
              info = '已成功报名，请留意入场时间以免错过精彩活动';
            }
          } else {
            //有支付积分金额
            if (success == 'false') {
              //积分不足报名失败
              result = '报名失败';
              checkDetailStyle = "none";
              info = getApp().globalData.jifen + '不足，报名失败';
            } else {
              if (_audit) {
                //需审核
                result = '提交成功';
                if (_bonus) {
                  //单积分支付
                  info = '请耐心等待审核结果，若未审核成功，系统将自动退还已支付的' + getApp().globalData.jifen;
                }
                if (_price) {
                  //单金额支付
                  info = '请耐心等待审核结果，若未审核成功，系统将自动退还已支付的金额';
                }
                if (_bonus && _price) {
                  //混合支付
                  info = '请耐心等待审核结果，若未审核成功，系统将自动退还已支付的金额和' + getApp().globalData.jifen;
                }
              } else {
                //无需审核
                result = '报名成功';
                info = '已成功报名，请留意入场时间以免错过精彩活动';
              }
            }
          }
          that.setData({
            result: result,
            info: info,
            checkDetailStyle: checkDetailStyle
          })
        }
      }, errorCallback: function (res) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg
        });
      }
    });
  },
  getFocusPhotos: function(){
    var postData = {
      MallID: getApp().globalData.mallId,
      Code:"TGL_ADConfig"
    };
    common.invokeAPI(this.domain + "api/custom/common/GetFocusPhotos", postData, {
      successCallback:  (res) => {
        if (res != null && res.d != null) {
          let ADPicList = res.d; 
          ADPicList.forEach(el => {
            el.ImageUrl = common.formatImgUrl(el.ImageUrl, 686, 220, 2, 100, '_raw')
          });
          this.setData({
            ADPicList
          })
        }
      }, errorCallback: function (res) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : "获取广告位失败"
        });
      }
    });
  },
  checkDetail: function () {
    let signUpDetail = this.domain + "a/hui/" + getApp().globalData.mallId + '/activity/SignUpDetail?id=' + this.data.promotionID + '&oid=' + this.data.oid + '&sessionid=' + this.data.sessionID;
    console.log(signUpDetail);
    common.goRoutePage(signUpDetail);
  },
  backToList: function () {
    var pages = getCurrentPages() //当前页面栈
    let index = 0;
    for (var i in pages) {
      if (pages[i].route == "views/promotion/index/index") {
        index = i;
      }
    }
    if (index != 0) {
      let number = pages.length - index - 1;
      wx.navigateBack({
        delta: number
      });
    } else {
      let list = this.domain + "a/hui/" + getApp().globalData.mallId + '/promotion/index?t=1';
      common.goRoutePage(list, "redirectTo");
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