const customRoute = [
  {
    // 首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/views/home/index_c/index',
    auth: false,
    isHome: true,
  },  {
    // 小程序跳转
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/redirect\\/validateLogin',
    path: '/validateLogin/index',
    isNew: true,
    subpackage: 'views/redirect',
    meta: {
      mrk: 'a388d1',
    },
  },
]
module.exports = customRoute
