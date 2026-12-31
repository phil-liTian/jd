/**
 * 针对需要微信公众号openid登录的场景 例如：小白盒（公众号授权登录）专用模块
 * login_Risk 返回 308 时，跳 v/view/getopenid 拉起公众号授权，授权完成后回跳【当前业务页】
 * 并在 URL 上追加 authcode 参数，由 auth.js 检测后携 authCode 静默续登
 */

const common = require('../common.js')

// 内存级冷却：10s 内只允许自动跳转授权一次，到期自动失效，无需任何清除操作。
// 防死循环主防线在 auth.js（授权回跳携 authCode 登录失败时静默处理，不再跳转），此处仅拦截
// 业务页自动登录（如 onShow 静默登录）在短时间内反复发起的授权跳转。
const GET_AUTH_CODE_COOLDOWN = 10 * 1000
let lastJumpAt = 0

// 构建回跳 callbackUrl 时需要剔除的参数：授权回跳的临时标识/凭据，不参与回跳地址还原
const STRIP_KEYS = ['authcode', 'fromWxAuthCode']

/**
 * 当前页面完整 URL：优先取 pageUrl（剔除授权回跳临时参数后还原为原始业务地址），
 * 无 pageUrl 时用 route + options 重建，均无页面栈时降级为首页
 */
function getCurrentPageUrl () {
  const cur = getCurrentPages().pop()
  if (cur?.route) {
    const query = Object.keys(cur.options || {})
      .filter(key => !STRIP_KEYS.includes(key))
      .map(key => `${key}=${cur.options[key]}`)
      .join('&')
    return `/${cur.route}${query ? `?${query}` : ''}`
  }
  return getApp().globalData.homePageUrl
}

/**
 * 跳 v/view/getopenid 拉起公众号授权获取 authCode，授权完成后回跳【当前页】并追加 authcode 参数，
 * 回跳后由 auth.js 的 initialize 检测 authcode + fromWxAuthCode 标识，携 authCode 重新调用 login_Risk：
 * 登录成功则正常走页面回调，失败则静默不处理（不跳登录页、不再跳授权）
 * @returns {boolean} 是否发起跳转；false 表示冷却期内刚跳转过，不再重复跳转
 */
function goGetAuthCode () {
  if (Date.now() - lastJumpAt < GET_AUTH_CODE_COOLDOWN) {
    return false
  }
  lastJumpAt = Date.now()
  const { domain, mallId, goRoutePage: mngHomeUrl } = getApp().globalData
  // fromWxAuthCode=1：标识 308 授权回跳场景
  let callbackUrl = getCurrentPageUrl()
  callbackUrl += `${callbackUrl.includes('?') ? '&' : '?'}fromWxAuthCode=1`
  const getOpenIDUrl = `${domain}v/view/getopenid?mid=${mallId}&callbackUrl=${encodeURIComponent(callbackUrl)}&mng_homeUrl=${encodeURIComponent(mngHomeUrl)}`
  common.goRoutePage(getOpenIDUrl, 'redirectTo', true)
  return true
}

module.exports = {
  goGetAuthCode,
}
