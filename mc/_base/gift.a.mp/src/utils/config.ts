const config = {
  baseApi: '',
  pictureUrl: '',
  baseUrl: '',
  baseLogin: '',
  cookie_domain: '',
  uploadUrl: '',
  coupon_mp_baseUrl: '',
  m_baseUrl: '',
  old_gift_mp_baseUrl: '',
  pay_mp_baseUrl: '',
  contentUrl: '',
  gift_m_url: '',
}

for (const key in config) {
  config[key] = Object.keys(window?.MallcooAPi || {})?.length ? window.MallcooAPi[`VITE_${key}`] : import.meta.env[`VITE_${key}`]
}

const mpBase = config.baseUrl ? config.baseUrl.replace(/\/$/, '') : ''
const mpHost = mpBase.replace(/^https?:\/\//, '')

config.cookie_domain = config.cookie_domain || mpHost
config.baseLogin = `${mpBase}/a/passport/mclogin`
config.baseApi = config.baseUrl + '/api'
config.coupon_mp_baseUrl = config.baseApi + '/a/coupon'
config.pay_mp_baseUrl = config.baseApi + '/a/pay'
config.contentUrl = config.baseApi + '/a/content'
config.gift_m_url  = config.old_gift_mp_baseUrl

export default config
