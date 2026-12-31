const master = require('../../../utils/app/master.js')
import { unlicensedCarEnter, unlicensedCarExit } from '../../../extra/apis/park'
import common from '../../../utils/common'
Page(
  master.build({
    data: {
      status: '',
      currentPage: '',
    },
    onLoad() {
      const { type } = this.options
      this.setData({
        currentPage: type === 'enter' ? '9e7233' : 'ef6b61',
      })
    },
    autologinCallback() {
      common.getLigthUID(() => {
        const { type } = this.options
        if (type === 'out') {
          this.outHandler()
        }
        if (type === 'enter') {
          this.enterHandler()
        }
      })
    },
    goBack() {
      common.goRoutePage(getApp().globalData.homePageUrl, 'reLaunch')
    },
    /* 出场 */
    outHandler() {
      const { parkType, pid, channel } = this.options
      unlicensedCarExit({
        uuid: common.getLigthUID(),
        parkType: parkType || 0,
        parkID: pid,
        channel: channel,
        source: 0,
      })
        .then(res => {
          const { domain, mallId } = getApp().globalData
          common.goRoutePage(
            `${domain}a/parking/${mallId}/ParkFee/FeeDetails?parkType=${parkType || ''}&pid=${pid}&plate=${encodeURIComponent(res.d)}&barcode=`,
            'redirectTo',
          )
        })
        .catch(res => {
          this.setData({
            status: 'error',
            errorMsg: res.e,
          })
        })
    },
    /* 入场 */
    enterHandler() {
      const { parkType, pid, channel } = this.options
      unlicensedCarEnter({
        uuid: common.getLigthUID(),
        parkType: parkType || 0,
        parkID: pid,
        channel: channel,
        source: 0,
      })
        .then(() => {
          this.setData({
            status: 'success',
          })
        })
        .catch(() => {
          this.setData({
            status: 'error',
          })
        })
    },
  }),
)
