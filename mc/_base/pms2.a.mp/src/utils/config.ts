/*
 * @Author: phil
 * @Date: 2026-08-31 18:05:52
 */
//站点基础域名（CM_DOMAIN_MP），其余同域路径在此统一拼接
const baseUrl = process.env.VUE_APP_LOCAL_BASE
const mpBase = baseUrl
const mpHost = mpBase.replace(/^https?:\/\//, '')
const cookie_domain = mpHost

//api（均基于 baseUrl 拼接，无需在 env 中重复声明域名）
const baseApi = baseUrl + process.env.VUE_APP_AUTH_API
const imsApi = baseUrl + '/a/ims'
const pmsApiProxy = baseUrl + '/api/pms'
const aiApi = baseUrl + '/a/aigcstream/mp/aigc'
const gameSrc = baseUrl + '/a/commpage/game'
const couponSrc = baseUrl + '/a/coupon/CVRuleTemp/SelCVRule/ListWhole'

//登录
const baseLogin = mpBase + '/a/passport/Login'
const signoutUrl = mpBase + '/a/passport/LoginOut'
const handleUrl = mpBase + '/a/publicpage/service'

//资源域名
const pictureUrl = process.env.VUE_APP_PIC_ROOT
const uploadApi = process.env.VUE_APP_UPLOAD_API
const mpResPath = process.env.VUE_APP_MPRES_PATH

export default {
  baseUrl,
  mpBase,
  mpHost,
  cookie_domain,
  baseApi,
  imsApi,
  pmsApiProxy,
  aiApi,
  gameSrc,
  couponSrc,
  baseLogin,
  signoutUrl,
  handleUrl,
  pictureUrl,
  uploadApi,
  mpResPath,
}

