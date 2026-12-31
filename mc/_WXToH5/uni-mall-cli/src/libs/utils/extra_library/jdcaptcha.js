/**
 * 京东云图形验证码 SDK 统一管理模块
 *
 * 背景:京东云 SDK 的 JdCaptcha() 是工厂函数,每次调用都会返回一个新的实例,
 * 每个实例各自维护自己的 DOM。若多个组件各自持有私有实例并分别 create,
 * 会导致:取消验证后 DOM 残留、下一次验证误删上一次的 DOM。
 *
 * 解决方案:全局共享同一个实例(单例),并用 Promise 缓存做并发去重,
 * 让 mc-jdcode / mc-risk-pop 等所有组件都复用同一个 instance。
 *
 * 注意:该模块仅在 H5 端有效,非 H5 端不支持京东 Web SDK,请由调用方自行降级。
 */

const SDK_SCRIPTS = ['https://apps.bdimg.com/libs/jquery/1.9.1/jquery.js', 'https://captcha-api-global.jdcloud.com/home/requireCaptcha.js']

// 全局唯一实例缓存(挂在 window 上,保证跨组件、跨模块实例唯一)
const INSTANCE_KEY = '__jdCaptchaInstance'
const INSTANCE_PROMISE_KEY = '__jdCaptchaInstancePromise'

// 获取 SDK 实例创建的超时时间(ms),避免回调不触发导致永久 pending
const INSTANCE_TIMEOUT = 10000

/**
 * 判断 SDK 是否已加载完成
 * @returns {boolean}
 */
export function isSdkLoaded() {
  return typeof window !== 'undefined' && typeof window.captchaLoadJS === 'function'
}

/**
 * 动态加载单个 SDK 脚本
 * @param {string} url
 * @returns {Promise<void>}
 */
function loadScript(url) {
  return new Promise((resolve, reject) => {
    if (isSdkLoaded()) {
      resolve()
      return
    }
    const script = document.createElement('script')
    script.src = url
    script.async = true
    script.onload = resolve
    script.onerror = reject
    document.head.appendChild(script)
  })
}

/**
 * 加载京东云验证码 SDK(jquery + requireCaptcha.js)
 * 幂等:已加载则直接返回。
 * @returns {Promise<void>}
 */
export function loadSdk() {
  if (isSdkLoaded()) {
    return Promise.resolve()
  }
  return Promise.all(SDK_SCRIPTS.map((url) => loadScript(url))).then(() => {})
}

/**
 * 获取全局共享的京东云验证码实例
 * 多个组件调用时复用同一个 instance,避免多实例导致的 DOM 残留问题。
 *
 * @param {Object} params
 * @param {string} params.sessionId
 * @param {string|number} params.appId
 * @returns {Promise<Object|null>} 返回共享实例,失败或非 H5 时返回 null
 */
export function getSharedInstance({ sessionId, appId } = {}) {
  return new Promise((resolve) => {
    if (typeof window === 'undefined' || !isSdkLoaded()) {
      resolve(null)
      return
    }

    // 已存在全局实例,直接复用
    if (window[INSTANCE_KEY]) {
      resolve(window[INSTANCE_KEY])
      return
    }

    // 存在正在创建的 Promise,复用同一个创建过程,避免并发时创建多个
    if (window[INSTANCE_PROMISE_KEY]) {
      window[INSTANCE_PROMISE_KEY].then(resolve).catch(() => resolve(null))
      return
    }

    window[INSTANCE_PROMISE_KEY] = new Promise((res, rej) => {
      const timer = setTimeout(() => {
        window[INSTANCE_PROMISE_KEY] = null
        rej(new Error('captchaLoadJS timeout'))
      }, INSTANCE_TIMEOUT)

      window.captchaLoadJS({ sessionId, appId }, (obj) => {
        clearTimeout(timer)
        window[INSTANCE_KEY] = obj
        res(obj)
      })
    })

    window[INSTANCE_PROMISE_KEY].then(resolve).catch(() => resolve(null))
  })
}

/**
 * 使用共享实例执行一次验证码 create。
 * 内部保证实例唯一,每次传入最新回调。
 *
 * @param {Object} options
 * @param {string} options.sessionId
 * @param {string|number} options.appId
 * @param {Function} [options.onSuccess]
 * @param {Function} [options.onFailure]
 * @param {Function} [options.onCancel]
 * @returns {Promise<Object|null>} 返回使用的共享实例(便于调用方缓存),失败返回 null
 */
export async function runCaptcha({ sessionId, appId, onSuccess, onFailure, onCancel } = {}) {
  const instance = await getSharedInstance({ sessionId, appId })
  if (!instance) {
    return null
  }
  instance.create({
    sessionId,
    onSuccess,
    onFailure,
    onCancel,
  })
  return instance
}

export default {
  isSdkLoaded,
  loadSdk,
  getSharedInstance,
  runCaptcha,
}