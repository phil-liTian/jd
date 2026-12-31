// newPackage/redpackets/sendpacket/index.js
const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const app = getApp()
const $SiteDomain_PayCenter = "https://m-t.mallcoo.cn/a/pay/"
Page(
  master.build({

    /**
     * 页面的初始数据
     */
    data: {
      smoney:'0.00',//输入的红包
      isdisabled:true
    },

    //监听红包输入
    moneychange(e) {
      let val = e.detail.value
      if (val.length > 0) {
        this.setData({
          isdisabled: false
        })
      } else {
        this.setData({
          isdisabled: true
        })
      }
      this.setData({
        smoney: val
      })
    },

    //发送红包
    sendgift(){
      var self=this
      var postData = {
        MallID: app.globalData.mallId,
        Amount: self.data.smoney,
        CallbackUrl:`${app.globalData.domain}a/custom/${app.globalData.mallId}/deposit/paysuccess?orderNo=`
      };
      common.invokeAPI(app.globalData.domain + 'api/custom/Deposit/RedEnvelopeRecharge', postData, {
        successCallback: function (res) {
          if (res.d){
            debugger
            var result=res.d
            if (!common.isNullOrEmpty(result.PayOrderID)){
              self.popPay.accquireOrderInfo(result.PayOrderID);
              self.setData({
                isShow: true,
              });
            }
          }
        },
        errorCallback:function(err){
          common.showToast(err.e);
        }
      })
    },
  
    getQueryString: function (payUrl, name) {
      var reg = new RegExp("(^|&)" + name + "=([^&]*)(&|$)", "i");
      var num = payUrl.indexOf("?");
      payUrl = payUrl.substr(num + 1).match(reg);;
      if (payUrl != null) return unescape(payUrl[2]);
      return null;
    },
  
    closepal: function () {
      this.setData({
        isShow: false,
      })
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      if (!common.isLogin()) {
        common.goAuthPage(this.pageUrl);
        return;
      }
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
      this.popPay = this.selectComponent("#popPay");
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