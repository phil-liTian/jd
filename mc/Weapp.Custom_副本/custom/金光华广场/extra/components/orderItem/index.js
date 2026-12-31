const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
import {debounce} from '../../extraUtils/extraUtils.js'

Component({
  properties: {
    item: {
      type: Object,
    },
  },
  data: {
    isShowCancelModal: false,
    orderID: '',
    userId: '',
    _isShow: false,
    curOderNo: '',
  },
  ready () {
    const {jifen} = getApp().globalData
    this.setData({
      jifen,
    })
  },
  methods: {
    closeModal () {
      this.setData({
        _isShow: false,
      })
      this.triggerEvent('refreshList')
    },
    checkProgress: debounce(function (e) {
      const {orderid, orderno} = e.currentTarget.dataset
      const params = {
        MallID: getApp().globalData.mallId,
        orderID: orderid,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/JGH/StoreSaleQuery`, params, {
        successCallback: res => {
          if (res.d.data) {
            this.setData({
              curOderNo: orderno,
              _isShow: true,
            })
          } else {
            common.showToast(res.d.msg || '查询失败')
          }
        },
      })

    }, 500),
    buyAgain (e) {
      const {cardactivityno} = e.currentTarget.dataset
      const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/jghgc/cardDetail?cardActivityNo=${cardactivityno}`
      common.goRoutePage(url)
    },
    cancelClick (e) {
      const {orderid, userid} = e.currentTarget.dataset
      this.setData({
        isShowCancelModal: true,
        orderID: orderid,
        userId: userid,
      })
    },
    confirmCancelOrder () {
      const {orderID, userId} = this.data
      const params = {orderID, userId}
      this.triggerEvent('confirmClick', params)
    },
    _pay (e) {
      const {payorderid} = e.currentTarget.dataset
      this.triggerEvent('clickPay', payorderid)
    },
  },
})
