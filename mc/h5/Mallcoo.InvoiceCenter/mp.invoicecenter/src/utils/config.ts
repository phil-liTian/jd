
let baseApi = `${process.env.VUE_APP_LOCAL}api`
//站点
let baseUrl = process.env.VUE_APP_LOCAL
let baseLogin = `${process.env.VUE_APP_LOCAL}a/passport/Login`
let signoutUrl = `${process.env.VUE_APP_LOCAL}a/passport/LoginOut`
let handleUrl = `${process.env.VUE_APP_LOCAL}a/publicpage/service`
let supportUrl = `${process.env.VUE_APP_LOCAL}a/docs/support`
let pictureUrl = `${process.env.VUE_APP_PIC_ROOT}`
let passwordUrl = `${process.env.VUE_APP_LOCAL}a/pmsn`
let cookie_domain = process.env.VUE_APP_COOKIE_DOMAIN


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
}
