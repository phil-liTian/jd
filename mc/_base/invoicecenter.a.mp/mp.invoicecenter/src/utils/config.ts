
const local = process.env.VUE_APP_LOCAL
const mpBase = local.endsWith('/') ? local.slice(0, -1) : local
const mpHost = mpBase.replace(/^https?:\/\//, '')

let baseApi = `${mpBase}/api`
let baseUrl = local
let baseLogin = `${mpBase}/a/passport/Login`
let signoutUrl = `${mpBase}/a/passport/LoginOut`
let handleUrl = `${mpBase}/a/publicpage/service`
let supportUrl = `${mpBase}/a/docs/support`
let pictureUrl = process.env.VUE_APP_PIC_ROOT
let passwordUrl = `${mpBase}/a/pmsn`
let cookie_domain = mpHost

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
