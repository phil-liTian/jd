// views/general/comingsoon.js
const master = require("../../utils/app/master.js");
const common = require("../../utils/common.js");
const app = getApp();
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    jdPayData:{},
    isFirstIn: true
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    let appId = options.appId ? options.appId : "";
    let targetPath = options.targetPath ? options.targetPath : "";
    let extraData = options.extraData? options.extraData : "";
    let jdPayData = this.data.jdPayData;
    //console.log("onLoad")
    //console.log("options = ", + options)
    console.log("onLoad options = " + JSON.stringify(options))
    if(!common.isNullOrEmpty(appId)){
      jdPayData.appId = appId;
    }
    if(!common.isNullOrEmpty(targetPath)){
      jdPayData.targetPath = decodeURIComponent(targetPath);
    }
    if(!common.isNullOrEmpty(extraData)){
      jdPayData.extraData = JSON.parse(decodeURIComponent(extraData));
    }
    this.setData({
      jdPayData: jdPayData
    })
  },

  jdH5Pay: function () {
    let url = this.data.jdPayData.extraData.returnH5Url;
    if(!common.isNullOrEmpty(url)){
      common.goRoutePage(url, "redirectTo")
    }
  },

  openMiniProgram: function () {
    let that = this;
    let jdPayData = this.data.jdPayData;
    let extraData =  jdPayData.extraData ;
    //extraData.returnH5Url = "";-
    //extraData.bizToken = "BEAFD451-AE0A-4EFD-BB33-0D9E9A068525"
    wx.navigateToMiniProgram({
      appId: jdPayData.appId,
      path: jdPayData.targetPath,
      extraData: extraData,
      //envVersion: 'trial',
      success(res) {
        // 打开成功
        //common.showToast("--打开成功--")
        that.setData({
          isFirstIn : false
        })
      },
      fail(res){
        // 打开失败
        //common.showToast("--打开失败--")
        that.jdH5Pay();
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
    console.log("onshow")
    if(this.data.isFirstIn){
      return;
    }
    if(wx.getEnterOptionsSync().referrerInfo.appId){
      let appId = wx.getEnterOptionsSync().referrerInfo.appId;
      console.log("appId = " , appId)
      
    }
    let extraData = wx.getEnterOptionsSync().referrerInfo.extraData ? wx.getEnterOptionsSync().referrerInfo.extraData : '';
    console.log("extraData = " , JSON.stringify(extraData))
    if(wx.getEnterOptionsSync().referrerInfo.extraData){
      console.log("bizToken = " + wx.getEnterOptionsSync().referrerInfo.extraData.bizToken);
      console.log("returnH5Url = " + wx.getEnterOptionsSync().referrerInfo.extraData.returnH5Url);
      let extraData = wx.getEnterOptionsSync().referrerInfo.extraData
      if(!common.isNullOrEmpty(extraData.returnH5Url)){
        common.goRoutePage(extraData.returnH5Url, "redirectTo")
      }
      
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
    this.setData({
      isFirstIn : true
    })
  },

}))