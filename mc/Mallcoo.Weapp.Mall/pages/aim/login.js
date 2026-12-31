const api = require('../../utils/config/api.js');
const common = require('../../utils/common.js');
const siteCommon = require('../../utils/config/site.js');

Page({

  /**
   * 页面的初始数据
   */
  data:{
    hidden:true, 
    btnConfirmText:'确认登录', 
    step:1,//1：同意授权并继续；2：继续
    mallName:'',
    area:'',
    mid:0,
    mac:'',
    content:'',
    tips:'',
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    var self = this;
    if(!!common.getCookie(siteCommon.Cookie_TokenName)){
      self.setData({
        hidden:false,
      })
    }
    let mac = options.mac;//
    let mid = options.mid;// 
 
    self.setData({
      mac: decodeURIComponent(mac),
      mid:mid
    })

    if(!common.getAuthToken()){
      self.gotoLogin(mac,mid);
      return;
    }
    self.getMall(mac);
  },

  /**
   * 确定登录
   */
  loginConfirm:function(){
    var self = this;
    if(self.data.step==2){
      common.goRoutePage(getApp().globalData.homePageUrl, "reLaunch");
      return;
    }
      common.invokeAPI(api.ApiRootUrl_Aim+'equipment/authorize', {
        mallId:self.data.mid,
        mac: self.data.mac
      }, {
        successCallback: function (res) {
          console.log(res)
          self.setData({
            step:2,
            content:res?.d.content,
            tips:res?.d.tips,
            btnConfirmText:'知道了'
          })
        },errorCallback:function(err){
          common.showToast(err.e)
        }
      })
  },

  gotoLogin: function(mac,mid){
    let url = getApp().globalData.domain+ "a/user/"+getApp().globalData.mallId+"/aim/login?mac="+mac+"&mid="+mid;
    console.log(url)
    common.goAuthPage(url);
  },

  /**
   * 获取商场信息
   */
  getMall:function(mac){
    var self = this;
    common.invokeAPI(api.ApiRootUrl_Aim + 'equipment/detail', {
      mac: mac
    }, {
        successCallback: function (res) {
          self.setData({
            mallName: res?.d.mallName,
            area: res?.d.blockName + ' ' + res?.d.floorName,
          })
        },
        errorCallback: function (err) {
          console.log(err)
          wx.showLoading({
            title: err.d.content,
          })
        }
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