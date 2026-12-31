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
    isLogin:true,
    mallID: getApp().globalData.mallId,
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      isLogin:common.isLogin(),
      mallID: getApp().globalData.mallId
    })
  },
  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {
    this.setData({
      isLogin:common.isLogin(),
      mallID: getApp().globalData.mallId
    })
  },
  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () { 
    this.setData({
      isLogin:common.isLogin(),
      mallID: getApp().globalData.mallId,
    })
  },
  onShareAppMessage: function (res) {
  },
  gotoauthPage:function(){
		common.goAuthPageParamter("_ops_id=2000&_ops_data="+encodeURIComponent("会员权益"),this.pageUrl);
	},
}))