
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

const app = getApp()

Page(master.build({
  data: {
    orderlist: null,
    pageIndex: 1,
    pageSize: 10,
    windowHeight: getApp().globalData.windowHeight,
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {

  },

  // 查询订单列表
  GetOrderList () {
    let pageIndex = this.data.pageIndex
    let orderlist = this.data.orderlist || []
    let postData = {
      MallID: getApp().globalData.mallId,
      pageIndex: pageIndex,
      pageSize: this.data.pageSize,
    }
    wx.showLoading({
      title: '加载中...',
    })
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/GetStoredCardOrderList`, postData, {
      successCallback: res => {
        if (res.d.bizCode == 1) {
          wx.hideLoading()
          let result = res.d.data.data
          if (!common.isNullOrEmpty(result) && result.length > 0) {
            result.map((item) => {
              if (item.cardType == 0) {
                // 星河主卡充值类型时指定主卡图
                item.cardImage = 'https://i1.mallcoo.cn/sp_mall/7fk0a1ca-8a7b-4782-ab07-87acd635e180.png'
              } else {
                item.cardImage = common.formatImgUrl(item.cardDetailImage, 670, 375, 1, 100, '_raw')
              }
              item.url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/orderdetail?id=${item.ID}`
              if (item.orderStatus == 0) {
                item.StatusName = '待支付'
              } else if (item.orderStatus == 1) {
                item.StatusName = '已取消'
              } else if (item.orderStatus == 2) {
                item.StatusName = '缴费失败'
              } else if (item.orderStatus == 3) {
                item.StatusName = item.cardType == 0 ? '充值成功' : '购卡成功'
              } else if (item.orderStatus == 4) {
                item.StatusName = item.cardType == 0 ? '充值失败' : '购卡失败'
              } else {
                item.StatusName = '退款成功'
              }
            })
            pageIndex += 1

            orderlist = orderlist.concat(result)
          }
          this.setData({
            orderlist,
            pageIndex,
          })
        }
      },
    })
  },

  //开发票
  oinvoice (e) {
    let id = e.currentTarget.dataset.id
    let invoicestatus = e.currentTarget.dataset.invoicestatus
    let invoiceno = e.currentTarget.dataset.invoiceno
    this.getinvoicing(id, () => {
      invoicestatus = common.isNullOrEmpty(invoicestatus) ? 0 : invoicestatus
      switch (invoicestatus) {
        case 0:
        case 1:
        case -1:
        case -3:
        case -4:
          //预下单超时 || 预下单成功 || 开票失败 ||申请失败 
          //如果有returnUrl说明已产生发票信息 出开票组件弹框
          if (this.data.returndata?.returnUrl) {
            common.goRoutePage(this.data.returndata.returnUrl)
          } else {
            //跳转标准的开发票页
            let url = `${this.domain}a/invoicecenter/${getApp().globalData.mallId}/invoice/apply?orderno=${invoiceno}`
            common.goRoutePage(url)
          }
          break
        case 2:
        case 3:
          //开票中||开票成功,跳转标准发票详情
          common.goRoutePage(
            `${this.domain}a/invoicecenter/${getApp().globalData.mallId}/invoice/detail?orderno=${invoiceno}`
          )
          break
      }
    })

  },

  //获取returnUrl
  getinvoicing (num, callback) {
    let postData = {
      MallID: `${getApp().globalData.mallId}`,
      orderIds: [num],
    }
    let url = `${getApp().globalData.domain}api/customv3/XingHe/invoicing`
    common.invokeAPI(url, postData, {
      successCallback: (res) => {
        let result = res.d.data
        if (!common.isNullOrEmpty(result)) {
          this.setData({
            returndata: result,
          })
        }
        callback && callback()
      }
    })
  },

  handleRefresh () {
    this.setData({
      orderlist: null,
      pageIndex: 1,
    })
    this.GetOrderList()
  },

  // 加载更多
  handleLoadMore () {
    this.GetOrderList()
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
    this.setData({
      orderlist: null,
      pageIndex: 1,
    })
    this.GetOrderList()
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
    let shareUrl = this.shareUrl;
    return {
      path: shareUrl
    }
  },
  onShareTimeline: function () {
    return {
      title: '我的订单',
    }
  },

}))

