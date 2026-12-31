const config = {
  local: '',
  pic: '',
  cookie: '',
  m: '',
  bi: '',
  bim: '',
  user: '',
  coupon: '',
  mp3rdapi: '',
  incentive: '',
  mpres: '',
  ims_old: '',
  bi_shshkpmall: '',
  bi_spl_analysis: '',
  bi_parccentral: '',
}

for (const key in config) {
  config[key] = Object.keys(window?.MallcooAPi || {})?.length ? window.MallcooAPi[`VITE_${key}`] : import.meta.env[`VITE_${key}`]
}

config.appBase = '/a/ims'

export default config
