import instance from './instance'

const CONFIG_KEY = 'zssjhomeconfig'

const customV3BaseUrl = 'api/customv3'

/**
 * 通用配置中心读取(V2 configList2)
 * @param {Object} data { key }
 * @returns Promise<ApiRes>
 */
export const getCustomConfig = (data, config = {}) =>
  instance(`${customV3BaseUrl}/CustomPage/getConfig`, data, true, {
    mallIdKey: 'MallID',
    isSavePromise: true,
    apiName: `getConfig_${data.key}`,
    ...config,
  })

export const getZssjHomeConfig = () => {
  return getCustomConfig({ key: CONFIG_KEY })
    .then(res => {
      const raw = res && res.d && res.d.data && res.d.data.configValuesJson
      if (!raw) return {}
      try {
        return JSON.parse(raw) || {}
      } catch (e) {
        console.warn('[zssjhomeconfig] JSON 解析失败', e)
        return {}
      }
    })
    .catch(err => {
      console.warn('[zssjhomeconfig] 读取失败,使用默认值', err)
      return {}
    })
}

export default {
  getCustomConfig,
  getZssjHomeConfig,
}