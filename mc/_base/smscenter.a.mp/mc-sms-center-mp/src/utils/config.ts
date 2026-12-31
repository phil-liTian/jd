/*
 * @Author: phil
 * @Date: 2026-09-02 19:35:05
 */
//站点
const local = process.env.VUE_APP_local || ''
const mpBase = local.endsWith('/') ? local.slice(0, -1) : local
const mpHost = mpBase.replace(/^https?:\/\//, '')

// 以下 URL 基于 mpBase（VUE_APP_local，即 ${CM_DOMAIN_MP}）派生，
// 不在 .env 中重复定义，统一在此处处理
const config = {
  local,
  mpBase,
  mpHost,
  baseApi: mpBase,
  host: `${mpBase}/a/smscenter`,
  // cookie 域，默认使用 mpHost 前加点
  domain: process.env.VUE_APP_cookie || `.${mpHost}`,
  loginUrl: process.env.VUE_APP_loginUrl || `${mpBase}/a/passport`,
  passportUrl: process.env.VUE_APP_passportUrl || `${mpBase}/a/pmsn`,
  picUrl: process.env.VUE_APP_pic || '',
  // 老版本 3rd 域名，默认从 mpBase 派生
  thirdApi_mp_domain: process.env.VUE_APP_3RDAPIMP || `${mpBase}/a/3rdapi`,
  tracingUrl: process.env.VUE_APP_tracing || '',
  // 以下均基于 mpBase 派生
  trackUrl: process.env.VUE_APP_track || `${mpBase}/a/track`,
  couponUrl: process.env.VUE_APP_coupon || `${mpBase}/a/coupon`,
  transferUrl: process.env.VUE_APP_transfer || `${mpBase}/a/transfer`,
  userUrl: process.env.VUE_APP_user || `${mpBase}/a/user`,
  pluginUrl: process.env.VUE_APP_plugin || `${mpBase}/a/plugin`,
}

export default config