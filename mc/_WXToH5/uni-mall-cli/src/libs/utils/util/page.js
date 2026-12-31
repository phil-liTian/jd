// utils/page.js

export default {
  /**
   * 获取当前页面实例（跨平台通用）
   * @returns {Object|null} 页面 this 实例
   */
  getPageThis() {
    const pages = getCurrentPages()
    if (!pages.length) return null
    const page = pages[pages.length - 1]
    return page?.$vm || page || null
  },

  /**
   * 获取组件实例（跨平台通用，内部自动兼容 ref 和 id）
   * @param {String} selector - 选择器，支持 'refName' 或 '#id'
   * @returns {Object} 组件实例，获取失败返回空对象避免报错
   */
  getComponent(selector) {
    const page = this.getPageThis()
    if (!page) return {}

    const cleanSelector = selector.replace(/^[#.]/, '')

    let comp = null

    comp = page.$refs?.[cleanSelector]

    return comp || {}
  },

  /**
   * 设置页面数据（跨平台通用）
   * @param {Object} data - 要设置的数据
   */
  setPageData(data) {
    const page = this.getPageThis()
    if (!page) return

    // #ifdef H5 || APP-PLUS
    Object.assign(page, data)
    // #endif

    // #ifdef MP-WEIXIN || MP-ALIPAY
    page.setData?.(data)
    // #endif
  },

  /**
   * 调用页面方法（跨平台通用）
   * @param {String} method - 方法名
   * @param  {...any} args - 参数
   */
  callPageMethod(method, ...args) {
    const page = this.getPageThis()
    if (page && typeof page[method] === 'function') {
      return page[method](...args)
    }
    console.warn(`[pageHelper] 页面方法 ${method} 不存在`)
    return null
  },

  /**
   * nextTick（跨平台通用）
   * @param {Function} fn - 回调函数
   */
  nextTick(fn) {
    const page = this.getPageThis()
    if (page) {
      page.$nextTick?.(fn)
    } else {
      // 兜底：用 setTimeout
      setTimeout(fn, 0)
    }
  },
}
