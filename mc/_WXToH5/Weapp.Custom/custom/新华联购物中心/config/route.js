const customRoute = [
  {
    // 首页
    rule: '(/a/home/\\d*/?$)|(/a/home/\\d*/?\\?)',
    path: '/views/home/index/index',
    auth: false,
    isHome: true,
    meta: {
      businessSrc: 15,
    },
  },
]
module.exports = customRoute
