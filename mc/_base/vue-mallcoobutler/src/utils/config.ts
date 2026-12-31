const config = {
  // 公共 (各项目保持统一)
  local: '',
  mDomain: '',
  m2Domain: '',
  upload: '',
  pic: '',
  cookie: '',
  track: '',
  // 业务类 (以下为举例，可按规范根据实际情况自行定义)
  coupon: '',
  mpres: '',
  transfer: '',
  user: '',
  plugin: '',
  pay: '',
  // 配置类
  appId: '', // 公众号appId
  component_appid: '', // 三方应用的appId
}

for (const key in config) {
  config[key] = Object.keys(window?.MallcooAPi || {})?.length ? window.MallcooAPi[`VITE_${key}`] : import.meta.env[`VITE_${key}`]
}

export default config
