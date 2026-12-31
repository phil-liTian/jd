let snsRoute = require('./sns_route.js')
const customRoute = [
  ...snsRoute,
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
    // 礼品列表
    rule: '((/a\\/gift\\/(10232|12614)(|\\/list)$)|(/a\\/gift\\/(10232|12614)(|\\/list)\\?))',
    path: '/index_12614/index',
    subpackage: 'views/gift',
    isNew: true,
    meta: {
      businessSrc: 2,
    },
  },
  {
    // 首页
    rule: '/a\\/home\\/(10232|12614)/shop\\/list',
    path: '/index_12614/index',
    subpackage: 'views/shop',
    isNew: true,
    meta: {
      businessSrc: 34,
    },
  },
]
module.exports = customRoute
