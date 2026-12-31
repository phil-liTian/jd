import master from '../../../utils/app/master.js'
import common from '../../../utils/common'

Page(master.build({
  data: {
    ...(function () {
      return {
        status: 'success',
      }
    }()),
  },
  onLoad ({time,plateNo,status, tips}) {
    this.setData({
      time,
      plateNo,
      status,
      tips,
    })
  },
  goBack () {
    if (getCurrentPages().length === 1) { // 说明当前是第一页
      common.goRoutePage(getApp().globalData.homePageUrl, 'reLaunch')
    } else {
      wx.navigateBack()
    }
  },
}))
