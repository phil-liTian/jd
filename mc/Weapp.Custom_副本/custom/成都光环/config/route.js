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
    // 个人中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
    auth: false,
    isNew: true,
    meta: {
      businessSrc: 16,
    },
  },
  {
    // 自助积分
    rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral\\?))',
    path: '/selfintegral_c/index',
    subpackage: 'views/user',
    auth: true,
    isNew: true,
    meta: {
      businessSrc: 19,
    },
  },
  {
    // 商户列表
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/shop\\/list',
    path: '/index_c/index',
    subpackage: 'views/shop',
    isNew: true,
    meta: {
      businessSrc: 34,
    },
  },
  {
    // 商户详情
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/shop\\/detail',
    path: '/detail_c/detail',
    subpackage: 'views/shop',
    isNew: true,
    meta: {
      businessSrc: 34,
    },
  },
  {
    // 活动列表
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/index',
    path: '/index_c/index',
    subpackage: 'views/promotion',
    isNew: true,
    meta: {
      businessSrc: 7,
    },
  },
  {    // 创互地图
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/chuanghu\\/map',
    path: '/index/index',
    subpackage: 'views/chuanghu',
    meta: {
      businessSrc: 20000,
    },
    isNew: true,
  },
  /*  业主认证  */
  { 
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/ownerCertification',
    path: '/ownerCertification/index',
    subpackage: 'views/user',
    meta: {
      businessSrc: 20000,
      mrk: '040c38',
    },
    isNew: true,
  },
]
module.exports = customRoute
