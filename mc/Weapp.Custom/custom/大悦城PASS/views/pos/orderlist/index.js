// views/activity/detail/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
// const api = require('../../../utils/config/api.js')

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
    orderlist:[],
    pageIndex: 1,
    pageSize: 10,
    showView: false,
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.pullDownComponent = this.selectComponent('#pulldown');
  },

  handleRefresh() {
    this.setData({
      orderlist: [],
      pageIndex: 1,
      showView: false
    })
    this.getList()
  },

  getList(){
    let orderlist = this.data.orderlist
    var postData = {
      mallId: getApp().globalData.mallId,
      pageIndex: this.data.pageIndex,
      pageSize: this.data.pageSize,
    }
    wx.showLoading({
      title: '加载中...',
    })
    common.invokeAPI(`${getApp().globalData.domain}api/paas-custom/pos/refundCompensateOrderList`, postData, {
      successCallback: (res)=> {
        wx.hideLoading()
        if(res.d.bizCode==1){
          let list = res.d.data.data
          if(list.length>0){
            let arr = list
            this.setData({
              showView: true
            })
            this.data.pageIndex += 1;
            this.selectComponent('#pulldown')?.loadingStatus(2, list.length === this.data.pageSize)
            arr.forEach((item)=>{
              item.url = `${this.domain}a/custom/${getApp().globalData.mallId}/pos/orderdetail?orderno=${item.orderNo}`
              item.orderClass = this.getstatusclass(item.payStatus)
              item.realAmount = item.realAmount.toFixed(2)
              orderlist.push(item)
            })
            this.setData({
              pageIndex:this.data.pageIndex,
              orderlist,
            })
          }else{
            if (this.data.pageIndex === 1) {
              this.setData({
                orderlist: []
              })
            }
            this.setData({
              showView: true
            })

            this.selectComponent('#pulldown')?.loadingStatus(0, this.data.pageIndex === 1)
          }
        }
      },
      errorCallback: (res)=> {
        wx.hideLoading()
        this.setData({
          showView: true
        })
        common.showToast(err?.e)
        this.selectComponent('#pulldown')?.loadingStatus(-1)
      },
    })
  },

  handleLoadMore() {
    this.getList()
  },

  // 1待支付  2支付中  3 支付完成  4交易关闭
  getstatusclass(status){
    switch (status) {
      case 1:
        return 'pending'
      case 2:
      case 3:
      case 4:
        return 'paid'
    }
  },

  onBackTap() {
    wx.navigateBack();
  },
  onMoreTap() {
    // 处理更多按钮点击
  },
  onPayTap() {
    // 处理去支付按钮点击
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
    this.handleRefresh()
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
