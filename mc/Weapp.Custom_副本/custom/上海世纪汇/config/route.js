const customRoute = [
  {
    // 首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/views/home/index_c/index',
    auth: false,
    isHome: true,
  },
  // 扫码积分（含 confirm 提交页）
  {
    rule: '/a\\/user\\/\\d*\\/selfintegral($|\\?|\\/confirm)',
    path: '/selfintegral_confirm/index',
    subpackage: 'views/user',
    auth: true,
    isNew: true,
    meta: {
      businessSrc: 19,
    },
  },
]
module.exports = customRoute
