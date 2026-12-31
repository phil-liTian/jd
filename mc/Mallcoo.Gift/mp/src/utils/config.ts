/*
 * @Author: phil
 * @Date: 2025-09-12 15:58:01
 */
let _window: any = window

let global = _window.config || {}

//测试环境
if (location.href.includes('-t') && _window.config?.mp_t) {
  global = _window.config.mp_t
}

//预发布环境
if (location.href.includes('-p') && _window.config.mp_p) {
  global = _window.config.mp_p
}

//本地环境
if (process.env.NODE_ENV === 'development' && _window.config?.mp_t) {
  global = _window.config.mp_t
  global.baseApi = '/api'
}

//api
const baseApi = _window.config?.baseApi

//站点
const baseUrl = global.baseUrl
const baseLogin = global.loginUrl
const pictureUrl = global.pictureUrl
const cookie_domain = global.domain
const uploadUrl = global.uploadUrl
const coupon_mp_baseUrl = global.coupon_mp_baseUrl
const m_baseUrl = global.m_baseUrl
const old_gift_mp_baseUrl = global.old_gift_mp_baseUrl
const pay_mp_baseUrl = global.pay_mp_baseUrl
export default {
  baseApi,
  pictureUrl,
  baseUrl,
  baseLogin,
  cookie_domain,
  uploadUrl,
  coupon_mp_baseUrl,
  m_baseUrl,
  old_gift_mp_baseUrl,
  pay_mp_baseUrl,
}
