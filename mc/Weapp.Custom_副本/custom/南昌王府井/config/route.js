const customRoute = [
  {
    //首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/custom/home/index/index',
    auth: false,
    isHome: true,
  },
]
module.exports = customRoute
