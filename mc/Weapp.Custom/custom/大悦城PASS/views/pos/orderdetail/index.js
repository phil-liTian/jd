// views/activity/detail/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
const {getModulesByName} = require('../../../extra/apis/common')

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    isPayShow:false,
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.orderno = options.orderno
  },

  //去支付
  gotopay(){
    var postData = {
      mallId: getApp().globalData.mallId,
      orderNo: this.orderno,
      callbackUrl:`${this.domain}a/custom/${getApp().globalData.mallId}/pos/orderdetail?orderno=${this.orderno}`,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/paas-custom/pos/payRefundCompensateOrder`, postData, {
      successCallback: (res)=> {
        if(res.d.bizCode==1 || res.d.bizCode==1001){
          let result = res.d.data
          if(result.payOrderID){
            this.setData({
              isPayShow: true,
            });
            this.popPay.accquireOrderInfo(result.payOrderID);
          }
        }else{
          if(res.d.bizCode==1002){
            //0元支付 刷新状态
            common.showToast('支付成功')
            this.getDetail()
          }else{
            common.showToast(res.d.msg)
          }
        }
      },
      errorCallback: (res)=> {
        common.showToast('支付失败')
      }
    })
  },

   //关闭
   closepal() {
    this.setData({
      isPayShow: false,
    })
  },

  getDetail(){
    var postData = {
      mallId: getApp().globalData.mallId,
      orderNo: this.orderno,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/paas-custom/pos/refundCompensateOrder`, postData, {
      successCallback: (res)=> {
        if(res.d.bizCode==1){
          let result = res.d.data
          result.shopIcon = common.formatImgUrl(result.shopIcon, 46, 46, 1, 100, '_raw')
          result.amount = result.amount.toFixed(2)
          result.couponAmount = result.couponAmount.toFixed(2)
          result.bonusAmount = result.bonusAmount.toFixed(2)
          result.realAmount = result.realAmount.toFixed(2)
          this.setData({
            orderdetail:result,
          })
        }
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
    this.popPay = this.selectComponent("#popPay");
    this.getDetail()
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
    this.closepal()
    let shareUrl = this.shareUrl
    return {
      title: this.data.shareData.ShareTitle,
      path: shareUrl,
      imageUrl: this.data.shareData.SharePhoto,
    }
  },
  onShareTimeline: function () {
    this.closepal()
    var pageUrl = encodeURIComponent(this.pageUrl)
    return {
      title: this.data.shareData.ShareTitle,
      query: `id=${this.data.promotionID}&changeMid=${getApp().globalData.mallId}&pageUrl=${pageUrl}`,
    }
  },

}))
