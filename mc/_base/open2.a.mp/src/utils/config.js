const local = process.env.VUE_APP_ROOT
const mpBase = local.endsWith('/') ? local.slice(0, -1) : local
const mpHost = mpBase.replace(/^https?:\/\//, '')

const config = {
  local,
  mpBase,
  mpHost,
  cookie_domain: process.env.VUE_APP_COOKIE_DOMAIN || mpHost,
  loginUrl: `${mpBase}/a/passport`,
  signoutUrl: `${mpBase}/a/passport/LoginOut`,
  passwordUrl: `${mpBase}/a/pmsn`,
  handleUrl: `${mpBase}/a/publicpage/service`,
  docPreviewUrl: `${mpBase}/a/console/mdocs/docDetail?docID=`,
  bzlogUrl: `${mpBase}/a/bzlog/BzLog/List?mallID=0&groupID=11`,
  authConfigApi: `${mpBase}/api/pmsn/frame/authConfig/current`,
  imgPath: process.env.VUE_APP_PIC_ROOT,
  uploadUrl: process.env.VUE_APP_UPLOAD_API,
  baseUrl: mpBase,
  // 同主域 MP 派生（dev 走 proxy 保留 env 相对路径，prod 从 mpBase 派生）
  authApi: `${mpBase}/api/pmsn/`,
  openApi: `${mpBase}/api/open`,
  openApiUrl: `${mpBase}/api/open`,
  couponUrl: `${mpBase}/a/coupon`,
  propOptions: {
    baseUrl: mpBase,
    menuApi: '',
    signoutUrl: `${mpBase}/a/passport/LoginOut`,
    passwordUrl: `${mpBase}/a/pmsn`,
    handleUrl: `${mpBase}/a/publicpage/service`,
    imgPath: process.env.VUE_APP_PIC_ROOT,
    authConfigApi: `${mpBase}/api/pmsn/frame/authConfig/current`,
  },
}

export default config