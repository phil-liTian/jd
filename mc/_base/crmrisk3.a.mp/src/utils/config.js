const local = process.env.VUE_APP_local;
const mpBase = local.endsWith('/') ? local.slice(0, -1) : local;
const mpHost = mpBase.replace(/^https?:\/\//, '');

const config = {
  local,
  mpBase,
  mpHost,
  login: `${mpBase}/a/passport`,
  signoutUrl: `${mpBase}/a/passport/LoginOut`,
  passwordUrl: `${mpBase}/a/passport`,
  handleUrl: `${mpBase}/a/publicpage/service`,
  authConfigApi: `${mpBase}/api/pmsn/frame/authConfig/current`,

  // 派生自 VUE_APP_local，无需在 env 中重复定义
  authConfig: mpBase,
  pmsnLocal: `${mpBase}/api/pmsn`,

  // 路径常量，两端相同，无需在 env 中定义
  baseApi: '/api',

  // dev proxy 路径 / prod 由 window.MallcooApi 接管，硬编码即可
  baseApiFn: '/api/crm3',
  baseApiPmsn: '/api/pmsn',
  baseApiRisk: '/api/crmrisk3',

  // 各环境独立的变量，仍从 env 读取
  picRoot: process.env.VUE_APP_PIC_ROOT,
  uploadApi: process.env.VUE_APP_UPLOAD_API,
  mpresPath: process.env.VUE_APP_MPRES_PATH,
  usercenterDomain: process.env.VUE_APP_USERCENTER_DOMAIN,
};

export default config;