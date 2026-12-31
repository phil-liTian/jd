const customRoute = [
  {
    // 首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/views/home_c/index/index',
    auth: false,
    isHome: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 个人中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 积分明细页面
    rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list\\?))',
    path: '/point/list_c/index',
    subpackage: 'views/user',
    auth: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 兴趣页面
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/interest\\/index',
    path: '/interest/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 登录
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/Login',
    path: '/views/identity_c/index',
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 注册
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/Register',
    path: '/views/identity_c/index',
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 会员特权
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/njjywy\\/vipPrivilege',
    path: '/vipPrivilege/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 商场服务
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/njjywy\\/mallService',
    path: '/mallService/index',
    subpackage: 'newPackage',
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  // 第三方中间页跳转
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/redirect\\/thirdparty',
    path: '/thirdparty/index',
    subpackage: 'views/redirect',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20000,
    },
  },
  // 支付页跳转
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/redirect\\/pay',
    path: '/pay/index',
    subpackage: 'views/redirect',
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
    // auth: false
  },
  {
    // 商户列表 替换
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/shop\\/list',
    path: '/shopList_C/index',
    subpackage: 'views/shop',
    auth: false,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 商户详情
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/shop\\/detail',
    path: '/detail_C/index',
    subpackage: 'views/shop',
    auth: false,
    meta: {
      businessSrc: 20000,
    },
  },
  // 图文详情，只改了左下角的点赞图案
  {
    rule: 'mallcoo.cn\\/a\\/content\\/\\d*\\/article\\/detail',
    path: '/classify_detail_c/index',
    subpackage: 'views/article',
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 团购列表替换
    rule: 'mallcoo.cn\\/a\\/tuan\\/\\d*\\/tuan\\/index',
    path: '/index_c/index',
    subpackage: 'views/tuan',
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 限时活动 替换 活动优惠列表
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/index',
    path: '/index_c/index',
    subpackage: 'views/promotion',
    meta: {
      businessSrc: 20000,
    },
  },
  /*  积分换礼 */
  {
    rule: '((mallcoo.cn\\/a\\/gift\\/\\d*(|\\/list)$)|(mallcoo.cn\\/a\\/gift\\/\\d*(|\\/list)\\?))',
    path: '/index_C/index',
    subpackage: 'views/gift',
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 我的订单列表
    rule: 'mallcoo.cn\\/a\\/tuan\\/\\d*\\/order\\/index',
    path: '/order/index_c/index',
    auth: true,
    subpackage: 'views/tuan',
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 我的优惠券
    rule:
      // eslint-disable-next-line max-len
      '((mallcoo.cn\\/a\\/coupon\\/\\d*$)|(mallcoo.cn\\/a\\/coupon\\/\\d*\\?)|(mallcoo.cn\\/a\\/coupon\\/\\d*\\/mycoupon\\/index))',
    path: '/mycoupon_c/index',
    subpackage: 'views/coupon',
    auth: true,
    meta: {
      businessSrc: 20000,
    },
  },
  /*  品牌种草 */
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/article\\/brandRecommend',
    path: '/brandRecommend/index',
    subpackage: 'views/article',
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 车场预约
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/njjywy\\/parkingReservation',
    path: '/parkingReservation/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 车场状态
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/njjywy\\/reservationStatus',
    path: '/reservationStatus/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 预约记录
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/njjywy\\/parkingRecord',
    path: '/parkingRecord/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 搜索
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/search',
    path: '/search/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 线上投诉功能--意见反馈
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/complaint\\/index',
    path: '/complaint/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20000,
      mrk: '07bedc',
    },
  },
  {
    // 线上投诉功能--反馈列表
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/complaint\\/list',
    path: '/complaint/list/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
    meta: {
      businessSrc: 20000,
      mrk: '1cfc5a',
    },
  },
]

module.exports = customRoute
