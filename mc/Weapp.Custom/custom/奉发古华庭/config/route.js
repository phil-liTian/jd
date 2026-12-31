const customRoute = [
  {
    // 首页
    rule: '(/a/home/\\d*/?$)|(/a/home/\\d*/?\\?)',
    path: '/views/home/index/index',
    auth: false,
    meta: {
      showPopJifen: 1,
      businessSrc: 15,
    },
  },
]
module.exports = customRoute
