const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

function getGiftIdentityStatus () {
  return new Promise((resolve, reject) => {
    common.invokeAPI(`${api.ApiRootUrl_Hui_Promotion}GetxgzdIdentityStatus`, {
      MallID: getApp().globalData.mallId,
      UserToken: common.getAuthToken(),
    }, {
      successCallback: res => {
        const identity = res && res.d
        if (!identity || typeof identity.officeAuthenticated !== 'boolean'
          || typeof identity.apartmentAuthenticated !== 'boolean') {
          reject({ e: '身份认证状态返回异常，请重试' })
          return
        }
        resolve(identity)
      },
      errorCallback: res => reject(res || { e: '身份查询失败，请重试' }),
    })
  })
}

function getExcludedGiftLabels (identity) {
  const excluded = []
  if (!identity.apartmentAuthenticated) excluded.push('公寓专属')
  if (!identity.officeAuthenticated) excluded.push('办公专属')
  return excluded
}

function hasGiftIdentityRequirement (labels) {
  return Array.isArray(labels) && labels.some(label => label === '公寓专属' || label === '办公专属')
}

function canReceiveGift (labels, identity) {
  if (!hasGiftIdentityRequirement(labels)) return true
  // 同时配置办公和公寓标签时，满足任意一种身份即可领取。
  return labels.some(label => (label === '公寓专属' && identity.apartmentAuthenticated)
    || (label === '办公专属' && identity.officeAuthenticated))
}

module.exports = { getGiftIdentityStatus, getExcludedGiftLabels, hasGiftIdentityRequirement, canReceiveGift }
