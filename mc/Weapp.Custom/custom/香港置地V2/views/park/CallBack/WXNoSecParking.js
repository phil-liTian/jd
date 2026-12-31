const master = require("../../../utils/app/master.js");
const util = require("../utils/util.js");
const app = getApp();
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    headTitle: '无感停车',
    isShow: false,
    plateNo: "",
    message: "",
    //埋点信息
    _st_data: {
      _cp: "CallBack/WXNosecParking",
      _tit: "无感停车"
    },
    shareData: {
      ShareTitle: '无感停车'
    }
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function(options) {
    this.setData({
      mallID: getApp().globalData.mallId,
      pid: options.pid || 0,
      plateNo: options.plate || ""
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
    const curHandle = this;
    let postData = {
      MallID: curHandle.data.mallID,
      OpenId: curHandle.data.openid,
      PlateNo: curHandle.data.plateNo,
      needQueryState: true
    };
    util.invokeAPI_Util(util.apiPrefix("/BindCar/GetBindCarWeixin"), postData).then(resA => {
      if (resA != null && resA.m != null && resA.m == 1 && resA.d != null && resA.d.WeixinPath == "") {
        curHandle.setData({
          isShow: true
        });
      } else {
        curHandle.setData({
          message: "未成功开通微信无感支付"
        })
      }
    });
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
}))