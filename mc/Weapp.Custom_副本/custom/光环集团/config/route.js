const snsRoute = require('./sns')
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
    // ai自助积分
    rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/aiselfintegral$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/aiselfintegral\\?))',
    path: '/selfintegral/index',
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
    // rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/index',
    rule: '/a\\/hui\\/\\d*\\/promotion\\/index\\?t=1',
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
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/ownerCertification($|\\?)',
    path: '/ownerCertification/index',
    subpackage: 'views/user',
    auth: true,
    meta: {
      businessSrc: 20000,
      mrk: '040c38',
    },
    isNew: true,
  },
  /*  业主认证  */
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/ownerCertificationRecord',
    path: '/ownerCertificationRecord/index',
    subpackage: 'views/user',
    auth: true,
    meta: {
      businessSrc: 20000,
      mrk: 'ad045f',
    },
    isNew: true,
  },
  {
    // 商场选择
    rule: '/a\\/home\\/\\d*\\/chooseMall\\/index',
    path: '/views/home/chooseMall_c/index',
    meta: {
      businessSrc: 15,
    },
  },
  /* 沐光首页 */
  {
    rule: '/a\\/custom\\/\\d*\\/mgTicket/index',
    path: '/index/index',
    isNew: true,
    subpackage: 'views/mgTicket',
    auth: true,
    meta: {
      mrk: '4206f3',
    },
  },
  /* 沐光订单列表 */
  {
    rule: '/a\\/custom\\/\\d*\\/mgTicket/orderList',
    path: '/orderList/index',
    isNew: true,
    subpackage: 'views/mgTicket',
    auth: true,
    meta: {
      mrk: '2d1ab1',
    },
  },
  {    // 导航地图
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/navigation\\/index',
    path: '/index',
    subpackage: 'views/navigation',
    meta: {
      businessSrc: 20000,
    },
    isNew: true,
  },
  {    // 第三方小程序中间页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/gh\\/navigateToMiniProgram',
    path: '/navigateToMiniProgram/index',
    subpackage: 'views/redirect_c',
    meta: {
      businessSrc: 20000,
    },
    isNew: true,
  },
  /*  宠物管理  */
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/gh\\/pet($|\\?)',
    path: '/pet/index/index',
    subpackage: 'views/user',
    auth: true,
    meta: {
      businessSrc: 20000,
    },
    isNew: true,
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/gh\\/petEdit($|\\?)',
    path: '/pet/edit/edit',
    subpackage: 'views/user',
    auth: true,
    meta: {
      businessSrc: 20000,
    },
    isNew: true,
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/gh\\/petAgreement($|\\?)',
    path: '/pet/agreement/agreement',
    subpackage: 'views/user',
    meta: {
      businessSrc: 20000,
    },
    isNew: true,
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/gh\\/petDetail($|\\?)',
    path: '/pet/detail/detail',
    subpackage: 'views/user',
    auth: true,
    meta: {
      businessSrc: 20000,
    },
    isNew: true,
  },
  /* 南京光环来宾楼首页 */
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/visitorBuilding\\/home($|\\?)',
    path: '/home/index/index',
    subpackage: 'views/visitor-building',
    auth: false,
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  /* 南京光环来宾楼 - 壁画空间 */
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/visitorBuilding\\/muralSpace($|\\?)',
    path: '/mural-space/index/index',
    subpackage: 'views/visitor-building',
    auth: false,
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  /* 南京光环来宾楼 - 参观预约 */
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/visitorBuilding\\/reservation($|\\?)',
    path: '/reservation/index/index',
    subpackage: 'views/visitor-building',
    auth: true,
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  /* 南京光环来宾楼 - 参观预约支付 */
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/visitorBuilding\\/reservationPayment($|\\?)',
    path: '/reservation/payment/index',
    subpackage: 'views/visitor-building',
    auth: true,
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  /* 南京光环来宾楼 - 我的预约 */
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/visitorBuilding\\/myReservation($|\\?)',
    path: '/my-reservation/index/index',
    subpackage: 'views/visitor-building',
    auth: true,
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  /* 南京光环来宾楼 - 语音讲解 */
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/visitorBuilding\\/voiceGuide($|\\?)',
    path: '/voice-guide/index/index',
    subpackage: 'views/visitor-building',
    auth: true,
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  /* 第三方地图 */
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/ghjt\\/thirdMap($|\\?)',
    path: '/index/index',
    subpackage: 'views/thirdMap_c',
    auth: false,
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
]
module.exports = customRoute
