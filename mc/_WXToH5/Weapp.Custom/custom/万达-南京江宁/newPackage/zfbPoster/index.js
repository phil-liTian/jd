// views/integral/index/index.js
const master = require("../../utils/app/master.js");
const common = require("../../utils/common.js");
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    imageUrl:"https://i1.mallcoo.cn/sp_mall/61m0j358-2307-4f43-91a1-8513a85d05d5.png",
    isShow:false
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
      this.getImage()
  },
 /**
  * 获取图片
  */
  getImage:function(){
    var _this=this;
    var postData = {
      MallID: getApp().globalData.mallId,
      ConfigKey: "WD_littleApp_zfbPoster"
  }
  common.invokeAPI(getApp().globalData.domain+"api/custom/MallExtentionConfig/GetMallExtentionConfig", postData, {
    successCallback:function(res){
       var imageUrl = res.d.ConfigValue;
       if(imageUrl){
        _this.setData({
          imageUrl:imageUrl
         })
       }
       _this.setData({
        isShow:true
       })
    },
    errorCallback:function(){
      _this.setData({
        isShow:true
       })
    },
    isShowLoading:true
  });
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
)