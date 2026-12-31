import master from '../../../utils/app/master'
import common from '../../../utils/common'
import {getUserAndMallCard} from '../../../extra/apis/user/index'
import {getConfig, openDoorByID} from './api'

Page(master.build({
  properties: {},
  data: {
    // 1未请求 2开门成功 3开门失败
    openStatus: 0,
    canOrder: false,
    needValue: 200,
    showLoading: false,
    ...(function () {
      const {jifen} = getApp().globalData
      return {
        jifen,
      }
    }()),
  },
  onLoad () {
    if (!this.options.doorId) {
      this.setData({
        openStatus: 3,
        errorMsg: '缺少门ID,请重新扫码',
      })
      return
    }

    Promise.all([this.getUser(), this.getConfig()])
      .then(([cardData, configData]) => {
        if(!configData) {
          return
        }
        const {CardLevel} = cardData || {}
        const {cardRules, doorName} = configData
        const currentRules = cardRules?.find(n => n.cardLevel === CardLevel && n.hasSelect)
        const canOrderLimitRules = cardRules?.find(n => n.hasSelect)
        this.setData({
          canOrderLimitRules,
          openStatus: 1,
          doorName,
        })
        if (currentRules) {
          this.setData({
            canOrder: true,
            currentRules,
            needValue: currentRules.bonus,
          })
          /* 不要积分直接开门 */
          if (currentRules.bonus === 0) {
            this.confirmOpenHandler()
          }
        }
      })
  },
  async getConfig () {
    const res = await getConfig({
      doorID: this.options.doorId,
    })
    if(res.d.bizCode !== 1){
      this.setData({
        openStatus: 3,
        errorMsg: res.d.msg,
      })
    }
    return res.d?.data
  },
  async getUser () {
    const res = await getUserAndMallCard()
    if (!res.d) {
      throw res.m
    }
    const {CardLevel} = res.d
    this.setData({
      userInfo: res.d,
    })
    if (!CardLevel) {
      this.goObc()
    }
    return res.d || {}
  },
  reScan () {
    common.scanQRCode(function (res) {
      common.goRoutePage(res.result, 'redirectTo')
    })
  },
  goHomePage () {
    common.goHomePage('reLaunch')
  },
  confirmOpenHandler () {
    this.setData({
      showLoading: true,
    })
    openDoorByID({
      doorID: this.options.doorId,
    }).then(res => {
      if (res.d.bizCode === 1) {
        this.setStatus(2)
        this.hideLoading()
      } else {
        this.setData({
          errorMsg: res.d.msg,
        })
        this.setStatus(3)
        this.hideLoading()
      }
    }).catch(() => {
      this.setStatus(3)
      this.hideLoading()
    })
  },
  setStatus (openStatus) {
    this.setData({openStatus})
  },
  hideLoading () {
    setTimeout(() => {
      this.setData({
        showLoading: false,
      })
    }, 500)
  },
  onShow () {
    if (!common.isLogin()) {
      common.goAuthPage(this.pageUrl, '', '', 'redirectTo')
      return
    }
    this.getUser()

  },
  goObc () {
    wx.showModal({
      content: '未开通会员卡，是否去开通？',
      success (res) {
        if (res.confirm) { // 这里是
          const {domain, mallId} = getApp().globalData
          const {pageUrl} = this
          common.goRoutePage(`${domain}a/user/${mallId}/obc?redirectUrl=${encodeURIComponent(pageUrl)}`, 'redirectTo')
        } else {
        }
      },
    })
  },
}))
