const master = require('../../../utils/app/master.js')
import {getUserAndMallCard} from '../../../extra/apis/common'
import {exChangeRule,doExChange} from './api'
import common from '../../../utils/common'
import thirdAppConfig from '../../../extra/extraUtils/thirdAppConfig'
import { enCrypto } from './util'
function initData () {
  const {jifen} = getApp().globalData
  return {
    jifen,
  }
}
Page(master.build({
  properties: {},
  data: {
    ...initData(),
    userInfo: '',
    slcValue: 0,
    value: 500,
    maxCount: 999999999999,
    minCount: 0,
    unit: 0,
    isAgree: false,
    canExchange: false,
    showRuleModal: false,
  },
  onLoad () {

  },

  confirmHandler () {
    this.setData({
      showRuleModal: false,
      showErrorModal: false,
    })
  },
  confirmHandler2 () {
    this.setData({
      showRuleModal: false,
      showErrorModal: false,
    })
    wx.navigateBack({
      delta: 1,
    })
  },
  async autologinCallback () {
    this.data.userInfoPromise = getUserAndMallCard()
    try {
      const res = await this.data.userInfoPromise
      this.data.userInfo = res.d
      this.setData({
        userInfo: res.d,
      })
    }catch (e) {
    }
    const points = this.data.userInfo?.Bonus

    exChangeRule().then(res => {
      if(res.d.bizCode === 1) {
        const {minExUnit, maxPointsPre: maxCount, originPoints,destPoints,minPointsPre: minCount,exchangeRules} = res.d.data
        const minCountRes = Math.max(500, minCount || minExUnit)
        const {Bonus} = this.data.userInfo
        this.setData({
          minCount: minCountRes,
          maxCount: Math.min(Bonus, maxCount),
          originPoints: originPoints,
          canExchange: points >= minCountRes,
          destPoints,
          unit: parseInt(minExUnit/destPoints),
          exchangeRules,
        })
        this.valueInput({
          detail: {
           value: 500,
          },
        }, true)
      }else {
        this.setData({
          errorMsg: res.d.msg,
          showErrorModal: true,
        })
      }
    })
  },
  changeValueHandler (e) {
    const { type } = e.currentTarget.dataset
    const {value, minCount, maxCount,unit} = this.data
    const calcRes = Math.floor(+value + (type === 'plus' ? unit : -1 * unit))
    const resValue = Math.min(Math.max(calcRes, minCount), maxCount)
    // if(type !== 'plus' && calcRes < resValue) {
    //   return
    // }
    // if(type !== 'min' && calcRes > maxCount) {
    //   return
    // }
    this.setData({
      value: resValue,
      slcValue: Math.floor(resValue / unit),
    })
    this.valueInput({
      detail: {
        value: resValue,
      },
    }, true)
  },
  radioChange () {
    this.setData({
      isAgree: !this.data.isAgree,
    })
  },
  valueInput (e, noShowError) {
    const {value} = e.detail
    const {unit, minCount,maxCount, jifen} = this.data
    let errorMsg = ''
    console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', value, maxCount)

    if(value % unit !== 0 ){
      errorMsg = `请输入${unit}的整数倍`
      !noShowError && common.showToast(errorMsg)
    }else if(value < minCount){
      errorMsg = `最少兑换${minCount}个福州香格里拉中心${jifen}`
      !noShowError && common.showToast(errorMsg)
    } else if(value > maxCount){
      errorMsg = `最多兑换${maxCount}个福州香格里拉中心${jifen}`
      !noShowError && common.showToast(errorMsg)
    }else{
      errorMsg = ''
    }
    this.setData({
      value,
      slcValue: Math.floor(value / unit),
      errorMsg,
    })

  },
  showRuleModalHandler () {
    this.setData({
      showRuleModal: true,
    })
  },
  exchangeHandler () {
    doExChange({
      bonus: this.data.value,
    }).then(res => {
      if(res.d.bizCode) {
        common.showToast('兑换成功')
      }else if(res.d.bizCode === 102){
        this.setData({
          errorMsg: res.d.msg,
          showErrorModal: true,
        })
      }else {
        common.showToast(res.d.msg || '网络异常,请重试', false, 2500)
      }
    })
  },
  toOtherMini () {
    this.data.userInfoPromise.then(res => {
      if(!res.d) {
        return
      }
      wx.navigateToMiniProgram({
        ...thirdAppConfig(),
        path: `pages/third_party/points_conversion/index?appId=${getApp().globalData.appId}&path=${encodeURIComponent('/views/user/center_c/center')}&partnerMemberId=${enCrypto(res.d.CardNo)}`,
        fail: () => {
          this.setData({
            disabled: '',
          })
        },
        success: () => {
          this.setData({
            disabled: '',
          })
        },
      })
    })
  },
}))
