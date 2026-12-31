const master = require('../../utils/app/master.js')
const common = require('../../utils/common')
import getDataByTemplate from '../../extra/extraUtils/getDataByTemplate2'
import { getUserAndMallCard2 } from '../../extra/apis/common'
import { donateBook, read } from './api.js'
Page(
  master.build({
    data: {
      showProtocol: false,
      showUsePoints: false,
      showSelectTime: false,
      jifen: getApp().globalData.jifen,
    },
    onLoad () {
      this.getConfig()
      const now = new Date()
      if (now.getHours() > 10) { 
        now.setDate(now.getDate() + 1)
      }
      this.setData({
        startDate: common.dateFormat(now, 'yyyy-MM-dd'),
        date: common.dateFormat(now, 'yyyy年MM月dd日'),
      })
    },
    autologinCallback () {
      getUserAndMallCard2().then(res => {
        this.setData({
          userInfo: res?.d,
        })
      })
    },
    getConfig () {
      getDataByTemplate('readBookingConfig', 'config', ['rule', 'protocol1', 'needPoints', 'protocolVersion']).then(res => {
        if (!res.show) {
          return
        }
        const config = res.list?.[0] || {}
        const showProtocol = !(config?.protocolVersion && config?.protocolVersion === wx.getStorageSync('bookingProtocol'))
        this.setData({
          config: res.list?.[0],
          showProtocol,
        })
      })
    },
    agreeHandler () {
      wx.setStorageSync('bookingProtocol', this.data.config.protocolVersion)
      this.setData({
        showProtocol: false,
      })
    },
    refuseHandler () {
      wx.navigateBack({
        delta: 1,
      })
    },
    cancelHandler () {
      this.setData({
        showUsePoints: false,
      })
    },
    usePointsHandler () {
      const { date } = this.data
      donateBook({
        reservationDate: common.dateFormat(new Date(date?.replace('日', '')?.replace(/(-|年|月|日)/g, '/')), 'yyyy-MM-dd'),
      }).then(res => {
        if (res.d.bizCode) {
          common.showToast('预约成功')
          this.setData({
            showUsePoints: false,
            showSelectTime: false,
          })
        }
      })
    },
    useKeyHandler () {
      read().then(res => {
        if (res.d.bizCode !== 1) {
          return
        }
        const { domain, mallId } = getApp().globalData
        const { data } = res.d
        this.setData({
          code: data,
          qrCode: `${domain}a/home/${mallId}/service/CreateQrCode?code=${data}&w=480&h=480`,
          showQr: true,
        })
      })
    },
    showSelectTimeHandler () {
      this.setData({
        showSelectTime: true,
      })
    },
    closeSelectTimeHandler () {
      this.setData({
        showSelectTime: false,
      })
    },
    timeChange ({ detail: { value } }) {
      this.setData({
        date: value ? common.dateFormat(new Date(value.replace(/-/g, '/')), 'yyyy年MM月dd日') : '',
      })
    },
    closeQrCode () {
      this.setData({
        showQr: false,
      })
    },
  })
)
