const config = {
  local: '',
  pic: '',
  cookie: '',
  m: '',
  mpres: '',
  bi_shshkpmall: '',
  bi_parccentral: '',
}

for (const key in config) {
  config[key] = Object.keys(window?.MallcooAPi || {})?.length ? window.MallcooAPi[`VITE_${key}`] : import.meta.env[`VITE_${key}`]
}

// 路径派生：/a/<sub> 形式的短路径（斜杠 2）从 local 主域名拼接
config.bi = `${config.local}/a/bi`
config.bim = `${config.local}/a/bim`
config.user = `${config.local}/a/user`
config.coupon = `${config.local}/a/coupon`
config.giftbag = `${config.local}/a/giftbag`
config.mp3rdapi = `${config.local}/a/3rdapi`
config.incentive = `${config.local}/a/incentive`
config.ims_old = `${config.local}/a/ims`

config.appBase = '/a/ims'

export default config
