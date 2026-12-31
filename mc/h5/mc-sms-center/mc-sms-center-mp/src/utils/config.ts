//站点
let baseApi = process.env.VUE_APP_local
let host = process.env.VUE_APP_local + '/a/smscenter'
let domain = process.env.VUE_APP_cookie
let loginUrl = process.env.VUE_APP_loginUrl
let passportUrl = process.env.VUE_APP_passportUrl
let picUrl = process.env.VUE_APP_pic
let thirdApi_mp_domain = process.env.VUE_APP_3RDAPIMP


export default {
  baseApi,
  host,
  domain,
  loginUrl,
  passportUrl,
  picUrl,
  thirdApi_mp_domain
}
