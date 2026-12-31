// 请仔细对照部署站点域名和一些跳转、api的域名是否正确

let SiteHost = '//' + location.host
window.envConfig = {
  projectEnv: '',
  baseUrl: SiteHost,
  baseApi: '//mp.mallcoo.cn/api',
  domain: '.mp.mallcoo.cn', // 清除cookie,
  accountEditpwd: 'https://mp.mallcoo.cn/a/pmsn/account/editpwd', // 修改密码
  loginUrl: 'https://mp.mallcoo.cn/a/passport/login', // 登录
  pictureUrl: 'https://i1.mallcoo.cn',
  // 其它站点域名
  bimurl: '//mp.mallcoo.cn/a/bim', // bim 域名
  mpurl: 'https://mp.mallcoo.cn',
  upload: 'https://upload3.mallcoo.cn/',

  mp_t: {
    baseUrl: SiteHost,
    baseApi: '//mp-t.mallcoo.cn/api',
    domain: '.mp-t.mallcoo.cn', // 清除cookie,
    accountEditpwd: 'https://mp-t.mallcoo.cn/a/pmsn/account/editpwd', // 修改密码
    loginUrl: 'https://mp-t.mallcoo.cn/a/passport/login', // 登录
    pictureUrl: 'https://i1-t.mallcoo.cn',
    bimurl: '//mp-t.mallcoo.cn/a/bim', // bim 域名
    mpurl: 'https://mp-t.mallcoo.cn',
    upload: 'https://upload3-t.mallcoo.cn/',
  },
  mp_p: {
    baseUrl: SiteHost,
    baseApi: '//mp-p.mallcoo.cn/api',
    domain: '.mp-p.mallcoo.cn', // 清除cookie,
    accountEditpwd: 'https://mp-p.mallcoo.cn/a/pmsn/account/editpwd', // 修改密码
    loginUrl: 'https://mp-p.mallcoo.cn/a/passport/login', // 登录
    pictureUrl: 'https://i1-p.mallcoo.cn',
    bimurl: '//mp-p.mallcoo.cn/a/bim', // bim 域名
    mpurl: 'https://mp-p.mallcoo.cn',
    upload: 'https://upload3-p.mallcoo.cn/',
  },
}
