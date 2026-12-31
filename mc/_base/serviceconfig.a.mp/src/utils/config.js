const local = process.env.VUE_APP_LOCAL || ''
const mpBase = local.endsWith('/') ? local.slice(0, -1) : local
const mpHost = mpBase.replace(/^https?:\/\//, '')

const config = {
  local,
  mpBase,
  mpHost,
  cookie_domain: process.env.VUE_APP_COOKIE_DOMAIN || mpHost,
  imgPath: process.env.VUE_APP_PIC_ROOT,
  uploadUrl: process.env.VUE_APP_UPLOAD_API,
  userLocal: `${mpBase}/a/user`,
  baseSysApi: process.env.VUE_APP_BASE_SYSAPI || '',
  businessApi: process.env.VUE_APP_BUSINESS_API || '',
  netBusinessApi: process.env.VUE_APP_NET_BUSINESS_API || '',
  baseApi: process.env.VUE_APP_BASE_API || '',
  loginUrl: `${mpBase}/a/passport`,
  signoutUrl: `${mpBase}/a/passport/LoginOut`,
  passwordUrl: `${mpBase}/a/pmsn`,
  handleUrl: `${mpBase}/a/publicpage/service`,
  commpageUrl: `${mpBase}/a/commpage`,
  couponUrl: `${mpBase}/a/coupon`,
  liteappUrl: `${mpBase}/a/liteapp/`,
  publicPath: process.env.VUE_APP_PUBLIC_PATH,
  wxcardProductUrl: `${mpBase}/a/mdocs/Support/Detail?docType=1&docID=1322`,
  unionpayScanApplyUrl: `${mpBase}/a/mdocs/support/detail?docType=1&docID=1192`,
  baseUrl: mpBase,
  propOptions: {
    baseUrl: mpBase,
    signoutUrl: `${mpBase}/a/passport/LoginOut`,
    passwordUrl: `${mpBase}/a/pmsn`,
    handleUrl: `${mpBase}/a/publicpage/service`,
    imgPath: process.env.VUE_APP_PIC_ROOT,
  },
}

export default config
