// 每个字段必须填写（3.0私有化不要填写appid,siteid,但groupApp,projectApp必须要有，isHasChangle是true）
// (域名抽离出来目前要视部署不同环境而定，因为有些部署站点域名和站点内的一些链接跳转、api会有不一样)
// 请仔细对照部署站点域名和一些跳转、api的域名是否正确

var SiteHost = '//' + location.hostname

// 风控中心3.0可以完全抽离出来，风控中心2.0云和私有化要注意，有些链接地址、api url和站点域名是不一样的；请仔细配置；
window.midendConfig = {
  baseApi: SiteHost,
  host: SiteHost + '/a/smscenter', // 末尾不需要加'/'
  domain: '.mp.mallcoo.cn', // 清除cookie,
  loginUrl: 'https://passport.mp.mallcoo.cn',
  passportUrl: 'https://pmsn.mp.mallcoo.cn',
  picUrl: 'https://i1.mallcoo.cn',
  thirdApi_mp_domain: 'https://3rdapi.mp.mallcoo.cn/',
  midend_t: {
    baseApi: 'https://mp-t.mallcoo.cn',
    host: SiteHost + '/a/smscenter',
    domain: 'mp-t.mallcoo.cn',
    loginUrl: 'https://passport.mp-t.mallcoo.cn',
    passportUrl: 'https://pmsn.mp-t.mallcoo.cn',
    picUrl: 'https://i1-t.mallcoo.cn',
    thirdApi_mp_domain: 'https://3rdapi.mp-t.mallcoo.cn/',
  },
  midend_p: {
    baseApi: 'https://mp-p.mallcoo.cn',
    host: SiteHost + '/a/smscenter',
    domain: '.mp-p.mallcoo.cn',
    loginUrl: 'https://passport.mp-p.mallcoo.cn',
    passportUrl: 'https://pmsn.mp-p.mallcoo.cn',
    picUrl: 'https://i1-p.mallcoo.cn',
    thirdApi_mp_domain: 'https://3rdapi.mp-p.mallcoo.cn/',
  },
}
