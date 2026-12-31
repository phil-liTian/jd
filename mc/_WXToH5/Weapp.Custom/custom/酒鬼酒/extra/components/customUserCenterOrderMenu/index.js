// @ts-ignore
import common from '../../../utils/common.js'
import { getOrderStatistics } from '../../apis/order'
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    componentData: {
      type: Object,
      observer: 'dataChange',
    },
  },
  /**
   * 组件的初始数据
   */
  data: {
    list: [],
    orderStatistics: {},
  },
  ready() {
    if (common.isLogin()) {
      this.getOrderStatistics()
    }
  },
  /**
   * 组件的方法列表
   */
  methods: {
    goAllOrders() {
      const { domain, mallId } = getApp().globalData
      common.goRoutePage(`${domain}a/shopping/${mallId}/order/list`)
    },
    getOrderStatistics() {
      const { mallId } = getApp().globalData
      getOrderStatistics({ mallId }).then(res => {
        if (res.d) {
          this.setData({
            orderStatistics: res.d,
          })
        }
      })
    },
    //跳转页面
    gotoPage(e) {
      const url = e.currentTarget.dataset.url
      common.goRoutePage(url)
    },
    dataChange(val) {
      var _a
      if (!val) {
        return
      }
      const list =
        (_a = val.MenuItemList) === null || _a === void 0
          ? void 0
          : _a.map(n => {
              if (n.Name === '待付款') {
                // n.icon = 'ywj-pay'
                n.orderStatisticsKey = 'UnPay'
              }
              if (n.Name === '待发货') {
                // n.icon = 'ywj-delivery'
                n.orderStatisticsKey = 'UnSend'
              }
              if (n.Name === '待收货') {
                // n.icon = 'ywj-distribution'
                n.orderStatisticsKey = 'UnReceipt'
              }
              if (n.Name === '已完成') {
                // n.icon = 'ywj-finish'
              }
              if (n.Name === '已存储') {
                // n.icon = 'ywj-chucun'
                n.orderStatisticsKey = 'Deposit'
              }
              if (n.Name === '售后') {
                n.orderStatisticsKey = 'SaleAfter'
                // n.Photo = 'https://i1.mallcoo.cn/sp_mall/7b627a0a-b9af-422f-940f-792f5910f52a.png'
              }
              return n
            })
      this.setData({
        list,
      })
    },
  },
})
