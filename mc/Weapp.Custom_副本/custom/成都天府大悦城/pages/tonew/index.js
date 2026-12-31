import {getMallExtentionConfig} from '../../extra/apis/common'
Component({
  properties: {

  },
  data: {
    show: false,
    currentMall: {},
  },
  async onLoad () {
    const res = await getMallExtentionConfig({
      ConfigKey: 'Custom_DYC_StopOldProject',
      MallId: 10000,
    })
    const value = JSON.parse(res.d.ConfigValue || '{}')
    this.setData({
      appId: value.appId,
    })
  },
  goNew () {
    const {mallId} =  getApp().globalData
    const options = {
      q: encodeURIComponent(`https://m-crm.joycity.mobi/a/home/${mallId}`),
      mallId: mallId,
    }
    const optionsStr = Object.keys(options).reduce((res,n) =>  `${res}${res? '&': ''}${options[n] ? `${n}=${options[n]}` : ''}`, '')
    console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', optionsStr )
    wx.navigateToMiniProgram({
      appId: this.data.appId,
      path: `pages/index/index?${optionsStr}`,
      // envVersion: wx.getAccountInfoSync().miniProgram.envVersion === 'release' ? 'release' : 'trial',
    })
  },
})
