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

// 会员绿色出行组件配置 key
const GREEN_INFO_KEY = 'greenInfoConfig'
export const getGreenInfoConfig = () => getAppConfig(GREEN_INFO_KEY)

export default {
  getCustomConfig,
  getAppConfig,
  getGreenInfoConfig,
}