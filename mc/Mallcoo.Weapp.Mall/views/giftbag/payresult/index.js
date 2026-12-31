const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const app = getApp();
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    WebDomain: getApp().globalData.domain + 'a/giftbag/', //web域名
  },
  
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function(options) {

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

  gotoPageIndex:function(){
    let pid = this.options.pid;   
    common.goRoutePage(this.data.WebDomain + getApp().globalData.mallId + '/giftbag/index?id='+pid);
  },
  gotoPageOrder:function(){
    //进到订单详情需要带OrderID
    let id = this.options.id;   
    common.goRoutePage(this.data.WebDomain + getApp().globalData.mallId + '/giftbag/detail?id=' + id);
  }
}))