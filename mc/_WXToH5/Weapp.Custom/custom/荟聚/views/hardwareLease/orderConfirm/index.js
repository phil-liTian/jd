import master from '../../../utils/app/master'
import common from '../../../utils/common'
import { getMallCardInfo } from '../../../extra/apis/user/index'
import { leaseItem, payAmountByOrderNo, preUsageFee } from '../apis/index'
import { doubleMemberUrl, setLevelList, upLevel, getItemDetail, setServiceAmountConfigs } from '../detail/config'
import { getOrderDetail } from '../orderDetail/common'
import { getPageUrl } from '../../../extra/extraUtils/extraUtils'

Page(master.build({
  setLevelList (level) {
    setLevelList.call(this, level, true)
  },
  upLevel,
  getItemDetail,
  data: {
    cardInfo: {
      Bonus: 0,
    },
    loading: true,
    amount: 1,
    usePoints: 0,
    usePointsForm: 0,
    discountPrice: 0,
    discountPriceForm: 0,
    title: '服务',
    cardLevel: 0,
    showDiscountPanel: false,
    detail: {},
    useDiscountList: ['使用', '不使用'],
    isUseDiscount: 0,
    needPayAmount: 0,
    ...getPageUrl([
      {
        pre: 'custom',
        next: 'hardwareLease/orderResult?id=',
        name: 'orderResult',
      },
    ]),
    ...(function () {
      const { jifen } = getApp().globalData
      return {
        levelList: [],
        jifen,
      }
    }()),
  },
  setMaxDiscount () {
    const { detail: { deductionAmount, deductionBonus }, needPayAmount, usePoints } = this.data
    const { Bonus } = this.data.cardInfo
    const amount = needPayAmount
    /* 最大抵扣金额为 总金额-会员优惠 */
    const maxDiscountBonus = parseInt(Math.ceil(amount / deductionAmount) * deductionBonus)
    const max = Math.max(Math.min(parseInt(Math.floor(Bonus / deductionBonus) * deductionBonus), maxDiscountBonus), 0)
    this.setData({
      maxDiscountBonus: max,
      usePointsForm: max,
    })

    if (usePoints > max) {
      this.setUsePoints({ detail: { count: max } })
      this.setData({
        usePoints: max,
        discountPrice: this.getPointPrice(max),
      })
    }

  },
  isUseDiscountHandler (e) {
    this.setData({
      isUseDiscount: +e.detail.value,
    })
    this.setPayAmount()
    this.resSetAmount()
    this.setData({
      usePoints: 0,
      discountPrice: 0,
    })
  },
  onLoad () {
    this.setData({
      doubleMemberUrl: doubleMemberUrl({ opsId: 20047, routeType: 'back', origin: 'ab4e2f', appName: '第三方租赁' }),
    })
  },
  async autologinCallback () {
    const isLogin = common.isLogin()
    this.setData({
      isLogin,
    })
    if (isLogin) {
      try {
        await this.getMallCardInfo()
      } catch (e) {
        console.error(e)
      }
    }
    this.getOrder()
  },
  setPayAmount () {
    const { isUseDiscount, orderDetail: { ufOrderAmount } } = this.data
    /* 最大抵扣金额为 总金额-会员优惠 */
    const amount = parseFloat((ufOrderAmount - (!isUseDiscount ? this.data.currentLevelAmountConfig.amount : 0)).toFixed(2))
    this.setData({
      needPayAmount: amount,
    })
  },
  getMallCardInfo () {
    return getMallCardInfo({}, { noShowLoading: true, noShowError: true }).then(res => {
      this.setData({
        cardLevel: res?.d?.CardLevel,
        cardInfo: {
          ...res?.d,
        },
      })
    })
  },
  async getOrder () {
    const detail = await getOrderDetail(this.options.id)

    this.setData({
      orderDetail: detail,
    })

    await Promise.all([this.getItemDetail(detail.deviceNo, detail.subDeviceType, false)])

    await this.preUsageFee()
    setServiceAmountConfigs.call(this, detail.serviceChargeList || this.data.detail.serviceChargeList, detail.subDeviceType, detail)
    this.setPayAmount()
    this.setMaxDiscount()
    this.setData({
      loading: false,
    })
  },
  async resSetAmount () {
    await this.preUsageFee()
    this.setMaxDiscount()
  },
  preUsageFee () {
    const { isUseDiscount, usePoints } = this.data
    return preUsageFee({
      hasMemberDiscount: isUseDiscount === 0,
      orderNo: this.options.id,
      useBonus: usePoints,
    }).then(res => {
      if (res.bizCode !== 1) {
        return
      }
      const { ufPayAmount, hasMemberDiscount } = res.data
      this.setData({
        amount: ufPayAmount,
        hasMemberDiscount,
        isUseDiscount: !hasMemberDiscount ? 1 : isUseDiscount,
      })
    })
  },
  showDiscountPanelHandler () {
    this.setData({
      showDiscountPanel: true,
    })

  },
  closePop () {
    this.setData({
      showDiscountPanel: false,
    })
  },
  confirmPop () {
    this.setData({
      showDiscountPanel: false,
    })
    this.setData({
      usePoints: this.data.usePointsForm,
      discountPrice: this.data.discountPriceForm,
    })
    this.preUsageFee()
  },
  closePal () {
    this.setData({
      isShowPay: false,
    })
  },
  countBlur () {
    const { detail: { deductionBonus }, usePoints } = this.data
    this.setData({
      usePoints: parseInt(Math.floor(usePoints / deductionBonus) * deductionBonus) || 0,
    })
  },
  setUsePoints ({ detail: { count } }) {
    const { usePointsForm, detail: { deductionBonus, deductionAmount } } = this.data
    if (!deductionBonus) {
      return
    }
    this.setData({
      discountPriceForm: parseFloat(((usePointsForm / deductionBonus) * deductionAmount).toFixed(2)),
    })
    if (count === usePointsForm) {
      return
    }
    this.setData({
      usePointsForm: count,
    })
  },
  getPointPrice (point) {
    const {  detail: { deductionBonus, deductionAmount } } = this.data
    return parseFloat(((point / deductionBonus) * deductionAmount).toFixed(2))
  },
  goOrder () {
    const { detail: { deviceType, deviceNo }, orderResultUrl } = this.data
    leaseItem({
      deviceNo,
      deviceType: deviceType,
      uuid: common.getLigthUID(),
      callbackUrl: orderResultUrl,
    }).then(res => {
      if (res.bizCode !== 1) {
        return
      }
      this.setData({
        isShowPay: true,
      })
      this.selectComponent('#popPay')?.accquireOrderInfo(res.data.payOrderID)
    })
  },
  payAmountByOrderNo () {
    if (this.data.paying) {
      return
    }
    this.data.paying = true
    const { usePoints, orderResultUrl, isUseDiscount } = this.data
    payAmountByOrderNo({
      callbackUrl: orderResultUrl,
      hasMemberDiscount: isUseDiscount === 0,
      orderNo: this.options.id,
      useBonus: usePoints,
    }).then(res => {
      this.data.paying = false
      if (res.bizCode !== 1) {
        return
      }
      const { payOrderID, orderNo } = res.data
      if (payOrderID) {
        this.setData({
          isShowPay: true,
        })
        this.selectComponent('#popPay')?.accquireOrderInfo(payOrderID)
      } else {
        common.goRoutePage(orderResultUrl + orderNo, 'redirectTo')
      }
    }).catch(() => {
      this.data.paying = false
    })
  },
}))

