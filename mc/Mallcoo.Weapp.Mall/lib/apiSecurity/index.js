import jsencrypt from "../jsencrypt/index.js"
/**
 * 获取请求头参数
 * @returns {Object} 请求头参数对象
 */
function getSecurityHeaders() {
  return new Promise(async resolve => {
    try {
      const headers = await jsencrypt.signHeaders()
      resolve({
        headers,
      })
    } catch (e) {
      resolve({
        headers: {},
      })
    }
  })
}

/**
 * URL路径配置
 * @typedef {Object} UrlPathConfig
 * @property {string} pattern - 匹配模式（正则表达式字符串）
 * @property {string} targetPath - 目标路径
 * @property {string} versionSegment - 版本标识段
 */
const URL_PATH_CONFIGS = [
  {
    // 方案2：匹配域名后面直接跟着 /api/user 的情况
    // 1. (https?:\/\/[^\/]+)\/api\/user\/ - 域名后直接跟 /api/user/
    // 2. ^\/api\/user\/ - 相对路径 /api/user/
    // 3. ^api\/user\/ - 没有斜杠开头的 api/user/
    pattern: /((?:https?:\/\/[^\/]+)\/api\/user\/|^\/api\/user\/|^api\/user\/)([^\/?#]+)([\/?#][\s\S]*)?$/i,
    versionSegment: 'v-sg',
  },
]

/**
 * 格式化安全API URL
 * 支持在特定路径中插入版本标识
 * @param {string} url - 原始URL
 * @param {UrlPathConfig[]} [configs] - 可选的配置数组，不传则使用默认配置
 * @returns {string} 格式化后的URL
 */
function getSecurityUrl(url, configs = URL_PATH_CONFIGS) {
  if (!url || typeof url !== 'string') {
    return url
  }

  // 先获取配置信息，没有配置，则使用原来的url，不用新的安全url
  const { secretConfig } = getApp().globalData
  if (
    !secretConfig ||
    typeof secretConfig !== 'object' ||
    secretConfig?.appId === '' ||
    secretConfig?.secretKeyPri === '' ||
    secretConfig?.secretKeyPub === ''
  ) {
    return url
  }

  try {
    // 遍历所有配置，检查是否需要处理
    for (const config of configs) {
      try {
        // 检查是否已经包含版本标识
        const versionInPath = new RegExp(`/${config.versionSegment}(/|$|\\?|#)`, 'i')
        if (versionInPath.test(url)) {
          return url
        }

        // 尝试匹配当前配置的模式
        const match = url.match(config.pattern)
        if (match) {
          // 匹配到的分组：
          // match[0]: 完整匹配
          // match[1]: 前缀部分（域名+/api/user/ 或 /api/user/ 或 api/user/）
          // match[2]: user后面的第一个路径段
          // match[3]: 剩余的路径部分（可能为undefined）
          const prefix = match[1] // 如 "https://example.com/api/user/" 或 "/api/user/" 或 "api/user/"
          const firstSegment = match[2] // 如 "profile", "MallCardSetting", "CheckUserByMobileForOBCV2"
          const restPath = match[3] || '' // 如 "/GetForOpenCard", "?param=value", "#anchor"

          // 构建新的URL：在第一个路径段后插入版本段
          return `${prefix}${firstSegment}/${config.versionSegment}${restPath}`
        }
      } catch (error) {
        console.warn('处理URL配置时出错:', error, '配置:', config)
      }
    }
    return url
  } catch (error) {
    console.warn('URL格式化失败:', error, 'URL:', url)
    return url
  }
}

export default {
  getSecurityHeaders,
  getSecurityUrl,
}
