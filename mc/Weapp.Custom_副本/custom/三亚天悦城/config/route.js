const customRoute = [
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
    // 用户中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    auth: false,
    subpackage: 'views/user',
    meta: {
      businessSrc: 16,
    },
  },
  {
    // 品牌列表
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/shop\\/list',
    path: '/index_c/index',
    subpackage: 'views/shop',
    meta: {
      businessSrc: 34,
    },
  },
  {
    // 活动优惠列表
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/index',
    path: '/index_c/index',
    subpackage: 'views/promotion',
    meta: {
      businessSrc: 8,
    },
  },
  {
    // 活动列表
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/list.*(\\?|&)t=1',
    path: '/list_c/index',
    subpackage: 'views/activity',
    meta: {
      businessSrc: 7,
    },
  },
  {
    // 优惠列表
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/list.*(\\?|&)t=2',
    path: '/list_c/list',
    subpackage: 'views/promotion',
    meta: {
      businessSrc: 7,
    },
  },
  {
    // 礼品列表
    rule: '((mallcoo.cn\\/a\\/gift\\/\\d*(|\\/list)$)|(mallcoo.cn\\/a\\/gift\\/\\d*(|\\/list)\\?))',
    path: '/index_c/index',
    subpackage: 'views/gift',
    meta: {
      businessSrc: 2,
    },
  },
  {
    // 自助积分
    rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral\\?))',
    path: '/selfintegral_c/index',
    subpackage: 'views/user',
    auth: true,
    meta: {
      businessSrc: 19,
    },
  },
  {
    // 积分查询
    rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list\\?))',
    path: '/point_c/index',
    subpackage: 'views/user',
    auth: true,
    meta: {
      businessSrc: 16,
    },
  },
  {
    // 优惠列表
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/goodsList\\?',
    path: '/goodsList/index',
    subpackage: 'views/article',
    meta: {
      businessSrc: 20000,
      mrk: '040e72',
    },
    isNew: true,
  },
  {
    // 优惠列表
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/goodsListSearch',
    path: '/goodsListSearch/index',
    subpackage: 'views/article',
    meta: {
      businessSrc: 20000,
      mrk: 'afc8c8',
    },
    isNew: true,
  },
]

module.exports = customRoute
