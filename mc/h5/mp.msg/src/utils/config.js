let propOptions = {
  baseUrl: `//${process.env.VUE_APP_OPTIONS_BASE}`,
  menuApi: `//${process.env.VUE_APP_OPTIONS_BASE}`, //本地代理到 //mp-t.mallcoo.cn
  signoutUrl: `//${process.env.VUE_APP_OPTIONS_BASE}/a/passport/LoginOut`,
  passwordUrl: `//${process.env.VUE_APP_OPTIONS_BASE}/a/pmsn`,
  handleUrl: `//${process.env.VUE_APP_OPTIONS_BASE}/a/publicpage/service`,
  imgPath: `${process.env.VUE_APP_pic}`,
  authConfigApi: `https://${process.env.VUE_APP_OPTIONS_BASE}/api/pmsn/frame/authConfig/current`
};
//测试环境
// if (location.href.includes("mp-t")) {
//   propOptions = {
//     baseUrl: "//mp-t.mallcoo.cn",
//     menuApi: "//mp-t.mallcoo.cn", //本地代理到 //mp-t.mallcoo.cn
//     signoutUrl: "//passport.mp-t.mallcoo.cn/LoginOut",
//     passwordUrl: "//pmsn.mp-t.mallcoo.cn",
//     handleUrl: "//mp-t.mallcoo.cn/a/publicpage/service",
//     imgPath: "//i1-t.mallcoo.cn",
//     authConfigApi: "https://mp-t.mallcoo.cn/api/pmsn/frame/authConfig/current"
//   };
// }
// //预发布环境
// if (location.href.includes("mp-p")) {
//   propOptions = {
//     baseUrl: "//mp-p.mallcoo.cn",
//     menuApi: "//mp-p.mallcoo.cn", //本地代理到 //mp-t.mallcoo.cn
//     signoutUrl: "//passport.mp-p.mallcoo.cn/LoginOut",
//     passwordUrl: "//pmsn.mp-p.mallcoo.cn",
//     handleUrl: "//mp-p.mallcoo.cn/a/publicpage/service",
//     imgPath: "//i1-p.mallcoo.cn",
//     authConfigApi: "https://mp-p.mallcoo.cn/api/pmsn/frame/authConfig/current"
//   };
// }
//本地
// if (process.env.NODE_ENV === "development") {
//   propOptions = {
//     baseUrl: "//mp-t.mallcoo.cn",
//     menuApi: "", //本地代理到 //mp-t.mallcoo.cn
//     signoutUrl: "//passport.mp-t.mallcoo.cn/LoginOut",
//     passwordUrl: "//pmsn.mp-t.mallcoo.cn",
//     handleUrl: "//mp-t.mallcoo.cn/a/publicpage/service",
//     imgPath: "//i1-t.mallcoo.cn",
//     authConfigApi: "https://mp-t.mallcoo.cn/api/pmsn/frame/authConfig/current"
//   };
// }

export default {
  propOptions
};
