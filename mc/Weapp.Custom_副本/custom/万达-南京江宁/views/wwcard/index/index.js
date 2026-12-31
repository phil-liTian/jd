// views/integral/index/index.js
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    backgroundValue: 'rgba(255, 255, 255, 0)',
    APIDomain: getApp().globalData.domain + 'api/fun/', //api域名
    WebDomain: getApp().globalData.domain + 'a/custom/', //web域名
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.getUrl()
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
  onShareAppMessage: function (res) {
  },
  getUrl:function(){
    let _this = this;
    
    let postData = {
      MallID: getApp().globalData.mallId,
      ConfigKey: 'WD_Goods_GiftBag_URL',
    }
    common.invokeAPI(getApp().globalData.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
      successCallback: function (res) {
        if (res.d) {
          _this.setData({
            url:res.d.ConfigValue
          })
        }
      },
      errorCallback: function (res) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },
}))