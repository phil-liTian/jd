let propOptions = {
  baseUrl: process.env.VUE_APP_LOCAL_BASE,
  menuApi: process.env.VUE_APP_LOCAL_BASE,
  signoutUrl: process.env.VUE_APP_LOGIN + "/LoginOut",
  passwordUrl: process.env.VUE_APP_LOCAL_BASE + "a/pmsn",
  handleUrl: process.env.VUE_APP_LOCAL_BASE + "/a/publicpage/service",
  imgPath: process.env.VUE_APP_PIC_ROOT,
  authConfigApi: process.env.VUE_APP_AUTHAPI + "/frame/authConfig/current"
};
//本地
if (process.env.NODE_ENV === "development") {
  propOptions = {
    baseUrl: process.env.VUE_APP_LOCAL_BASE,
    menuApi: process.env.VUE_APP_LOCAL_BASE,
    signoutUrl: process.env.VUE_APP_LOGIN + "/LoginOut",
    passwordUrl: process.env.VUE_APP_LOCAL_BASE + "/a/pmsn",
    handleUrl: process.env.VUE_APP_LOCAL_BASE + "/a/publicpage/service",
    imgPath: process.env.VUE_APP_PIC_ROOT,
    authConfigApi: process.env.VUE_APP_AUTHAPI + "/frame/authConfig/current"
  };
}

export default {
  propOptions
};
