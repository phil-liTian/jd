const local = process.env.VUE_APP_local
const mpBase = local.endsWith('/') ? local.slice(0, -1) : local
const mpHost = mpBase.replace(/^https?:\/\//, '')

const config = {
  local,
  mpBase,
  mpHost,
  cookie_domain: process.env.VUE_APP_cookie || mpHost,
  loginUrl: `${mpBase}/a/passport`,
  signoutUrl: `${mpBase}/a/passport/LoginOut`,
  passwordUrl: `${mpBase}/a/pmsn`,
  handleUrl: `${mpBase}/a/publicpage/service`,
  commpageUrl: `${mpBase}/a/commpage`,
  tplIframeSrc: `${mpBase}/a/commpage/message`,
  imgPath: process.env.VUE_APP_pic,
  authConfigApi: `${mpBase}/api/pmsn/frame/authConfig/current`,
  publicPath: process.env.VUE_APP_RESOURCE_PATH + '/mp/js/status.js',
  baseUrl: `//${mpHost}`,
  menuApi: `//${mpHost}`,
  // 兼容 layout/index.vue 原有 propOptions 结构
  propOptions: {
    baseUrl: `//${mpHost}`,
    menuApi: `//${mpHost}`,
    signoutUrl: `${mpBase}/a/passport/LoginOut`,
    passwordUrl: `${mpBase}/a/pmsn`,
    handleUrl: `${mpBase}/a/publicpage/service`,
    imgPath: process.env.VUE_APP_pic,
    authConfigApi: `${mpBase}/api/pmsn/frame/authConfig/current`,
  },
}

export default config
