//api
let baseApi = process.env.VUE_APP_LOCAL + process.env.VUE_APP_AUTH_API

//站点
let baseUrl = process.env.VUE_APP_LOCAL_BASE
let baseLogin = process.env.VUE_APP_LOGIN + '/Login'
let signoutUrl = process.env.VUE_APP_LOGIN + '/LoginOut'
let handleUrl = process.env.VUE_APP_BASE_SERVICE
let supportUrl = process.env.VUE_APP_SUPPORT
let pictureUrl = process.env.VUE_APP_PIC_ROOT
let passwordUrl = process.env.VUE_APP_PASSWORD
let cookie_domain = process.env.VUE_APP_COOKIE_DOMAIN
let aiApi = process.env.VUE_APP_AI_API
let interceptApi = process.env.VUE_APP_Intercept_API

export default {
  baseApi,
  pictureUrl,
  baseUrl,
  baseLogin,
  signoutUrl,
  handleUrl,
  supportUrl,
  passwordUrl,
  cookie_domain,
  aiApi,
  interceptApi,
}
