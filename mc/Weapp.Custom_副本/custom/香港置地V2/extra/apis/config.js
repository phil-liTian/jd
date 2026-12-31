const { getCustomConfig } = require('./common')

const PROMOTION_INDEX_CONFIG_KEY = 'promotion_index'

const getAppConfig = function (key, mallId, options = {}) {
  return getCustomConfig({ key, MallID: mallId }, {
    mallIdKey: 'MallID',
    noShowLoading: true,
    noShowError: true,
    isSavePromise: true,
    apiName: `getConfig_${key}_${mallId}`,
    ...options,
  })
    .then(function (res) {
      var detail = res && res.d
      if (!detail || detail.bizCode !== 1) {
        return {}
      }

      var raw = detail.data && detail.data.configValuesJson
      if (!raw) {
        return {}
      }
      try {
        return JSON.parse(raw) || {}
      } catch {
        return {}
      }
    })
    .catch(function () {
      return {}
    })
}

const getPromotionIndexConfig = function (mallId) {
  return getAppConfig(PROMOTION_INDEX_CONFIG_KEY, mallId)
}

// 服务内容进入页面时重新读取，避免运营更新后沿用请求缓存。
const getServiceConfig = function (mallId) {
  return getAppConfig('ZhongHuanService', mallId, { isSavePromise: false })
}

// 服务首页进入时重新读取，确保运营调整 Tab 与卡片后立即生效。
// 会员等级背景由前端固定数据维护，不读取配置中心。
const getServiceHomeConfig = function (mallId) {
  return getAppConfig('WBCServiceHome', mallId, { isSavePromise: false })
}

// 车场协议进入车场首页时重新读取，运营改开关或文案后立即生效。
// 返回 { isOpen, title, content }，content 为富文本 HTML。
const getParkAgreementConfig = function (mallId) {
  return getAppConfig('WBCParkAgreement', mallId, { isSavePromise: false })
}

// 身份权益链接进入时重新读取，确保运营调整后立即生效。
// 返回 { officeLink, apartmentLink }。
const getIdentifyBenefitsConfig = function (mallId) {
  return getAppConfig('WBCIdentifyBenefitsConfig', mallId, { isSavePromise: false })
}

module.exports = {
  getServiceConfig,
  getServiceHomeConfig,
  getPromotionIndexConfig,
  getParkAgreementConfig,
  getIdentifyBenefitsConfig,
}
