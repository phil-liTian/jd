let plugin = null
try{
  plugin = requirePlugin('tdfp-plugin')
}catch(e) {
  
}
const trustdecision = function (that) {

  return new Promise(resolve => {
    if(!plugin) {
      resolve('fail')
      return
    }
    var fmagent = new plugin.FMAgent(getApp().globalData._fmOpt)
    if (!that || typeof that !== 'object') {
      console.warn('trustdecision: invalid parameter')
      return resolve('')
    }
    fmagent.getInfo({
      page: that,
      mode: 'plugin',
      openid: '', // 如果openid或者unionid为空或者undefined，请勿加密上传，传空字符串即可
      // 如果您开通了unionid功能，请传入加密的用户unionid，
      // 请传入加密的用户openid(需保证加密后的openid与原始openid是一一对应关系)
      unionid: '',
      getInfoType: 1,
      success: function (blackBox) {
        resolve(blackBox)
      },
      fail: function () {
        resolve('fail')
      },
    })
  })
}

// 直接导出函数
module.exports = trustdecision
