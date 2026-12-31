import {getCurrentMall} from '../../extraUtils/getMall'
import {getMallExtentionConfig} from '../../apis/common'
Component({
  properties: {

  },
  data: {
    show: false,
    currentMall: {},
  },
  async ready () {
    const res = await  getMallExtentionConfig({
      ConfigKey: 'Custom_HL_StopOldProject',
      MallId: 10000,
    })
    const value = JSON.parse(res.d.ConfigValue || '{}')
    if(!!value?.show) {
      this.setData({
        show: true,
        appId: value.appId,
      })
      this.triggerEvent('show', true)
    }else {
      this.triggerEvent('show', false)
      return
    }
    this.setData({
      currentMall: await getCurrentMall(),
    })
  },
  methods: {
    goNew () {
      const pages = getCurrentPages()
      const {mallId, domain} =  getApp().globalData
      const {options} = pages[pages.length - 1]
      options.mallId ??= mallId
      options.url ??= options.pageUrl || encodeURIComponent(`${domain}a/home/${mallId}`)
      const optionsStr = Object.keys(options).reduce((res,n) =>  `${res}${res? '&': ''}${options[n] ? `${n}=${options[n]}` : ''}`, '')
      console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', optionsStr )
      wx.navigateToMiniProgram({
        appId: this.data.appId,
        path: `pages/index/index?${optionsStr}`,
        envVersion: wx.getAccountInfoSync().miniProgram.envVersion === 'release' ? 'release' : 'trial',
      })
    },
  },
})
