const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');
const app = getApp();
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    promotionID: -1,
    sessionID: -1,
    oid: -1,
    archlistUrl:`${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}/mycoupon/index`,  //券列表
    actiinfo:{}, //报名信息
    actimation:{}, //报名姓名和电话
    isshowpop:true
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

    let actimation= this.data.actimation
    actimation.actiname = options.actiname
    actimation.actitel = options.actitel

    this.setData({
      promotionID: promotionID,
      sessionID: sessionID,
      oid: oid,
      jifen: getApp().globalData.jifen,
      actimation:actimation
    })
  },

  getActivitySignDetail: function () {
    let detail = this.data.detail;
    let that = this;
    let postData = {
      MallID: app.globalData.mallId,
      PromotionID: this.data.promotionID,
      SessionID: this.data.sessionID,
      OrderID: this.data.oid
    }
    common.invokeAPI(api.ApiRootUrl_Hui_Activity + 'GetActivitySignDetail', postData, {
      successCallback: function (res) {
        if (res && res.d) {
          detail = res.d;
          var vcodeUrl = detail.CodeUrl;
					detail.CodeUrl = common.isNullOrEmpty(detail.CodeUrl) ? '' : detail.CodeUrl
          let start = res.d.SessionStartTime.replace(/\//g,'.') + " ~"
          let end = res.d.SessionEndTime.replace(/\//g,'.')
          detail.starttime = start;
          detail.endtime = end;

          //参加场次时间
          detail.attendtime = res.d.SessionStartTime.replace(/\//g,'.') + " ~ " +res.d.SessionEndTime.replace(/\//g,'.')
          //签到场次时间
          detail.registertime = res.d.ConsumeStartTime.replace(/\//g,'.') + " ~ " +res.d.ConsumeEndTime.replace(/\//g,'.')

          detail.codeImg = that.domain + "a/home/" + vcodeUrl;
					
          that.setData({
            actiinfo: detail,
          })
        }
      },
      errorCallback: function (res) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg
        });
      }
    });
  },

  //获取副标题
  getsubtit() {
    var self=this
    var postData = {
      MallID: app.globalData.mallId,
      PromotionID: this.data.promotionID,
      UserToken: common.getAuthToken()
    }
    common.invokeAPI(api.ApiRootUrl_Hui_Activity + 'GetActivityInfo', postData, {
      successCallback: function (res) {
        if (res != null && res.d != null) {
          let actiinfo=self.data.actiinfo
          actiinfo.SubTitle=res.d.SubTitle
          self.setData({
            actiinfo:actiinfo
          })
        }
      }
    })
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
          let actiinfo=self.data.actiinfo
          actiinfo.NickName=NickName
          self.setData({
            actiinfo:actiinfo
          })
        }
      },
    })
  },
  //查看预约凭证
  viewpop(){
    this.setData({
      isshowpop:false
    })
  },

  hidepop(){
    this.setData({
      isshowpop:true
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
    this.getActivitySignDetail();
    this.getsubtit();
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