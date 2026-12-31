/**
 * 落地页(land)进入拦截器
 * 统一管理各类特殊入口参数的拦截处理（如微信商圈积分消息卡片等）
 * 后续有类似拦截需求，只需调用 registerInterceptor 注册即可
 */
const common = require('../../utils/common.js')

/**
 * 已注册的拦截器集合
 */
const interceptors = []

/**
 * 注册一个落地页拦截器
 * @param {Object} interceptor
 * @param {Function} interceptor.match (options) => boolean 是否命中该拦截器
 * @param {Function} interceptor.handler (options) => Promise<boolean> 处理逻辑，返回 true 表示已处理，终止后续落地流程
 */
function registerInterceptor (interceptor) {
  interceptors.push(interceptor)
}

/**
 * 依次执行已注册的拦截器，命中且处理成功则中断后续落地流程
 * 单个拦截器抛异常时不中断整体流程，降级继续走默认落地逻辑
 * @param {Object} options 页面 onLoad 参数
 * @returns {Promise<boolean>} 是否已被拦截处理
 */
async function runLandInterceptors (options = {}) {
  for (const interceptor of interceptors) {
    if (typeof interceptor.match === 'function' && !interceptor.match(options)) {
      continue
    }
    let handled = false
    try {
      handled = await interceptor.handler(options)
    } catch (e) {
      const errMsg = e && e.message ? e.message : JSON.stringify(e)
      common.logError(`land-interceptor error:${errMsg}`, 1)
    }
    if (handled) {
      return true
    }
  }
  return false
}

/**
 * 微信商圈积分消息卡片进入小程序（小白盒）
 * 示例: pages/index/index?from=wxpay_csb_msg&from_mid=xxx&auth_scene=WXPAY_CIRCLE_SCAN_BOX&transaction_id=xxx&mchid=xxx
 * 参数说明：
 * from: 固定值 wxpay_csb_msg，表示从微信商圈积分消息卡片进入
 * from_mid: 可选，来源商场ID，如果不传则使用当前商场ID
 * mchid: 必传，商户商圈ID
 * auth_scene: 可选，授权场景值
 * transaction_id: 可选，交易ID
 */
registerInterceptor({
  match (options) {
    return options?.from === 'wxpay_csb_msg'
  },
  async handler (options) {
    let mid = ''
    const { from_mid, auth_scene, transaction_id, mchid } = options

    if (from_mid) {
      mid = from_mid
    } else {
      mid = getApp().globalData.mallId
    }

    const query = []
    if (auth_scene) query.push(`auth_scene=${auth_scene}`)
    if (transaction_id) query.push(`transaction_id=${transaction_id}`)
    if (mchid) query.push(`mchid=${mchid}`)

    // 积分页面
    const targetUrl = `${getApp().globalData.domain}a/home/${mid}/general/wxBusinessCircle${query.length ? `?${query.join('&')}` : ''}`
    getApp().globalData.notSwitchMallByLocation = true

    // 指定了商场且与当前不同，先切换商场（超时保护，避免 switchMall 未回调导致卡死）
    if (from_mid && +from_mid !== +getApp().globalData.mallId) {
      getApp().setMallId(mid)
      common.setCookie('selectMallId', mid)
      await new Promise(resolve => {
        const timer = setTimeout(resolve, 8000)
        common.switchMall(() => {
          clearTimeout(timer)
          resolve()
        }, targetUrl)
      })
    }
    common.saSetUtmData(targetUrl)
    common.goRoutePage(targetUrl, 'reLaunch')
    return true
  },
})

/**
 * 微信便捷停车（微信支付停车通知消息卡片进入）
 * 示例: pages/index/index?parking_id=1&plate_number=粤B88888&from=vehicle_parking_order&from_mid=10008&wxp_source=wxp_parking&wxp_token=xxx
 * 参数：
 *  parking_id        停车场ID（必填）
 *  plate_number      车牌号（必填）
 *  from              来源标识（必填）
 *  from_mid          商场ID（必填，5位数字）
 *  wxp_source        来源标识（选填）
 *  wxp_token         来源标识（选填）
 */
registerInterceptor({
  match (options) {
    return options?.from === 'vehicle_parking_order'
  },
  async handler (options) {
    const pid = options.parking_id || ''
    const plate = options.plate_number || ''
    const wxp_token = options.wxp_token || ''
    const mid = options.from_mid || ''
    const from = options.from || ''

    if (!mid || !pid || !plate) return false

    const query = []
    if (pid) query.push(`pid=${pid}`)
    if (plate) query.push(`plate=${encodeURIComponent(plate)}`)
    if (wxp_token) query.push(`wxp_token=${encodeURIComponent(wxp_token)}`)
    if (from) query.push(`from=${from}`)

    // 停车费详情页
    const targetUrl = `${getApp().globalData.domain}a/parking/${mid}/ParkFee/FeeDetails${query.length ? `?${query.join('&')}` : ''}`
    getApp().globalData.notSwitchMallByLocation = true

    // 指定了商场且与当前不同，先切换商场
    if (+mid !== +getApp().globalData.mallId) {
      getApp().setMallId(mid)
      common.setCookie('selectMallId', mid)
      await new Promise(resolve => {
        common.switchMall(resolve, targetUrl)
      })
    }
    common.saSetUtmData(targetUrl)
    common.goRoutePage(targetUrl, 'reLaunch')
    return true
  },
})

module.exports = {
  registerInterceptor,
  runLandInterceptors,
}
