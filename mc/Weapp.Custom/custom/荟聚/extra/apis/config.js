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

/**
 * 获取成功弹窗权益列表配置
 * @returns {Promise<Array>}
 */
export const getSuccessPopupRights = () => {
  return getCustomConfig({ key: 'HJSuccessPopupRights' })
    .then(res => {
      const raw = res?.d?.data?.configValuesJson || res?.data?.configValuesJson
      if (!raw) return []
      try {
        const parsed = JSON.parse(raw) || {}
        const list = Array.isArray(parsed.rightsList) ? parsed.rightsList : []
        const normalize = val => {
          if (!val) return ''
          if (typeof val === 'object') return val.Url || val.url || ''
          return String(val)
        }
        return list
          .filter(item => item && (item.imgUrl || item.imgUrl?.url))
          .map(item => ({
            imgUrl: normalize(item.imgUrl),
            linkUrl: normalize(item.linkUrl),
          }))
      } catch {
        return []
      }
    })
    .catch(err => {
      console.warn('[successPopupRights] 读取失败', err)
      return []
    })
}
