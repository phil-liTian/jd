import instance from './instance'

const baseUrl = 'api/customv3/'

const customV3Options = {
  mallIdKey: 'MallID',
  noShowLoading: true,
}

export const getCustomConfig = (data, config = {}) =>
  instance(`${baseUrl}CustomPage/getConfig`, data, true, {
    ...customV3Options,
    isSavePromise: true,
    apiName: `getConfig_${data.key}`,
    ...config,
  })

function getAppConfig (key) {
  return getCustomConfig({ key })
    .then(res => {
      const raw = res && res.d && res.d.data && res.d.data.configValuesJson
      try {
        return JSON.parse(raw) || {}
      } catch (err) {
        return {}
      }
    })
    .catch(err => {
      console.warn(`[${key}] 配置读取失败`, err)
      return {}
    })
}

/* 颐堤港自定义组件（轮播 / 图文模板）配置 */
export const getCustomComponentConfig = () => getAppConfig('ydgCustomComponentConfig')
