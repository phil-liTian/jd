import master from '../../../utils/app/master'
import common from '../../../utils/common'
import { getPageUrl } from '../../../extra/extraUtils/extraUtils'
import { getConfig, createOrder, reCreateOrder, checkMonthCarAuth, saveMonthCarAuth } from '../apis/index'

const AUTH_MALL_IDS = [12799, 10232, 12720, 10228]
Page(master.build({
  data: {
    ...getPageUrl([
      { pre: 'custom', next: 'parkingRentalOrderList', name: 'orderList' },
      { pre: 'custom', next: 'parkingRentalResult?id=', name: 'result' },
      {pre: 'custom', next: 'parkingRentalOrderDetail?id=', name: 'orderDetail'},
    ]),
    start: common.dateFormat(new Date(Date.now() + (24 * 60 * 60 * 1000)), 'yyyy-MM-dd'),
    end: common.dateFormat(new Date(Date.now() + (3 * 30 * 24 * 60 * 60 * 1000)), 'yyyy-MM-dd'),
    selectedIndex: 0,
    plateNo: '',
    isIphoneX: getApp().globalData.isIphoneX || false,
    isShowPay: false,
  },
  onLoad () {
    if (!common.isLogin()) {
      const { domain, mallId } = getApp().globalData
      const url = `${domain}a/custom/${mallId}/parkingRentalIndex`
      common.goRoutePage(url)
      return
    }

    this.getConfig()
    this.checkAuth()
  },
  checkAuth () {
    const { mallId } = getApp().globalData
    if (!AUTH_MALL_IDS.includes(Number(mallId))) return
    checkMonthCarAuth({ MallID: mallId }).then(res => {
      // 用户已手动操作过，不覆盖
      if (this._userInteracted) return
      if (res.bizCode === 1 && res.data) {
        this.setData({ agreePact: true })
      }
    })
  },
  plateNoChange (e) {
    this.setData({
      plateNo: e.detail.plateNo,
    })
  },
  getConfig () {
    getConfig().then(res => {
      if (res.bizCode !== 1) {
        return
      }
      const config = res.data
      this.data.config = config
      this.setData({
        config,
      })
      this.setDate(this.data.start)
      this.bindDateChange({ detail: { value: this.data.start } })
    })
  },
  bindDateChange ({ detail: { value } }) {
    this.setData({
      form: {
        ...this.setDate(value),
      },
    })
  },
  setDate (date) {
    const start = date ? new Date(date.replace(/-/g, '/')).getTime() : Date.now()
    const { config } = this.data
    const nextMonth = start + ((config.day - 1) * 24 * 60 * 60 * 1000)
    return {
      startDate: common.dateFormat(new Date(start), 'yyyy年MM月dd日'),
      endDate: common.dateFormat(new Date(nextMonth), 'yyyy年MM月dd日'),
    }
  },
  changeCheckbox () {
    this._userInteracted = true
    const next = !this.data.agreePact
    this.setData({ agreePact: next })
    const { mallId } = getApp().globalData
    if (next && AUTH_MALL_IDS.includes(Number(mallId))) {
      saveMonthCarAuth({ MallID: mallId })
    }
  },
  closePop () {
    this._userInteracted = true
    this.setData({
      agreePact: false,
      isShowCheckPack: false,
    })
  },
  confirmPop () {
    this._userInteracted = true
    this.setData({
      agreePact: true,
      isShowCheckPack: false,
    })
    const { mallId } = getApp().globalData
    if (AUTH_MALL_IDS.includes(Number(mallId))) {
      saveMonthCarAuth({ MallID: mallId })
    }
  },
  closeHandler () {
    this.setData({
      isShowCheckPack: false,
      desc: '',
      modalType: '',
    })
  },
  closeErrorPopup () { 
    this.setData({
      showErrorPopup: false,
    })
  },
  viewDesc ({ currentTarget: { dataset: { index } } }) {
    const { config } = this.data
    this.setData({
      isShowCheckPack: true,
      desc: config.menuList[index].des,
      modalType: 'desc',
    })
  },
  viewProtocol () {
    if (!this.data.agreePact) {
      this.setData({
        isShowCheckPack: true,
      })
    } else {
      this.setData({
        agreePact: false,
      })
    }

  },
  getDate (date) {
    console.log(date)
    return new Date(date?.replace('日', '')?.replace(/-|年|月|日/g, '/'))
  },
  goOrder ({ currentTarget: { dataset: { type} } }) {
    if (!this.data.agreePact) {
      this.setData({
        isShowCheckPack: true,
      })
      return
    }
    const { config, selectedIndex, form: { startDate, endDate }, plateNo, resultUrl } = this.data
    const menu = config.menuList[selectedIndex]
    if (!plateNo) {
      common.showToast('请输入车牌号')
      return
    }
    const api = type === '2' ? reCreateOrder : createOrder
    api({
      plateNo,
      menuTitle: menu.title,
      startDate: common.dateFormat(new Date(this.getDate(startDate)), 'yyyy-MM-dd 00:00:00'),
      endDate: common.dateFormat(new Date(this.getDate(endDate)), 'yyyy-MM-dd 00:00:00'),
      callbackUrl: resultUrl,
    }).then(res => {
      if (res.bizCode !== 1) {
        return
      }
      this.selectComponent('#popPay')?.accquireOrderInfo(res.data.payOrderID)

      this.setData({
        isShowPay: true,
      })
    }).catch(res => { 
      if (res.bizCode === 10003 || res.bizCode === 10002) {
        this.setData({
          errorCode: res.bizCode,
          showErrorPopup: true,
          errorMsg: res.msg,
        })
      } else { 
        common.showToast(res.msg)
      }
    })
  },
  closePal () { 
    this.setData({
      isShowPay: false,
    })
  },
  selectedSetMenu ({ currentTarget: { dataset: { index } } }) {
    this.setData({
      selectedIndex: index,
    })
  },
}))

