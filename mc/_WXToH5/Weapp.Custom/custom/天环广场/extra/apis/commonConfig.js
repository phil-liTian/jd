const { getAppConfig } = require('./config')

const CONFIG_KEYS = {
  TH_HOME: 'THHomeConfig',
  TH_CENTER: 'upgradeGiftConfig',
  TH_PROMOTION: 'THPromotionConfig',
}

const getHomeConfig = () => getAppConfig(CONFIG_KEYS.TH_HOME)
const getCenterConfig = () => getAppConfig(CONFIG_KEYS.TH_CENTER)
const getPromotionConfig = () => getAppConfig(CONFIG_KEYS.TH_PROMOTION)

module.exports = {
  CONFIG_KEYS,
  getHomeConfig,
  getCenterConfig,
  getPromotionConfig,
  getAppConfig,
}
