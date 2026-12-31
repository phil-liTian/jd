import { getPageUrl } from '../../../extra/extraUtils/extraUtils'
import master from '../../../utils/app/master'
import common from '../../../utils/common'
import { getOrderDetail } from './common'
import { openCabinet, returnUmbrella,cancelLeaseOrder } from '../apis/index'

Page(master.build({
  data: {
    title: '服务',
    isShowPay: false,
    infoList: [
      { label: '订单号', key: 'orderNo' },
      { label: '订单开始时间', key: 'startTime' },
      { label: '订单结束时间', key: 'endTime' },
      { label: '租赁时长', key: 'useMinutesStr'},
      { label: '费用', key: 'ufOrderAmount', unit: '元' },
      { label: '租借地址', key: 'leaseAddress'},
      { label: '归还地址', key: 'remandAddress' },
    ],
    ...getPageUrl([
      {
        pre: 'custom',
        next: 'hardwareLease/orderConfirm?id=',
        name: 'orderConfirm',
      },
      {
        pre: 'custom',
        next: 'hardwareLease/itemList',
        name: 'itemList',
      },
    ]),
  },
  async onShow () {
    this.setData({
      detail: await getOrderDetail(this.options.id),
    })
  },
  closePal () {
    this.setData({
      isShowPay: false,
    })
  },
  orderHandler () {
    this.setData({
      isShowPay: true,
    })
    this.selectComponent('#popPay')?.accquireOrderInfo(this.data.detail.ufPayOrderID)
  },
  openKey () {
    const { deviceNo, orderNo, deviceType } = this.data.detail
    const api = deviceType === 2 ? returnUmbrella : openCabinet

    api({
      ...{
        deviceNo,
        orderNo,
      },
      ...(
        deviceType === 2 ? {} : {
          openType: 2,
        }
      ),
    }).then(res => {
      if (res.bizCode !== 1) {
        return
      }
      common.showToast('已开锁')

      this.setDetail()

    })
  },
  async setDetail () {
    this.setData({
      hiddenKeyButton: true,
      detail: await getOrderDetail(this.options.id),

    })
  },
  cancelOrder () {
    const { orderNo } = this.data.detail
    cancelLeaseOrder({
      orderNo,
    }).then(res => {
      if (res.bizCode !== 1) {
        return
      }
      common.showToast('取消成功')
      this.setDetail()
    })
  },
  goPay () {
    const { domain, mallId } = getApp().globalData
    const { ufPayOrderID, payOrderID, orderStatus, orderNo } = this.data.detail
    /*  */
    if (orderStatus === 7 || orderStatus === 14 || orderStatus === 4) {
      common.goRoutePage(`${this.data.orderConfirmUrl}${orderNo}`)
    } else {
      const url = `${domain}a/pay/${mallId}/Pay/PayOrder?id=${orderStatus === 3 ? payOrderID : ufPayOrderID}`
      common.goRoutePage(url)
    }
    
  },
}))

