// 获取同盾终端信息：docs: https://cn-doc.trustdecision.com/reference/terminal
import secretConfig from '../../lib/jsencrypt/secretConfig'

let tdfpPlugin = null
try {
  tdfpPlugin = requirePlugin('tdfp-plugin')
} catch (e) {}

function getTdTerminalInfo(_this) {
  // 请填入您的partner code
  // 请填入您的app name 同一个公司的不同小程序请填入不同的AppName
  // 请填入您的channel 用于区分渠道
  const options = {
    partnerCode: secretConfig.TD_PARTNER_CODE,
    appName: secretConfig.TD_APP_NAME,
    channel: secretConfig.TD_CHANNNEL,
  }
  return new Promise(resolve => {
    if (!tdfpPlugin) {
      return resolve({})
    }
    if (!_this || typeof _this !== 'object') {
      return resolve({})
    }
    const instance = new tdfpPlugin.FMAgent(options)
    // 如果openid或者unionid为空或者undefined，请勿加密上传，传空字符串即可
    // 如果您开通了unionid功能，请传入加密的用户unionid，
    // 请传入加密的用户openid(需保证加密后的openid与原始openid是一一对应关系)
    instance.getInfo({
      page: _this,
      mode: 'plugin',
      openid: '',
      unionid: '',
      getInfoType: 1, // 使用优先取缓存中的
      success: res => {
        resolve({
          black_box: res,
        })
      },
      fail: res => {
        resolve({})
      },
    })
  })
}

// 直接导出函数
module.exports = {
  getTdTerminalInfo,
}
