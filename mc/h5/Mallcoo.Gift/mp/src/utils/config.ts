const config = {
  // 公共
  local: '',
  upload: '',
  pic: '',
  cookie: '',
  // 业务类
  passport: '',
  coupon: '',
  m: '',
  gift_old: '',
  pay: '',
}

for (const key in config) {
  config[key] = Object.keys(window?.MallcooAPi || {})?.length ? window.MallcooAPi[`VITE_${key}`] : import.meta.env[`VITE_${key}`]
}

export default config
