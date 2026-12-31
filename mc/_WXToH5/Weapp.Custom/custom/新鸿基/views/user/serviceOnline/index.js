// views/integral/index/index.js
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    ConfigValue: {},
    serviceList: {},
    home_mDomain: `${getApp().globalData.domain}`,
    mallId: `${getApp().globalData.mallId}`,
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.getconfigValue();
    this.getconfigValueTypeId();
  },


  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () { },
  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {

  },
  getconfigValue: function () {
    var that = this
    let postData = {
      MallID: getApp().globalData.mallId,
      ConfigKey: 'Online_service_logo',
    }
    common.invokeAPI(that.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
      successCallback: (res) => {
        if (res.d) {
          let ConfigValue = JSON.parse(res.d.ConfigValue);
          this.setData({
            ConfigValue
          })
        }
      },
      errorCallback: (res) => { },
    })
  },
  getconfigValueTypeId: function () {
    var that = this
    let postData = {
      MallID: getApp().globalData.mallId,
      ConfigKey: 'Online_service_contentTypeId',
    }
    common.invokeAPI(that.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
      successCallback(res) {
        if (res.d) {
          var _value = res.d.ConfigValue
          if (_value != null) {
            that.getList(_value);
          }
        }

      },
      errorCallback() { },
    })
  },
  getList(_value) {
    let postData = JSON.parse(_value);
    common.invokeAPI(this.domain + 'api/content/article/GetList?_type=3', postData, {
      successCallback: (res) => {
        if (res.d && res.d.l) {
          let serviceList = res.d.l;
          this.setData({
            serviceList
          })
        }
      },
      errorCallback: (res) => { },
    })
  },
  handleContact(e) {
    console.log(JSON.stringify(e.detail.path) + "===CONTACT==path");
    console.log(JSON.stringify(e.detail.query) + "===CONTACT==query");
  },
  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () { },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () { },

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