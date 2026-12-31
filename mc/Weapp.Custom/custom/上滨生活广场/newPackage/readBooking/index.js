const master = require('../../utils/app/master.js')
const common = require('../../utils/common')
import getDataByTemplate from '../../extra/extraUtils/getDataByTemplate2'
import {getUserAndMallCard2} from '../../extra/apis/common'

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
      this.setData({
        startDate: common.dateFormat(new Date(), 'yyyy-MM-dd'),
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
        if(!res.show) {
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
    agreehandler () {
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
      this.setData({
        showUsePoints: false,
        showSelectTime: false,
      })
    },
    useKeyHandler () {
      this.setData({
        showUsePoints: true,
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
    timeChange ({detail: {value}}) {
      this.setData({
        date: value ? common.dateFormat(new Date(value.replace(/-/g, '/')), 'yyyy年MM月dd日') : '',
      })
    },
  })
)
