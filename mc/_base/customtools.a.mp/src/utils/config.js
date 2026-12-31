const local = process.env.VUE_APP_LOCAL
const mpBase = local.endsWith('/') ? local.slice(0, -1) : local
const mpHost = mpBase.replace(/^https?:\/\//, '')

const trdapiMPHost = process.env.VUE_APP_TRDAPI_MPHost || ''
const trdapiBase = trdapiMPHost.endsWith('/') ? trdapiMPHost : `${trdapiMPHost}/`

const config = {
  mpBase,
  mpHost,
  cookie_domain: mpHost,
  loginUrl: `${mpBase}/a/passport`,
  signoutUrl: `${mpBase}/a/passport/LoginOut`,
  passwordUrl: `${mpBase}/a/pmsn`,
  handleUrl: `${mpBase}/a/publicpage/service`,
  customToolsApi: '/api/customtools',
  authApi: '/api/auth',
  downloadCenter: `${mpBase}/Export/ExportExcelList`,
  trdapiMPHost: `${mpBase}/a/3rdapi/`,
  // trdapiMPHost: trdapiBase,
}

export default config
