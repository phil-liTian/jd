/**
 * 个人中心配置读取（componentsconfig 体系）
 *
 * 与 homeConfig.js 并列：同一套 pageRender/get 接口，但 key 不同、缓存各自独立 ——
 * 首页与个人中心是两个页面两份配置，共用一个 promise 会互相污染。
 * 逻辑故意与 homeConfig.js 保持同构（而非抽公共工厂），
 * 避免为了消除 40 行重复去改动已上线的首页读取层。
 */

import instance from './instance'
import { customV3BaseUrl, customV3Options } from './apiConfig'
import { CENTER_PAGE_KEY, CENTER_KEYS } from '../config/centerConstants'

/* re-export 保持调用方写法不变，常量唯一出口为 centerConstants.js */
export { CENTER_KEYS }

/* 模块级缓存：个人中心 3 个组件 attached 时共享同一次请求 */
let configPromise = null

/**
 * 读取个人中心整页配置
 * @returns {Promise<Object>} { [componentName]: configItemValues }，失败返回 {}
 */
export function getCenterConfig () {
  if (configPromise) return configPromise

  // 第三参 notShowError=true：配置失败一律静默降级，不弹 Toast
  configPromise = instance(`${customV3BaseUrl}/pageRender/get`, { key: CENTER_PAGE_KEY }, true, {
    ...customV3Options,
    noShowLoading: true,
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
      // 置空允许下次重试，避免一次网络抖动锁死整页
      configPromise = null
      return {}
    })

  return configPromise
}

/**
 * 取单个组件的配置块
 * @param {string} name CENTER_KEYS 中的组件定义名
 */
export function getCenterComponentConfig (name) {
  return getCenterConfig().then(map => map[name] || {})
}

/* 清除缓存：页面 onUnload 或登录态变化后需要强制刷新时调用 */
export function clearCenterConfig () {
  configPromise = null
}
