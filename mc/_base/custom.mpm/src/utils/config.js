const mpHostUrl = process.env.VUE_APP_MPHost
const mpBase = mpHostUrl.endsWith('/') ? mpHostUrl.slice(0, -1) : mpHostUrl
const mpHost = mpBase.replace(/^https?:\/\//, '')

const config = {
  mpBase,
  mpHost,

  // 从 MPHost 派生 —— 各环境模式一致
  cookie_domain: mpHost,
  loginUrl: `${mpBase}/a/passport`,
  signoutUrl: `${mpBase}/a/passport/LoginOut`,
  passwordUrl: `${mpBase}/a/passport`,
  handleUrl: `${mpBase}/a/publicpage/service`,
  authConfigApi: `${mpBase}/api/pmsn/frame/authConfig/current`,
  downloadCenter: `${mpBase}/a/home/export/mlist`,

  // 所有环境值相同的常量
  customV3: '/api/paas-custom',
  // customV3: '/api/customv3',

  // 仍从 env 读取 —— 各环境值不同
  uploadApi: process.env.VUE_APP_UPLOAD_API,
  picRoot: process.env.VUE_APP_PIC_ROOT,
  videoRoot: process.env.VUE_APP_VIDEO_ROOT,
  auth: '/api/auth',
  baseSysApi: '/api',
}

export default config