const local = process.env.VUE_APP_LOCAL_BASE || ''
const mpBase = local.endsWith('/') ? local.slice(0, -1) : local
const mpHost = mpBase.replace(/^https?:\/\//, '')

const config = {
  local,
  mpBase,
  mpHost,
  cookie_domain: process.env.VUE_APP_COOKIE_DOMAIN || mpHost,
  imgPath: process.env.VUE_APP_PIC_ROOT,
  uploadUrl: process.env.VUE_APP_UPLOAD_API,
  loginUrl: `${mpBase}/a/passport`,
  signoutUrl: `${mpBase}/a/passport/LoginOut`,
  passwordUrl: `${mpBase}/a/pmsn`,
  handleUrl: `${mpBase}/a/publicpage/service`,
  commpageUrl: `${mpBase}/a/commpage`,
  authConfigApi: `${mpBase}/api/pmsn/frame/authConfig/current`,
  logoutUrl: `${mpBase}/api/passport/home/logout`,
  // 插件域名与主域相同，从 mpBase 派生（对应 .env.production VUE_APP_MALL_PLUGIN_URL）
  pluginUrl: process.env.VUE_APP_MALL_PLUGIN_URL || `${mpBase}/a/plugin/`,
  publicPath: process.env.VUE_APP_PUBLIC_PATH,
  baseUrl: mpBase,
  // 同主域 API 派生（dev 走 proxy 用 env 相对路径，prod 从 mpBase 派生）
  authApi: process.env.VUE_APP_AUTHAPI || `${mpBase}/api/pmsn`,
  pmsApi: process.env.VUE_APP_PMSAPI || `${mpBase}/api/pms`,
  propOptions: {
    baseUrl: mpBase,
    menuApi: mpBase,
    signoutUrl: `${mpBase}/a/passport/LoginOut`,
    passwordUrl: `${mpBase}/a/pmsn`,
    handleUrl: `${mpBase}/a/publicpage/service`,
    imgPath: process.env.VUE_APP_PIC_ROOT,
    authConfigApi: `${mpBase}/api/pmsn/frame/authConfig/current`,
  },
}

export default config
