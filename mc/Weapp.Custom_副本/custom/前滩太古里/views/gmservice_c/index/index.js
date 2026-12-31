// views/general/comingsoon.js
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
     isShow:false
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
      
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
    var _this=this;
    var postData = {
      MallID: getApp().globalData.mallId,
      ConfigKey: "GM_IsEnabled"
    }
    common.invokeAPI(getApp().globalData.domain+"api/custom/MallExtentionConfig/GetMallExtentionConfig", postData, {
      successCallback: function (res) {
          var ConfigValue = res.d.ConfigValue;
          if(ConfigValue=="1"||ConfigValue==1)
          {
              common.goRoutePage(getApp().globalData.domain+"a/custom/"+getApp().globalData.mallId+"/gmservice/wellmap","redirectTo")
          }else if(ConfigValue=="2"||ConfigValue==2){
              common.goRoutePage(getApp().globalData.domain+"a/home/"+getApp().globalData.mallId,"redirectTo")
          }else 
          {
            _this.setData({
              isShow:true
            })
          }
      },
      errorCallback: function (res) 
      {
        _this.setData({
          isShow:true
        })
      }
    });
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