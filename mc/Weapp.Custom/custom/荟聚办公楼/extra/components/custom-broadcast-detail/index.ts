import common from '../common'
import { getServiceRegisterConfig } from '../../../extra/apis/lost/index'
import { getBroadcastRegistrationRecord, cancelBroadcast } from '../../../extra/apis/broadcast/index'
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    orderId: {
      type: String,
      value: '',
      observer: 'getBroadcastRegistrationRecord'
    },
  },
  lifetimes: {
    detached() {},
    created() {
      this.getServiceRegisterConfig()
    },
  },
  /**
   * 组件的初始数据
   */
  data: {
    orderDetail: [
      {
        key: '订单号',
        value: 'YJHJ202301920999A',
        labelClass: '',
        valueClass: '',
      },
      {
        key: '下单时间',
        value: '2022-02-21 22:09:08',
        labelClass: '',
        valueClass: '',
      },
    ],
    orderInfo: {},
    serviceInfo: {},
    showPopup: false,
    editOrderStatus: null,
    RecruitmentOrderNo: '',
  },
  /**
   * 组件的方法列表
   */
  methods: {
    ...common.methods,
    cardClick(e) {
      this.triggerEvent('cardClick')
      this.tapProxy(e)
    },
    async getBroadcastRegistrationRecord(id) {
      const data = {
        ID: id
      }
      const res:any = await getBroadcastRegistrationRecord(data)
      this.setData({
        orderInfo: res?.data || {}
      })
    },
    async getServiceRegisterConfig() {
      const res:any = await getServiceRegisterConfig({ Type: 3 })
      this.setData({
        serviceInfo: res?.data||{},
      })
    },
    showPopup() {
      this.setData({
        showPopup: true,
      })
    },
    closePopup() {
      this.setData({
        showPopup: false,
      })
    },
    async cancelBroadcast() {
      this.closePopup()
      const data = {
        ID: this.data.orderInfo.ID
      }
      await cancelBroadcast(data)
      wx.showToast({
        title: '取消成功',
        icon: 'success',
        duration: 1500,
        success: () => {
          setTimeout(() => {
            this.getBroadcastRegistrationRecord(data.ID)
          }, 1500)
        }
      })
    },
  },
})
