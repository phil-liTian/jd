const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      target: '',
      callback: ''
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      const self = this
      this.setData({
        callback: decodeURIComponent(options.callback),
        target: decodeURIComponent(options.target)
      })
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHeAPI/IMSSendMessage`, { "MallID": getApp().globalData.mallId}, {
        successCallback: function (res) {
          if(res.m===1 && res.d.bizCode===1){
            setTimeout(()=>{
              common.goRoutePage(self.data.target, "redirectTo");
            },2000)
            return
          }else{
            // setTimeout(()=>{
            //   common.showToast(res.d.msg);
            // },1000)
          }
          setTimeout(()=>{
            common.goRoutePage(self.data.callback, "redirectTo");
          },2000)
        },
        errorCallback: function (res) {
          common.showToast("网络开小差，请稍后再试")
          setTimeout(()=>{
            wx.navigateBack();
          },2000)
        }
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () { },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () { },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () { },

  }),
)
