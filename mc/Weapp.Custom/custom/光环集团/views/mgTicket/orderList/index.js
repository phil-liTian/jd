import master from '../../../utils/app/master'
import common from '../../../utils/common'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
import {getOrderList, getOrder,refundOrder} from '../apis/index'

Page(master.build({
  behaviors: [paginationBehaviors],
  data: {
    currentType: null,
    panelType: '',
    showPopup: false,

  },
  changeType ({currentTarget: {dataset: {type}}}) {
    this.setData({
      currentType: type,
    })
    this.init()
  },
  init () {
    this.data.pageIndex = 1
    this.data.list = []
    this.getList()
  },
  closeHandler () {
    this.setData({
      showPopup: false,
    })
  },
  async cancelHandler () {
    const {currentItem} = this.data
    const detailRes = await getOrder({
      orderNo: currentItem.orderNo,
    })
    const detail = detailRes.d.data
    refundOrder({
      orderNo: detail.orderNo,
      quantity: detail.quantity,
      eticketNo: detail.consumeVoucherList.map(n => n.eticketNo).join(','),
    }).then(res => {
      if(res.d.bizCode !== 1){
        return
      }
      this.closeHandler()
      this.init()
      common.showToast('取消成功')
    })
  },
  showPopup ({currentTarget: {dataset: {type, item}}}) {
    if (type === 'detail') {
      getOrder({
        orderNo: item.orderNo,
      }).then(res => {
        if(res.d.bizCode !== 1) {
          return
        }
        this.setData({
          currentItem: res.d.data,
        })

      })
    }else {
      this.setData({
        currentItem: item,
      })
    }
    this.setData({
      panelType: type,
      showPopup: true,
    })
  },
  onLoad () {
    this.setData({
      currentType: this.options.type? + this.options.type : 1,
    })
    console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', this.data.currentType,+this.options.type)
    this.getList()

  },
  async getListApi (params) {
    const {currentType} = this.data
    const res = await getOrderList({
      ...params,
      isCurrentDate: currentType,
    })
    return res.d.data?.list || []
  },
  getQrcode () {
    const {domain} = getApp().globalData
    const qrCodeImage = `${domain}a/custom/Common/QrCode?qr=${this.data.currentItem?.code}`
    this.setData({
      qrCodeImage,
    })
  },
}))
