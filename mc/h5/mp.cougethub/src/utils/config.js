let propOptions = {
  baseUrl: `//${process.env.VUE_APP_OPTIONS_BASE}`,
  menuApi: `//${process.env.VUE_APP_OPTIONS_BASE}`, //本地代理到 //mp-t.mallcoo.cn
  signoutUrl: `//${process.env.VUE_APP_OPTIONS_BASE}/a/passport/LoginOut`,
  passwordUrl: `//${process.env.VUE_APP_OPTIONS_BASE}/a/pmsn`,
  handleUrl: `//${process.env.VUE_APP_OPTIONS_BASE}/a/publicpage/service`,
  imgPath: `${process.env.VUE_APP_pic}`,
  authConfigApi: `https://${process.env.VUE_APP_OPTIONS_BASE}/api/pmsn/frame/authConfig/current`
};

export default {
  propOptions
};
