const common = require('../../utils/common.js')
const instance = require('../../extra/apis/instance.js')

Page({
  data: {},

  onLoad(options) {
    const { code } = options
    if (!code) {
      common.goHomePage('reLaunch')
      return
    }
    this.upgradeAndGoHome(code)
  },

  upgradeAndGoHome(code) {
    instance(
      'api/customv3/XJZX/ScanQRUpgrade',
      { VCode: code },
      false,
      { mallIdKey: 'MallID' }
    ).then(() => {
      common.goHomePage('reLaunch')
    }).catch(() => {
      common.goHomePage('reLaunch')
    })
  },
})
