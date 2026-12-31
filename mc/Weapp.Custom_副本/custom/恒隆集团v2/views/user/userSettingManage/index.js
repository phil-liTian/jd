const master = require('../../../utils/app/master.js')

Page(master.build({
  data: {
    ...(function () {
      const {domain, mallId} = getApp().globalData
      return {
        cardinfo: `${domain}a/user/${mallId}/cardinfo`,
        bindmobile: `${domain}a/user/${mallId}/changemobile?redirectUrl=${encodeURIComponent(`${domain}a/custom/${mallId}/HL/userSettingManage`)}`,
      }
    }()),
  },
}))
