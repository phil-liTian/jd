/**
 * 同盾设备指纹统一工具层（多端）
 * docs: https://cn-doc.trustdecision.com/reference/terminal
 *
 * 目标：对齐微信端 tdSdk.getTdTerminalInfo 的调用契约，
 * 统一各端（H5 / 微信公众号 / 支付宝小程序 / 云闪付）获取 black_box 的入口。
 *
 * 设计要点：
 * 1. 统一 API：对外只暴露 getTdTerminalInfo(page)，返回 Promise<{ black_box }>。
 * 2. 环境降级：SDK 未放置、插件未申请、初始化/采集异常时，一律返回 {}（空对象），
 *    保证业务侧 getTdVerifyData 拿到空 header，不阻塞主流程。
 * 3. 只初始化一次：init 幂等，避免重复注入。
 */

// 同盾配置（与微信端 secretConfig 对齐）
const TD_CONFIG = {
  partner: 'mallcoo',
  appName: 'eb1c3a2d03b34a5f81afe79084abe2b7',
  channel: 'mallcoo_mini',
  alipayPluginAppId: '2021003160688029',
}

// 官方统一 uni-app SDK，预留 import 路径（用户放置 TrustDevice 目录后可用）
let TrustDevice = null
try {
  // eslint-disable-next-line
  TrustDevice = require('@/libs/utils/extra_library/TrustDevice/index.js')
  TrustDevice = (TrustDevice && TrustDevice.default) || TrustDevice
} catch (e) {
  TrustDevice = null
}

let inited = false
let initError = false

/**
 * 初始化同盾 SDK（幂等）。
 * 建议在用户同意隐私协议后调用一次；这里做懒初始化兜底。
 */
function ensureInit() {
  if (inited || initError) return
  if (!TrustDevice || typeof TrustDevice.init !== 'function') {
    initError = true
    return
  }
  try {
    const options = {
      partner: TD_CONFIG.partner,
      appName: TD_CONFIG.appName,
      channel: TD_CONFIG.channel,
    }
    // #ifdef H5
    // H5 需配置 h5fmUrl（同盾私有化/公有云地址，按实际环境填写）
    options.web = {
      h5fmUrl: 'https://static.trustdecision.com/tdfp/cn/b36175fed92618ecfa542373fbaed60b/fm.js',
    }
    // #endif
    // #ifdef MP-ALIPAY
    options['mp-alipay'] = {
      channel: TD_CONFIG.channel,
      pluginAppId: TD_CONFIG.alipayPluginAppId,
    }
    // #endif
    // #ifdef MP-WEIXIN
    options['mp-weixin'] = {
      channel: TD_CONFIG.channel,
    }
    // #endif
    TrustDevice.init(options)
    inited = true
  } catch (e) {
    initError = true
  }
}

/**
 * 获取同盾终端信息（black_box）。
 * @param {Object} page 当前页面/组件实例（部分端采集需要），可为空
 * @returns {Promise<{black_box?: string}>} 失败返回 {}
 */
function getTdTerminalInfo(page) {
  return new Promise((resolve) => {
    try {
      ensureInit()
      if (!TrustDevice || initError || typeof TrustDevice.getBlackBoxPromise !== 'function') {
        return resolve({})
      }
      // 超时兜底：避免同盾采集卡住业务提交
      let settled = false
      const timer = setTimeout(() => {
        if (!settled) {
          settled = true
          resolve({})
        }
      }, 3000)

      TrustDevice.getBlackBoxPromise({
        page,
        openid: '',
        unionid: '',
        getInfoType: 1, // 优先取缓存
      })
        .then((res) => {
          if (settled) return
          settled = true
          clearTimeout(timer)
          const blackBox = res || ''
          if (blackBox && typeof blackBox === 'string') {
            resolve({ black_box: blackBox })
          } else {
            resolve({})
          }
        })
        .catch(() => {
          if (settled) return
          settled = true
          clearTimeout(timer)
          resolve({})
        })
    } catch (e) {
      resolve({})
    }
  })
}

/**
 * 组装带同盾 black_box 的请求头参数（对齐业务侧 getTdVerifyData）。
 * @param {Object} page 页面/组件实例
 * @returns {Promise<{header?: {'TD-Requested-BlackBox': string}}>}
 */
function getTdVerifyData(page) {
  return new Promise(async (resolve) => {
    const res = await getTdTerminalInfo(page)
    let data = {}
    if (res && res.black_box) {
      data = {
        header: {
          'TD-Requested-BlackBox': res.black_box,
        },
      }
    }
    resolve(data)
  })
}

export default {
  ensureInit,
  getTdTerminalInfo,
  getTdVerifyData,
}
export { ensureInit, getTdTerminalInfo, getTdVerifyData }
