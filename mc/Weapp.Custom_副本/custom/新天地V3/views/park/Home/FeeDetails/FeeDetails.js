var util = require("../../utils/util.js");
const master = require("../../../../utils/app/master.js");
const common = require("../../../../utils/common.js");
const app = getApp();
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    headTitle: '缴费说明',
    payDesc: '',
    //埋点信息
    _st_data: {
      _cp: "home/index",
      _tit: "缴费说明"
    },
    shareData: {
      ShareTitle: '缴费说明'
    }
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function(options) {
    this.setData({
      mallID: getApp().globalData.mallId,
      pid: parseInt(options.pid || 0)
    });
    //测试用
    const curHandle = this; 
    if (false && curHandle.data.env) {
      common.setCookie(curHandle.data.mFwsName, "", curHandle.data.mFwsExp);
    }
    this.getOrder();
  },
  getOrder() {
    let curHandle = this;
    util.invokeAPI_Util(util.apiPrefix("/Park/ParkBaseInfo"), {
      ParkID: curHandle.data.pid
    }).then(res => {
      if (res != null && res.m == 1 && res.d != null && res.d.PayDesc != null) {
        curHandle.setData({
          payDesc: res.d.PayDesc
        })
      }
      console.log(res);
    });
  },
  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function() {

  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function() {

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
    let shareUrl = this.shareUrl;
    return {
      path: shareUrl
    }
  },
  onShareTimeline: function () {
    return {
      title: this.data.shareData.ShareTitle,
    }
  },
  // gotoBack(e) {
  //   wx.navigateBack({
  //     delta: 1
  //   })
  //   return;
  // }
}))