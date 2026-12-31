import instance from './instance'

/**
 * 配置中心读取
 * @param {Object} data { key }
 * @returns Promise<ApiRes>
 */
export const getCustomConfig = (data, config = {}) =>
  instance('api/customv3/CustomPage/getConfig', data, true, {
    mallIdKey: 'MallID',
    isSavePromise: true,
    apiName: `getConfig_${data.key}`,
    ...config,
  })

/**
 * 获取帮助中心页面配置
 * @returns {Promise<Object>}
 */
export const getHelpCenterConfig = () => {
  return getCustomConfig({ key: 'HJHelpCenterConfig' })
    .then(res => {
      console.log('[helpCenterConfig] instance 返回:', res)
      const raw = res && res.data && res.data.configValuesJson
      console.log('[helpCenterConfig] raw configValuesJson:', raw)
      if (!raw) {
        console.warn('[helpCenterConfig] 无 configValuesJson, res=', res)
        return {}
      }
      try {
        const parsed = JSON.parse(raw) || {}
        console.log('[helpCenterConfig] 解析后:', parsed)
        return parsed
      } catch (e) {
        console.warn('[helpCenterConfig] JSON 解析失败', e, 'raw=', raw)
        return {}
      }
    })
    .catch(err => {
      console.warn('[helpCenterConfig] 读取失败,使用默认值', err)
      return {}
    })
}
