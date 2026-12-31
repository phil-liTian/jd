// 每个字段必须填写
// 请仔细对照部署站点域名和一些跳转、api的域名是否正确

var SiteHost = '//' + location.hostname
window.midendConfig = {
  baseUrl: 'https://mp.mallcoo.cn',
  baseApi: 'https://mp.mallcoo.cn/api',
  loginUrl: 'https://passport.mp.mallcoo.cn/Login',
  passwordUrl: 'https://pmsn.mp.mallcoo.cn',
  uploadApi: 'https://upload.mallcoo.cn',
  pictureUrl: 'https://i1.mallcoo.cn',
  domain: 'mp.mallcoo.cn',
  mpPath: '/a/mdocs',

  midend_t: {
    baseUrl: 'https://mp-t.mallcoo.cn',
    baseApi: 'https://mp-t.mallcoo.cn/api',
    loginUrl: 'https://passport.mp-t.mallcoo.cn/Login',
    passwordUrl: 'https://pmsn.mp-t.mallcoo.cn',
    domain: 'mp-t.mallcoo.cn',
  },
}
