const config = {
  // 公共 (各项目保持统一)
  local: '',
  upload: '',
  pic: '',
  cookie: '',
  track: '',
  mdomain: '',
  download: '',
  // 业务类 (以下为举例，可按规范根据实际情况自行定义)
  coupon: '',
  mpres: '',
  transfer: '',
  user: '',
  plugin: '',
  picdomain:'',
}

for (const key in config) {
  config[key] = Object.keys(window?.MallcooAPi || {})?.length ? window.MallcooAPi[`VITE_${key}`] : import.meta.env[`VITE_${key}`]
}

config.coupon = `${config.local}/a/coupon`
config.user = `${config.local}/a/user/Member/UserInfoDetail?`
config.picdomain = config.pic
export default config