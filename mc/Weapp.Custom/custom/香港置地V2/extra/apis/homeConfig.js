/**
 * 首页配置读取（componentsconfig 体系）
 *
 * C 端走 api/customv3/pageRender/get，一次请求拿整页所有组件配置。
 * 各组件在 attached 时调用 getHomeConfig()，按 componentName 取自己的配置块。
 *
 * 注意：与同目录 config.js 的 getAppConfig 是两套并列体系，不可混用 ——
 * config.js 走旧的 CustomPage/getConfig（单 key 平铺），本文件走组件化编排。
 */

import instance from './instance'

/* clearApiCache 挂在 instance 函数对象上（CJS 单导出），从 default 上解构避免具名导入 interop 风险 */
const { clearApiCache } = instance
import { customV3BaseUrl, customV3Options } from './apiConfig'
import { PAGE_KEY, HOME_KEYS } from '../config/homeConstants'

/* re-export 保持调用方写法不变，常量唯一出口仍是 homeConstants.js */
export { HOME_KEYS }

/**
 * 读取首页整页配置
 * 缓存走 instance 内置逻辑（isSavePromise + apiName），5s 内多个组件共享同一次请求，
 * 过期后自动重新拉取——页面切换时能拿到最新配置
 * @returns {Promise<Object>} { [componentName]: configItemValues }，失败返回 {}
 */
export function getHomeConfig () {
  // 第三参 notShowError=true：配置失败一律静默降级，不弹 Toast
  return instance(`${customV3BaseUrl}/pageRender/get`, { key: PAGE_KEY }, true, {
    ...customV3Options,
    noShowLoading: true,
    isSavePromise: true,
    apiName: 'homeConfig',
    cacheSeconds: 5000,
  })
    .then(res => {
      const detail = res && res.d
      if (!detail || detail.bizCode !== 1) {
        return {}
      }
      const components = (detail.data && detail.data.components) || []
      const map = {}
      components.forEach(c => {
        if (c.componentName) map[c.componentName] = c.configItemValues || {}
      })
      return map
    })
    .catch(() => {
      return {}
    })
}

/**
 * 取单个组件的配置块
 * @param {string} name HOME_KEYS 中的组件定义名
 */
export function getComponentConfig (name) {
  return getHomeConfig().then(map => map[name] || {})
}

/**
 * 清除首页整页配置缓存（apiName 'homeConfig' 的 5s 共享 Promise）。
 * 页面下拉刷新时先调本函数再广播组件重拉，保证后台刚改的配置立刻生效；
 * 随后第一个组件的 getHomeConfig() 发起新请求，其余组件仍共享同一 Promise。
 */
export function refreshHomeConfig () {
  clearApiCache('homeConfig')
}
