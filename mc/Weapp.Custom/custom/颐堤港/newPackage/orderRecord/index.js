const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      page: {
        pageIndex: 1,
        pageSize: 10,
      },
      orderList: [],
      totalCount: 0,
    },
    showAgreeModal (e) {
      const {userTypeName,agreementManager} = e.currentTarget.dataset.item
      this.setData({
        show: true,
        agreementManager: agreementManager,
        agreeTitle: '月租车协议',
      })
    },
    closeHandler () {
      this.setData({
        show: false,
      })
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this._getRecord()
    },
    onReachBottom () {
      const totalCount = this.data.totalCount
      const orderList = this.data.orderList
      if (orderList.length >= totalCount) {
        return
      } else {
        this.data.page.pageIndex++
        this._getRecord()
      }
    },
    goDetail (e) {
      const id = e.currentTarget.dataset.id
      const url = `${this.domain}a/custom/${getApp().globalData.mallId}/ydg/orderDetail?id=${id}`
      common.goRoutePage(url)
    },
    gotoApplyRecord () {
      const url = `${this.domain}a/invoicecenter/${getApp().globalData.mallId}/Invoice/List`
      common.goRoutePage(url)
    },
    gotoOrderRecord () {
      const url = `${this.domain}a/custom/${getApp().globalData.mallId}/ydg/applyInvoince`
      common.goRoutePage(url)
    },
    _getRecord () {
      const params = {
        page: this.data.page,
        // userId: common.getUid(),
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${this.domain}api/customv3/YiDiGang/orderList`, params, {
        successCallback: res => {
          console.log('订单记录', res)
          const list = res.d.data.data
          let orderList = this.data.orderList
          const totalCount = res.d.data.totalCount
          orderList = [...orderList, ...list]
          if (list) {
            for (const item of orderList) {
              if (item.createTime.includes('-')) {
                item.createTime = common.dateFormat(item.createTime.replace(/\-/g, '/'), 'yyyy.MM.dd')
                item.invalidTime = common.dateFormat(item.invalidTime.replace(/\-/g, '/'), 'yyyy.MM.dd')
                item.effectTime = common.dateFormat(item.effectTime.replace(/\-/g, '/'), 'yyyy.MM.dd')
              } else {
                item.createTime = common.dateFormat(item.createTime.replace(/\./g, '/'), 'yyyy.MM.dd')
                item.invalidTime = common.dateFormat(item.invalidTime.replace(/\./g, '/'), 'yyyy.MM.dd')
                item.effectTime = common.dateFormat(item.effectTime.replace(/\./g, '/'), 'yyyy.MM.dd')
              }
            }
            this.setData({
              totalCount,
              orderList,
            })
          }
        },
      })
    },
    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},
  })
)
