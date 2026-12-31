const master = require('../../../utils/app/master.js')
import common from '../../../utils/common'
import { getUserAndMallCard } from '../../../extra/apis/user/index'
import { getGreenIntegralExchangeRule, greenIntegralExchange } from '../../../extra/apis/greenEnergy/greenEnergy'
Page(
  master.build({
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      exchangeValue: '1',
      showPopup: false,
      popupType: 'success',
    },
    onLoad() {
      this.getGreenIntegralExchangeRule()
      this.getUserAndMallCard()
    },
    getGreenIntegralExchangeRule() {
      getGreenIntegralExchangeRule().then(res => {
        if (res.d.data) {
          const rule = res.d.data
          const { Integral, MaxIntegral, MinIntegral, GreenIntegral } = rule
          const minCount = Math.floor((MinIntegral / Integral) * GreenIntegral)
          this.setData({
            rule,
            exchangeValue: minCount,
            maxCount: Math.floor((MaxIntegral / Integral) * GreenIntegral),
            minCount,
          })
        } else {
          this.setData({
            disabled: true,
          })
        }
      })
    },
    getUserAndMallCard() {
      getUserAndMallCard().then(res => {
        if (res.d) {
          this.setData({
            userInfo: res.d,
          })
        }
      })
    },
    closePopup() {
      this.setData({
        showPopup: false,
      })
    },
    valueChange(e) {
      const { value } = e.detail
      const { maxCount, minCount } = this.data
      this.setData({
        exchangeValue: Math.min(Math.max(+value, minCount), maxCount),
      })
    },
    changeValueHandler(e) {
      const { type } = e.currentTarget.dataset
      const {
        exchangeValue,
        maxCount,
        minCount,
        rule: { GreenIntegral },
      } = this.data
      let calcRes = +exchangeValue + (type === 'plus' ? 1 * GreenIntegral : -1 * GreenIntegral)
      this.setData({
        exchangeValue: Math.min(Math.max(+calcRes, minCount), maxCount),
      })
    },
    submitValidate() {
      this.setData({
        showPopup: true,
        popupType: 'confirm',
      })
    },
    submit() {
      wx.showLoading({ mask: true })
      const {
        exchangeValue,
        rule: { Integral, GreenIntegral },
      } = this.data
      greenIntegralExchange({
        Integral: Math.ceil((exchangeValue * Integral) / GreenIntegral),
      })
        .then(res => {
          if (res.d?.bizCode) {
            this.getUserAndMallCard()
            this.setData(
              {
                showPopup: true,
                popupType: 'success',
              },
              () => {
                wx.hideLoading()
              },
            )
          } else {
            wx.hideLoading()
            common.showToast(res.d?.msg)
          }
        })
        .catch(wx.hideLoading)
    },
  }),
)
