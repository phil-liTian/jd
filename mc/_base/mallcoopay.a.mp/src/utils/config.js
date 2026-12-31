const config = {
  // 公共 (各项目保持统一)
  local: '',
  upload: '',
  pic: '',
  cookie: '',
  track: '',
  // 业务类 (以下为举例，可按规范根据实际情况自行定义)
  coupon: '',
  transfer: '',
  user: '',
  plugin: '',
}

for (const key in config) {
  config[key] = Object.keys(window?.MallcooAPi || {})?.length ? window.MallcooAPi[`VUE_APP_${key}`] : process.env[`VUE_APP_${key}`]
}

const mpBase = config.local ? config.local.replace(/\/$/, '') : ''
const mpHost = mpBase.replace(/^https?:\/\//, '')

config.mpBase = mpBase
config.mpHost = mpHost
config.cookie = config.cookie || mpHost
config.coupon = mpBase + '/a/coupon'
config.transfer = mpBase + '/a/transfer'
config.user = mpBase + '/a/user'
config.plugin = mpBase + '/a/plugin'

export default config
