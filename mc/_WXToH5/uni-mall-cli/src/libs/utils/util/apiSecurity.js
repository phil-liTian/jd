import store from '@/store'
import CryptoJS from 'crypto-js'

/**
 * 生成唯一Nonce（与前端generateUniqueNonce方法保持一致）
 * 保证在AppId+MallID下的唯一性，避免重复影响业务流程
 * @param {string} appId - 应用标识
 * @param {number} mallId - 商场ID
 * @returns {string} 32位唯一随机数
 */
function generateUniqueNonce(appId, mallId) {
  // 时间戳 + 随机数 + AppId + MallId 确保唯一性
  const timestamp = Date.now()
  const randomPart = Math.random().toString(36).substring(2, 15)
  const appPart = appId.length >= 3 ? appId.substring(0, 3) : appId.padEnd(3, '0')
  const mallPart = mallId.toString().padStart(6, '0').substring(0, 6)

  // 组合并生成32位Nonce
  const combined = `${timestamp}_${randomPart}_${appPart}_${mallPart}`
  const hash = CryptoJS.SHA256(combined).toString()

  return hash.substring(0, 32)
}

/**
 * 获取请求头参数
 * @returns {Object} 请求头参数对象
 */
function getSecurityHeaders() {
  // 1. 获取配置信息
  const mallId = store.getters.mid
  const appId = process.env.VUE_APP_SECRETAPPID
  const secretKeyPub = process.env.VUE_APP_SECRETKEYPUB
  const secretKeyPri = process.env.VUE_APP_SECRETKEYPRI

  // 2. 生成基础参数
  const timestamp = Math.floor(Date.now() / 1000) // 时间戳（秒）
  const nonce = generateUniqueNonce(appId, mallId)

  // 3. 构建待签名字符串
  const signString = `appId=${appId}&t=${timestamp}&n=${nonce}`

  // 4. 使用HMAC-SHA256生成签名
  const signature = CryptoJS.HmacSHA256(signString, secretKeyPri).toString()

  if (!appId || !secretKeyPub || !secretKeyPri) {
    // console.warn('请在环境变量中配置 SECRETKEYPUB 和 SECRETKEYPRI')
    return {
      headers: {},
    }
  } else {
    return {
      headers: {
        'mc-sec-ap': appId, // APPID（APPID）
        'mc-sec-t': timestamp.toString(), // 请求时间戳（Timestamp）
        'mc-sec-n': nonce, // 唯一随机数（Nonce）
        'mc-sec-sg': signature, // 接口签名（Signature）
        'mc-sec-v': secretKeyPub, // 公钥
      }
    }
  }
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
  const appId = process.env.VUE_APP_SECRETAPPID
  const secretKeyPub = process.env.VUE_APP_SECRETKEYPUB
  const secretKeyPri = process.env.VUE_APP_SECRETKEYPRI

  if (!url || typeof url !== 'string' || !appId || !secretKeyPub || !secretKeyPri) {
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
