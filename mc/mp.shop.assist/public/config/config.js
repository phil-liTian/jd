// 仔细对照部署站点域名和一些跳转、api的域名是否正确

var SiteHost = '//' + location.hostname
window.config = {
  baseUrl: 'https://mp.mallcoo.cn', // 项目域名
  baseApi: 'https://mp.mallcoo.cn/api', // 接口域名
  loginUrl: 'https://passport.mp.mallcoo.cn/Login', // 登陆地址
  pictureUrl: 'https://i1.mallcoo.cn', // 图片域名
  domain: 'mp.mallcoo.cn', // domain
  mdomain:'m.mallcoo.cn', //小程序c端前缀
  uploadUrl: 'https://upload3.mallcoo.cn',
  biUrl: 'https://bi.mp.mallcoo.cn',
  mp_t: {
    baseUrl: 'https://mp-t.mallcoo.cn',
    baseApi: 'https://mp-t.mallcoo.cn/api',
    loginUrl: 'https://passport.mp-t.mallcoo.cn/Login',
    pictureUrl: 'https://i1-t.mallcoo.cn',
    domain: 'mp-t.mallcoo.cn',
    uploadUrl: 'https://upload3-t.mallcoo.cn',
    biUrl: 'https://bi.mp-t.mallcoo.cn',
  },
  mp_p: {
    baseUrl: 'https:///mp-p.mallcoo.cn',
    baseApi: 'https:///mp-p.mallcoo.cn/api',
    loginUrl: 'https://passport.mp-p.mallcoo.cn/Login',
    pictureUrl: 'https://i1-p.mallcoo.cn',
    domain: 'mp-p.mallcoo.cn',
    uploadUrl: 'https://upload3-p.mallcoo.cn',
    biUrl: 'https://bi.mp-p.mallcoo.cn',
  },
}
