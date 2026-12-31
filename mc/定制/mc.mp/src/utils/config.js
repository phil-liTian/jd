const root = process.env.VUE_APP_ROOT
const mpBase = root.endsWith('/') ? root.slice(0, -1) : root
const mpHost = mpBase.replace(/^https?:\/\//, '')
const mpAdminPrefix = (process.env.VUE_APP_MP_ADMIN_PREFIX || '/a/mp').replace(/\/$/, '')
const mpAdminUrl = `${mpBase}${mpAdminPrefix.startsWith('/') ? mpAdminPrefix : `/${mpAdminPrefix}`}`

const config = {
  mpBase,
  mpHost,
  cookie_domain: mpHost,
  loginUrl: `${mpBase}/a/passport`,
  signoutUrl: `${mpBase}/a/passport/LoginOut`,
  passwordUrl: `${mpBase}/a/pmsn`,
  handleUrl: `${mpBase}/a/publicpage/service`,
  authConfigApi: `${mpBase}/api/pmsn/frame/authConfig/current`,
  mpApi: `${mpBase}/api/home/`,
  pmsnApi: `${mpBase}/api/pmsn/`,
  pmsApi: `${mpBase}/api/pms/`,
  surveyApi: `${mpBase}/api/wenjuan/`,
  commpage: `${mpBase}/a/commpage`,
  iframeGameSrc: `${mpBase}/a/commpage/game`,
  iframeCouponSrc: `${mpBase}/a/coupon/CVRuleTemp/SelCVRule/ListWhole`,
  pmsProxy: `${mpBase}/a/pms/`,
  mpAdminUrl,
}

export default config
