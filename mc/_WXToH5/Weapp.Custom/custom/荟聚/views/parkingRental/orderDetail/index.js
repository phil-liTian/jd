import master from '../../../utils/app/master'
import common from '../../../utils/common'
import {getOrderDetail,cancelOrder,refundOrder, getConfig, orderRenewalFee, invoicing, getMenuInfoConfig} from '../apis/index'
import { getPageUrl } from '../../../extra/extraUtils/extraUtils'
Page(master.build({
  data: {
    ...getPageUrl([
      { pre: 'custom', next: 'parkingRentalResult?id=', name: 'result' },
    ]),
    infoList: [
      {
        label: '月租时长',
        key: 'day',
        unit: '天',
      }, {
        label: '月租开始时间',
        key: 'startDate',
      },{
        label: '月租结束时间',
        key: 'endDate',
      },{
        label: '支付金额',
        key: 'payAmount',
        unit: '元',
      },{
        label: '订单号',
        key: 'orderNo',
      },{
        label: '订单创建时间',
        key: 'createTime',
      },
    ],
  },
  async onLoad () {
    this.setData({
      form: this.options.form,
    })
    await this.getConfig()
    this.getDetail()
  },
  getConfig () {
    return getConfig().then(res => {
      if (res.bizCode !== 1) {
        return
      }
      const config = res.data
      this.data.config = config
      this.setData({
        config,
      })
    })
  },
  getDetail () {
    getOrderDetail({
      id: this.options.id,
    }).then(res => {
      if(res.bizCode !== 1){
        return
      }
      const { config } = this.data
      const n = res.data
      const startDate = new Date(n?.startDate?.replace(/-/g, '/'))
      const endDate = new Date(n?.endDate?.replace(/-/g, '/'))
      const reOrderStartDate = new Date(+endDate + 24 * 60 * 60 * 1000)
      const reOrderEndDate = new Date(+reOrderStartDate + (config.day - 1) * 24 * 60 * 60 * 1000)
      this.setData({
        detail:{
          ...n,
          plateNo1: n.plateNo?.substring(0,2),
          plateNo2: n.plateNo?.substring(2),
          startDate: common.dateFormat(startDate, 'yyyy年MM月dd日'),
          endDate: common.dateFormat(endDate, 'yyyy年MM月dd日'),
          reOrderStartDateStr: common.dateFormat(reOrderStartDate, 'yyyy年MM月dd日'),
          reOrderEndDateStr: common.dateFormat(reOrderEndDate, 'yyyy年MM月dd日'),
          reOrderStartDate,
          reOrderEndDate,
        },
      })
      
      // 调用独立的 getMenuInfo 方法
      this.getMenuInfo(res.data.ruleID)
    })
  },
  getMenuInfo (ruleID) {
    getMenuInfoConfig({
      ruleID,
    }).then(menuInfoRes => {
      // 处理 getMenuInfoConfig 的响应
      if(menuInfoRes.bizCode === 1) {
        // 直接设置 menuInfoRes.data，不需要额外处理
        this.setData({
          menuInfo: menuInfoRes.data,
        })
      }
    })
  },
  async cancelOrder () {
    this.setData({
      isShowConfirm: true,
      confirmContent: '确定取消订单？',
    })
    try{
      await this.selectComponent('#mcConfirm')?.data.promise
    }catch (e) {
      return
    }
    cancelOrder({
      id: this.options.id,
    }).then(res => {
      if (res.bizCode !== 1) {
        return
      }
      this.getDetail()
      setTimeout(() => {
        common.showToast('取消成功')
      }, 500)
    })
  },
  async refundOrder () {
    this.setData({
      isShowConfirm: true,
      confirmContent: '确定退款并取消订单？',
    })
    try{
      await this.selectComponent('#mcConfirm')?.data.promise
    }catch (e) {
      return
    }
    refundOrder({
      id: this.options.id,
    }).then(res => {
      if (res.bizCode !== 1) {
        return
      }
      this.getDetail()
      setTimeout(() => {
        common.showToast('退款成功')
      }, 500)
    })
  },
  closePal () { 
    this.setData({
      isShowPay: false,
    })
  },
  payHandler () {
    this.selectComponent('#popPay')?.accquireOrderInfo(this.data.detail.payOrderID)
    this.setData({
      isShowPay: true,
    })
  },
  goInvoice () { 
    invoicing({
      orderIds: [this.options.id],
    }).then(res => { 
      if (res.bizCode !== 1) { 
        return
      }
      // const orderno = res.d.data.invoiceOrderNo
      // const { mallId, domain} = getApp().globalData
      // const url = `${domain}a/invoicecenter/${mallId}/invoice/apply?orderno=${orderno}`
      common.goRoutePage(res.data.returnUrl)
    })
   
  },
  closeHandler () {
    this.setData({
      showRenewPopup: false,
    })
  },
  renewOrder () { 
    this.setData({
      showRenewPopup: true,
    })
  },
  orderRenewalFee () { 
    orderRenewalFee({
      plateNo: this.data.detail.plateNo,
      callbackUrl: this.data.resultUrl,
    }).then(res => { 
      if (res.bizCode === 1) { 
        this.selectComponent('#popPay')?.accquireOrderInfo(res.data.payOrderID)
        this.setData({
          isShowPay: true,
        })
      }
    })
  },
}))
