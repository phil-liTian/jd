import instance from './instance'

const CUSTOM_V3_BASE_URL = 'api/customv3'

export const getCustomConfig = (data, config = {}) =>
  instance(`${CUSTOM_V3_BASE_URL}/CustomPage/getConfig`, data, true, {
    mallIdKey: 'MallID',
    isSavePromise: true,
    apiName: `getConfig_${data.key}`,
    ...config,
  })

function parseConfigValues (key, raw) {
  if (!raw) return {}
  try {
    return JSON.parse(raw) || {}
  } catch (e) {
    console.warn(`[${key}] JSON 解析失败`, e)
    return {}
  }
}

function getAppConfig (key) {
  return getCustomConfig({ key })
    .then(res => {
      const raw = res && res.d && res.d.data && res.d.data.configValuesJson
      return parseConfigValues(key, raw)
    })
    .catch(err => {
      console.warn(`[${key}] 读取失败,使用空配置`, err)
      return {}
    })
}

// 4 个组件共用同一个 key，isSavePromise 保证只发一次请求
const NANWAN_KEY = 'nanwanCustomConfig'
export const getSwiperPeekConfig = () => getAppConfig(NANWAN_KEY)
export const getTabSnsConfig     = () => getAppConfig(NANWAN_KEY)
export const getUpgradeConfig    = () => getAppConfig(NANWAN_KEY)
export const getExpiringConfig   = () => getAppConfig(NANWAN_KEY)

export default {
  getCustomConfig,
  getAppConfig,
  getSwiperPeekConfig,
  getTabSnsConfig,
  getUpgradeConfig,
  getExpiringConfig,
}
