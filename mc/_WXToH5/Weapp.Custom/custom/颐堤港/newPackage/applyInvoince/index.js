// views/activity/record/result.js
const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
const api = require('../../utils/config/api.js')
const app = getApp()
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      page: {
        pageIndex: 1,
        pageSize: 30,
      },
      orderList: [],
      totalCount: 0,
      isAll: false,
      totalMoney: 0,
    },
    onReachBottom() {
      const totalCount = this.data.totalCount
      const orderList = this.data.orderList
      if (orderList.length >= totalCount) {
        return
      } else {
        this.data.page.pageIndex++
        this._getRecord()
      }
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this._getRecord()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {
      this.toast = this.selectComponent('#toast')
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},
    _getRecord() {
      const params = {
        page: this.data.page,
        // userId: common.getUid(),
        MallID: getApp().globalData.mallId,
        isInvoiceList: true,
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
                item.effectTime = common.dateFormat(item.effectTime.replace(/\-/g, '/'), 'yyyy.MM.dd')
                item.invalidTime = common.dateFormat(item.invalidTime.replace(/\-/g, '/'), 'yyyy.MM.dd')
                item.createTime = common.dateFormat(item.createTime.replace(/\-/g, '/'), 'yyyy.MM.dd')
              } else {
                item.effectTime = common.dateFormat(item.effectTime.replace(/\./g, '/'), 'yyyy.MM.dd')
                item.invalidTime = common.dateFormat(item.invalidTime.replace(/\./g, '/'), 'yyyy.MM.dd')
                item.createTime = common.dateFormat(item.createTime.replace(/\./g, '/'), 'yyyy.MM.dd')
              }
              item.selected = false
            }
            this.setData({
              totalCount,
              orderList,
            })
          }
        },
      })
    },
    selClick(e) {
      console.log(e)
      const selected = e.currentTarget.dataset.selected
      const index = e.currentTarget.dataset.index

      let orderList = this.data.orderList
      orderList[index].selected = !selected
      this.setData({
        orderList: this.data.orderList,
      })
      this._selAll()
      this._calculateAmount()
    },
    _chooseAll() {
      const isAll = this.data.isAll
      const orderList = this.data.orderList
      for (const item of orderList) {
        item.selected = !isAll
      }
      this.setData({
        isAll: !isAll,
        orderList: this.data.orderList,
      })
      this._calculateAmount()
    },
    _selAll() {
      const orderList = this.data.orderList
      const isAll = orderList.every(ele => ele.selected)
      this.setData({
        isAll,
      })
    },
    _calculateAmount() {
      const orderList = this.data.orderList
      const selList = orderList.filter(ele => ele.selected)
      let totalMoney = 0
      for (let i = 0; i < selList.length; i++) {
        totalMoney += selList[i].totalAmount
      }
      this.setData({
        totalMoney: totalMoney.toFixed(2),
      })
    },
    _getIds() {
      const orderList = this.data.orderList
      const selList = orderList.filter(ele => ele.selected)
      const ids = []
      for (const item of selList) {
        ids.push(item.id)
      }
      return ids
    },
    bindApply() {
      const totalMoney = parseFloat(this.data.totalMoney)
      console.log('totalMoney', totalMoney)
      console.log('type', typeof totalMoney)

      if (!totalMoney) {
        return
      }
      const orderIds = this._getIds()
      const params = {
        MallID: getApp().globalData.mallId,
        orderIds,
        returnUrl: ``,
      }
      common.invokeAPI(`${this.domain}api/customv3/YiDiGang/invoicing`, params, {
        successCallback: res => {
          if (res.d.data) {
            const orderno = res.d.data.invoiceOrderNo
            const url = `${this.domain}a/invoicecenter/${getApp().globalData.mallId}/invoice/apply?orderno=${orderno}`
            common.goRoutePage(url)
          } else {
            this.toast.showToast(res.d.msg)
          }
        },
      })
    },
    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {
      //clearInterval(this.data.setTimeInterval);
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {
      //clearInterval(this.data.setTimeInterval);
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},
  }),
)
