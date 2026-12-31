// views/gift/address/addindex.js
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    iscur:false,
    indexT: 0,
    additems:[],
    userWebDomain: getApp().globalData.domain + "a/user/",
    mallId: getApp().globalData.mallId,
    isOnShow:false,//判断是否执行了onshow
    windowHeight:"",
    navigationBarHeight:(getApp().globalData.statusBarHeight + 44) + "px"
  },
  //选择地址
  itemtap:function(e){
    let ind = e.currentTarget.dataset.index;
    this.setData({
      indexT: ind,
    })
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.getShippingAddressList(true);
    let _this = this;
    wx.getSystemInfo({
      success: function (res) {
        _this.setData({
          windowHeight: res.windowHeight
        })
      },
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
    let _this=this;
    var cookie_address = common.getCookie("_SelShippingAddress");
    if (cookie_address != null) {
      var addObj = JSON.parse(cookie_address);
      this.setData({
        indexT: addObj.ID,
      })
    }
    this.setData({
      mallId: getApp().globalData.mallId
    })
    if (_this.data.isOnShow) {//判断是否执行了onshow事件，如果执行过了则重新获取列表
      this.getShippingAddressList();
    } else {
      _this.setData({//如果还没有执行则设置isonshow为true
        isOnShow: true
      })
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
  /**
   * 获取地址列表
   */
  getShippingAddressList: function (isgoPage){//isgopage为true则表示需要当列表为空的时候跳转到编辑页
    wx.showLoading({
      title: '加载中',
      mask: true
    })
    let _this=this;
    common.invokeAPI(api.ApiRootUrl_User +"user/GetShippingAddressList", {}, {
      successCallback: function (res) {
        wx.hideLoading();
        if (res.m == 1 && res != null && res.d != null) {
          if (res.d.length <= 0 && isgoPage) {
            common.goRoutePage(_this.data.userWebDomain + getApp().globalData.mallId + "/ShippingAddressSubmit?addType=1&id=" + 0);
          } 
          else 
          {
            let addList = [];
            for (let i = 0; i < res.d.length;i++){
              let additem = res.d[i];
              additem.formatMobile = _this.formatMobile(additem.Mobile);
              addList.push(additem);
            }
            _this.setData({
              additems: addList
            })
          }
        }
      },
      errorCallback: function (res) {
        wx.hideLoading();
        common.showToast(typeof (res.e) == 'undefined' ? "网络异常,请重试" : res.e);
      }
    });
  },
  /**
   * 点击确定
   */
  click:function(){
    if (this.data.indexT == 0 || this.data.indexT==null){
      common.showToast("请选择收货地址");
      return;
     }
    let addItem = this.data.additems.find((item) => item.ID == this.data.indexT);
    common.setCookie('_SelShippingAddress', JSON.stringify(addItem));
    wx.navigateBack({
      delta: 1
    })
  },
  /**
   * 影藏电话号码中间四位
   */
  formatMobile: function (mobile){
    if (common.isNullOrEmpty(mobile)){
      return mobile
    }else{
      let reg = /(\d{3})\d{4}(\d{4})/;
      return mobile.replace(reg, '$1****$2')
    }
  },
  /**
   * 跳转新增地址页
   */
  gotoPageAddressSubmit:function(){
    if (this.data.additems.length>0)
    {
      common.goRoutePage(this.data.userWebDomain + getApp().globalData.mallId + "/ShippingAddressSubmit");
    }else{
      common.goRoutePage(this.data.userWebDomain + getApp().globalData.mallId + "/ShippingAddressSubmit?addType=1&id=" + 0);
    }
  }
}))