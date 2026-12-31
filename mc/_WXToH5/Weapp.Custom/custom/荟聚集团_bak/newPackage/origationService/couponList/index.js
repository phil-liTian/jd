const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')

Page(
  master.build({
    data: {
      statusList: [
        {
          name: '全部',
        },
        {
          name: '未使用',
          type: 3,
        },
        {
          name: '已使用',
          type: 1,
        },
        {
          name: '退款',
          type: 5,
        },
      ],
      statusIndex: 0,
      orderId: '',
      counponList: [],
      originList: [],
      orderNo: '',
    },
    /**
      券状态
      1 已使用
      2已过期
      3.未使用
      4.转赠
      5.领取撤销 券作废
      6 废弃
    **/

    onLoad(options) {
      const orderId = options?.orderId
      const orderNo = options?.orderNo
      this.setData({
        orderId,
        orderNo,
      })
      this._queryCoupons()
    },
    _queryCoupons() {
      const id = this.data.orderId
      const params = {
        MallID: getApp().globalData.mallId,
        id,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/HJ/orderCoupons`, params, {
        successCallback: res => {
          this.setData({
            counponList: res.d.data,
            originList: res.d.data,
          })
        },
      })
    },
    goAapplyQuit() {
      const { originList } = this.data
      const len1 = originList.filter(ele => ele.couponStatus === 3).length
      const len2 = originList.filter(ele => ele.couponStatus === 2).length
      const len = len1 + len2
      const orderId = this.data.orderId
      const orderNo = this.data.orderNo
      if (len === 0) {
        common.showToast('没有可退款的券')
        return
      }
      const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/wxhj/applyQuit?orderId=${orderId}&len=${len}&orderNo=${orderNo}`
      common.goRoutePage(url)
    },

    bindStatus(e) {
      const { index, type } = e.currentTarget.dataset
      const { originList } = this.data
      let list = originList.filter(ele => ele.couponStatus === type)
      if (index === 0) {
        list = originList
      }
      this.setData({
        statusIndex: index,
        counponList: list,
      })
    },
  }),
)
