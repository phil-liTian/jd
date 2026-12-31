// newPackage/redpackets/sendpacket/index.js
const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const app = getApp()
Page(
  master.build({

    /**
     * 页面的初始数据
     */
    data: {
      RedEnvelopeID:'',  //点对点
      BatchID:''  // 商场
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      if (!common.isLogin()) {
        common.goAuthPage(this.pageUrl);
        return;
      }
      
      if (this.options.redEnvelopeID){
        this.setData({
          RedEnvelopeID:this.options.redEnvelopeID
        })
      }
      
      if (this.options.batchID){
        this.setData({
          BatchID:this.options.batchID
        })
      }
    },

    //领取红包
    getgift(){
      var self=this
      if (!common.isNullOrEmpty(self.data.RedEnvelopeID)){
        var postData = {
          MallID: app.globalData.mallId,
          RedEnvelopeID:self.data.RedEnvelopeID
        };
        common.invokeAPI(app.globalData.domain + 'api/custom/Deposit/ReceiveRedEnvelope', postData, {
          successCallback: function (res) {
            wx.showModal({
              title: '提示',
              content: "领取成功",
              showCancel: false,
              success: function (res) {
                if (res.confirm) {
                  common.goRoutePage(`${app.globalData.domain}a/custom/${app.globalData.mallId}/deposit/mydeposit`)
                } else if (res.cancel) {
                  console.log('用户点击取消')
                }
              }
            })
            
          },
          errorCallback:function(err){
            common.showToast(err.e);
          }
        })
      }else{
        var postData = {
          MallID: app.globalData.mallId,
          BatchID:self.data.BatchID
        };
        common.invokeAPI(app.globalData.domain + 'api/custom/Deposit/ReceiveRedEnvelopeByMall', postData, {
          successCallback: function (res) {
            common.goRoutePage(`${app.globalData.domain}a/custom/${app.globalData.mallId}/deposit/mydeposit`)
          },
          errorCallback:function(err){
            common.showToast(err.e);
          }
        })
      }
      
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