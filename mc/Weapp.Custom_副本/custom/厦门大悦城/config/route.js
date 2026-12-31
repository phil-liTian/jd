const customRoute = [
  {
    rule: '\\/a\\/custom\\/\\d*\\/tonew',
    path: '/pages/tonew/index',
  },
  {
    // 首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/views/home/index_c/index',
    auth: false,
    isHome: true,
    meta: {
      businessSrc: 15,
    },
  },
  {
    // 个人中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
    meta: {
      businessSrc: 16,
    },
  },
]
module.exports = customRoute
