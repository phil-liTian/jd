const customRoute = [
  {
    // 用户中心
    rule: '/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    auth: false,
    subpackage: 'views/user',
    isNew: true,
    meta: {
      showPopJifen: 2,
      businessSrc: 16,
    },
  },
  // {
  //   // 活动列表
  //   rule: '/a\\/hui\\/\\d*\\/promotion\\/list.*(\\?|&)t=1',
  //   path: '/index_c/index',
  //   subpackage: 'views/promotion',
  //   isNew: true,
  //   meta: {
  //     businessSrc: 7,
  //   },
  // },
  {
    // 活动列表
    rule: '/a\\/hui\\/\\d*\\/promotion\\/index',
    path: '/index_c/index',
    subpackage: 'views/promotion',
    isNew: true,
    meta: {
      businessSrc: 8,
    },
  },
  {
    // 积分换礼列表
    rule: '((/a\\/gift\\/\\d*(|\\/list)$)|(/a\\/gift\\/\\d*(|\\/list)\\?))',
    path: '/index_c/index',
    subpackage: 'views/gift',
    isNew: true,
    meta: {
      businessSrc: 2,
    },
  },
  {
    // 优惠列表
    rule: '/a\\/cougethub\\/\\d*\\/home',
    path: '/couponCenter/home_c/home',
    subpackage: 'views/mix',
    isNew: true,
    meta: {
      businessSrc: 36,
    },
  },
  {
    // 物品租借
    rule: '/a\\/custom\\/\\d*\\/Lease\\/LeaseItemsList',
    path: '/rent/lease_c/index',
    subpackage: 'views/content',
    isNew: true,
    meta: {
      businessSrc: 24,
    },
  },
  {
    // 商户列表
    rule: '/a\\/home\\/\\d*\\/shop\\/list',
    path: '/index_c/index',
    subpackage: 'views/shop',
    isNew: true,
    meta: {
      businessSrc: 34,
    },
  },
  {
    // 商户详情
    rule: '/a\\/home\\/\\d*\\/shop\\/detail',
    path: '/detail_c/detail',
    subpackage: 'views/shop',
    isNew: true,
    meta: {
      businessSrc: 34,
    },
  },
  {
    // 我的券包
    rule:
      '((/a\\/coupon\\/\\d*$)|(/a\\/coupon\\/\\d*\\?)|(/a\\/coupon\\/\\d*\\/mycoupon\\/index))',
    path: '/mycoupon_c/index',
    subpackage: 'views/coupon',
    auth: true,
    isNew: true,
    meta: {
      businessSrc: 31,
    },
  },
  {
    // 消息中心
    rule: '/a\\/user\\/\\d*\\/Notice\\/List',
    path: '/message/index_c/index',
    subpackage: 'views/user',
    auth: true,
    isNew: true,
    meta: {
      businessSrc: 16,
    },
  },
  {
    // 自助积分
    rule:
      '((/a\\/user\\/\\d*\\/selfintegral$)|(/a\\/user\\/\\d*\\/selfintegral\\?))',
    path: '/selfintegral_c/index',
    subpackage: 'views/user',
    isNew: true,
    meta: {
      businessSrc: 19,
    },
  },
  {
    // 车场聚合页
    rule: '/a\\/custom\\/\\d*\\/sytgl\\/parkingHubPage',
    path: '/hubpage_c/index',
    subpackage: 'views/park',
    isNew: true,
  },
  {
    // 车场首页
    rule: '((/a\\/parking\\/\\d*$)|(/a\\/parking\\/\\d*\\?))',
    path: '/index_c/index',
    subpackage: 'views/park',
    isNew: true,
    meta: {
      showPopJifen: 3,
      businessSrc: 5,
    },
  },
  {
    // 车场首页
    rule: '/a\\/parking\\/\\d*\\/Home_Index',
    path: '/index_c/index',
    subpackage: 'views/park',
    isNew: true,
    meta: {
      showPopJifen: 3,
      businessSrc: 5,
    },
  },
  {
    // 车场首页
    rule: '/a\\/parking\\/\\d*\\/home\\/index',
    path: '/index_c/index',
    subpackage: 'views/park',
    meta: {
      showPopJifen: 3,
      businessSrc: 5,
    },
  },
  {
    // 车场首页
    rule: '/a\\/park\\/\\d*\\/Park\\/Details',
    path: '/index_c/index',
    subpackage: 'views/park',
    isNew: true,
    meta: {
      showPopJifen: 3,
      businessSrc: 5,
    },
  },
  {
    // 车场首页
    rule: '/a\\/park\\/\\d*\\/park\\/list',
    path: '/index_c/index',
    subpackage: 'views/park',
    isNew: true,
    meta: {
      showPopJifen: 3,
      businessSrc: 5,
    },
  },
  {
    // 车场首页
    rule: '/a\\/parking\\/\\d*\\/ParkFee\\/PayByPlate',
    path: '/index_c/index',
    subpackage: 'views/park',
    isNew: true,
    meta: {
      showPopJifen: 3,
      businessSrc: 5,
    },
  },
  {
    // 车场首页
    rule: '/a\\/parking\\/\\d*\\/home',
    path: '/index_c/index',
    subpackage: 'views/park',
    isNew: true,
    meta: {
      showPopJifen: 3,
      businessSrc: 5,
    },
  },
  {
    rule: '/a\\/custom\\/\\d*\\/tgl\\/yuanjing',
    path: '/index/index',
    subpackage: 'views/yuanjing',
    isNew: true,
    meta: {
      mrk: '1dc6b5',
      businessSrc: 20000,
    },
  },
  {
    rule: '/a\\/custom\\/\\d*\\/tgl\\/yuanjingTransfer',
    path: '/transfer/index',
    subpackage: 'views/yuanjing',
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    //活动列表
    rule: '/a\\/hui\\/\\d*\\/promotion\\/list.*(\\?|&)t=1',
    path: '/list/index',
    subpackage: 'views/activity',
    isNew: true,
    meta: {
      businessSrc: 7,
    },
  },
  {
    // 无牌车入场
    rule: '/a\\/custom\\/\\d*\\/parke\\/in(?=\\?|$)',
    path: '/parke_c/in/in',
    subpackage: 'views/park',
    isNew: true,
    meta: {
      businessSrc: 5,
    },
  },
  {
    // 无牌车出场
    rule: '/a\\/custom\\/\\d*\\/parke\\/out(?=\\?|$)',
    path: '/parke_c/out/out',
    subpackage: 'views/park',
    isNew: true,
    meta: {
      businessSrc: 5,
    },
  },
]
module.exports = customRoute
