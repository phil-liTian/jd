import instance from './instance'
import { customV3BaseUrl, customV3Options } from './apiConfig'

/**
 * 配置中心 V2 读取
 * @describe: 通过 configList2 的 key 读取组件配置
 * 后台: https://custom.mp.mallcoo.cn /a/custom/common/ConfigList2/index
 */
const getCustomConfig = (data, config = {}) =>
  instance(`${customV3BaseUrl}/CustomPage/getConfig`, data, true, {
    ...customV3Options,
    isSavePromise: true, // 5s 内同一 key 共享请求
    apiName: `getConfig_${data.key}`,
    ...config,
  })

function getAppConfig (key) {
  return getCustomConfig({ key })
    .then(res => {
      const raw = res && res.d && res.d.data && res.d.data.configValuesJson
      try {
        return JSON.parse(raw) || {}
      } catch (e) {
        return {}
      }
    })
    .catch(err => {
      console.warn(`[${key}] 配置读取失败`, err)
      return {}
    })
}

// 命名导出 — 一个 key 对应一个函数
export const getUserTagsConfig = () => getAppConfig('xtdUserTagsConfig')