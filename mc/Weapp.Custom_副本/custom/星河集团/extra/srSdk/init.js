import common from '../../utils/common'

exports.init = function (app) {
  const extJson = wx.getExtConfigSync()
  app.sr = require('./sr-sdk-wxapp').init({
    // 腾讯有数：您在腾讯有数的token，以 bi 开头，【数据接入】-【接入工具】-【密钥管理】处获取token
    token: 'biaaddf933b2e84492',
    // 微信小程序appID，以 wx 开头
    appid: extJson.appId,
    // 若使用小程序插件，需要设置为true
    usePlugin: true,
    // 开启后允许控制台打印查看埋点数据
    debug: false,
    // 开启自动代理，此功能为有数SDK核心功能，建议开启
    autoProxy: true,
  })
}

exports.setOpenId = function (app) {
  const { domain, mallId: MallId, appId: AppId } = getApp().globalData
  const WXMINIOPENIDURL = `${domain}a/liteapp/api/identitys/GetWxMiniOpenID`
  wx.login({
    success (res) {
      const authCode = res.code
      const postData = {
        AppId,
        MallId,
        AuthCode: authCode,
      }
      common.invokeAPI(WXMINIOPENIDURL, postData, {
        successCallback: function (res) {
          if (res && res.m === 1) {
            const { WxMiniOpenId } = res.d
            // 这边获取到了miniOpenId
            if (res.d && WxMiniOpenId) {
              console.log('%c ===>', 'font-size:20px;color:#5c5c;', WxMiniOpenId)
              app?.sr?.setUser({
                open_id: WxMiniOpenId,
                // union_id: commonData?.visit.uuid,
              })
            }
          }
        },
      })
    },
  })
}
