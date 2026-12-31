// 仔细对照部署站点域名和一些跳转、api的域名是否正确

var SiteHost = '//' + location.hostname
window.config = {
  baseUrl: 'https://mp.mallcoo.cn', // 项目域名
  baseApi: 'https://mp.mallcoo.cn/api', // 接口域名
  loginUrl: 'https://passport.mp.mallcoo.cn/Login', // 登陆地址
  pictureUrl: 'https://i1.mallcoo.cn', // 图片域名
  domain: 'mp.mallcoo.cn', // domain
  uploadUrl: 'https://upload3.mallcoo.cn',
  coupon_mp_baseUrl: 'https://coupon.mp.mallcoo.cn',
  m_baseUrl: 'https://m.mallcoo.cn', // 用户端域名
  old_gift_mp_baseUrl: 'https://gift.mp.mallcoo.cn/gift',
  pay_mp_baseUrl: 'https://pay.mp.mallcoo.cn',
  mp_t: {
    baseUrl: 'https://mp-t.mallcoo.cn',
    baseApi: 'https://mp-t.mallcoo.cn/api',
    loginUrl: 'https://passport.mp-t.mallcoo.cn/Login',
    pictureUrl: 'https://i1-t.mallcoo.cn',
    domain: 'mp-t.mallcoo.cn',
    uploadUrl: 'https://upload3-t.mallcoo.cn',
    coupon_mp_baseUrl: 'https://coupon.mp-t.mallcoo.cn',
    m_baseUrl: 'https://m-t.mallcoo.cn', // 用户端域名
    old_gift_mp_baseUrl: 'https://gift.mp-t.mallcoo.cn/gift',
    pay_mp_baseUrl: 'https://pay.mp-t.mallcoo.cn',
  },
  mp_p: {
    baseUrl: 'https:///mp-p.mallcoo.cn',
    baseApi: 'https:///mp-p.mallcoo.cn/api',
    loginUrl: 'https://passport.mp-p.mallcoo.cn/Login',
    pictureUrl: 'https://i1-p.mallcoo.cn',
    domain: 'mp-p.mallcoo.cn',
    uploadUrl: 'https://upload3-p.mallcoo.cn',
    coupon_mp_baseUrl: 'https://coupon.mp-p.mallcoo.cn',
    m_baseUrl: 'https://m-p.mallcoo.cn', // 用户端域名
    old_gift_mp_baseUrl: 'https://gift.mp-p.mallcoo.cn/gift',
    pay_mp_baseUrl: 'https://pay.mp-p.mallcoo.cn',
  },
}
