// "plugins": {
//   "QYPlugin": {
//       "version": "1.1.12",
//       "provider": "wxae5e29812005203f"
//   }
// }
import {getMallExtentionConfig} from '../../extra/apis/common'
Page({
  data: {

  },
  async onLoad (options) {
    try {
      const configsRes = await getMallExtentionConfig({
        ConfigKey: 'QYPlugin_Config',
      })
      const configs = JSON.parse(configsRes.d.ConfigValue)
      var myPluginInterface = await requirePlugin.async('QYPlugin')
      myPluginInterface.__configAppId(configs.appId) // 不是微信的appId，是七鱼后台生成的appId
      console.log(myPluginInterface)
      myPluginInterface._$configAppKey(configs.appKey) // 申请企业的appKey
      // myPluginInterface._$configFullScreen(true) // 七鱼全面屏返回适配÷
      myPluginInterface._$configShuntId(options.qyGroupId)
    } catch (e) {
      console.log(e)
    }
    wx.redirectTo({
      url: 'plugin://QYPlugin/chat',
    })


  },
  onReady () {

  },
  onShow () {

  },
  onHide () {

  },
  onUnload () {

  },
  onShareAppMessage () {
    return {
      title: '',
    }
  },
})
