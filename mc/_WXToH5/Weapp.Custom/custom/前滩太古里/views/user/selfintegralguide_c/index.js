const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
     pageData:'',//页面数据
  },

  getdata:function(){
    let self = this;
    common.invokeAPI(api.ApiRootUrl_User + "User/GetSelfIntegralGuide", { MallID: getApp().globalData.mallId }, {
      successCallback: function (res) {
        var pageData = '';
        if (res.m == 1) {
          pageData = res.d.BonusGuide == null ? '' : res.d.BonusGuide;
          
        } else {
          pageData = res.e;
        }
        self.setData({
          pageData:pageData
        })
        
      }
    })
   
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({ jifen: getApp().globalData.jifen })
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
    this.getdata();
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