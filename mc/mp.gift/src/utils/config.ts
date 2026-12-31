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
  gift_m_url:'',
}

for (const key in config) {
  config[key] = Object.keys(window?.MallcooAPi || {})?.length ? window.MallcooAPi[`VITE_${key}`] : import.meta.env[`VITE_${key}`]
}

export default config
