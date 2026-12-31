var util = require('../utils/util.js')
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const {applyInvoice} = require('../../../extra/apis/custom')

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    pid: -1,// 车场id
    headTitle: '开票记录',
    navigationBarHeight: 64 + 40 + 49, // (getApp().globalData.statusBarHeight + 49+40), 
    windowHeight: '',
    pageIndex: 1,
    pageSize: 10,
    hasData: false, // 是否有数据
    loadData: true, // 是否加载数据，如果已到达尾部，不需要再加载
    loading: false, // 加载状态
    loadText: '加载中',
    showLoadText: true, 
    orderList: [], // 订单列表数据
    isNormal: false,
    invoiceType: 0,
    shareData: {
      ShareTitle: '开票记录',
    },
    menuBottom: 'bottom:49px;',  
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    var self = this
    self.setData({
      mallID: getApp().globalData.mallId,
      pid: options.pid || 0,
    })
  },
  // 查询列表
  getList: function () {
    let self = this
    if (!self.data.loadData) {
      return
    }
    var postData = {
      MallID: getApp().globalData.mallId,
      pageIndex: self.data.pageIndex,
      pageSize: self.data.pageSize,
      UUID: common.getLigthUID(),
    }

    self.setData({
      loading: true,
    })
    const {domain} = getApp().globalData

    util.invokeAPI_Util(`${domain}api/customv2/Park/QHKXParkOrderList`, postData).then(res => {

      self.setData({
        loading: false,
      })
      
      let result = res.d 

      var _pageIndex = self.data.pageIndex
      // 没有数据
      if (result == null || result.length == 0) {
        self.setData({
          isNormal: true,
          loadData: false,
          loadText: '以上为全部',
          showLoadText: false,
        })
      } else {

        var list = self.data.orderList.concat(result?.map(n => ({
          ...n,
          needPayAmount: parseFloat(Number(n.needPayAmount / 100).toFixed(2)),
        })))
        if (result.length < self.data.pageSize) {
          self.setData({
            isNormal: true,
            hasData: true,
            orderList: list,
            loadData: false,
            loadText: '以上为全部',
          })
        } else {
          self.setData({
            isNormal: true,
            hasData: true,
            orderList: list,
            pageIndex: ++_pageIndex,
          })
        }
      }
    }).catch(() => {
      wx.showToast({
        icon: 'none',
        title: '加载失败',
      })
      self.setData({
        loading: false,
      })
    })
  },
  getMore: function () {
    if (!this.data.loading) {
      this.getList()
    }
  },
  // 重置变量
  reset: function () {

  },
  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {
   
  },

  getTabBarDomInfo (e){
    this.setData({
      menuBottom: `bottom:${e.detail.bottom}px`,
    })
  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {

    this.getList()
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
    this.getMore()
  },

  /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function () {
    let shareUrl = this.shareUrl
    return {
      path: shareUrl,
    }
  },
  onShareTimeline: function () {
    return {
      title: this.data.shareData.ShareTitle,
    }
  },
  goItemInvoice (e) {
    const {item} = e.currentTarget.dataset
    applyInvoice({
      orderID: item.orderID,
      uuid: common.getLigthUID(),
    }).then(res => {
      if(res.d){
        wx.navigateToMiniProgram({
          appId: 'wxea931528b8ea6e84',
          path: `/user/parkingBill/details?tourist=1&thirdBillCode=${res.d}`,
          fail: function (res) {
            console.log('跳转小程序失败！')
            console.log(res)
          },
          success: function () {
            console.log('跳转小程序成功！')
          },
        })
      }
    })
  },
}))
