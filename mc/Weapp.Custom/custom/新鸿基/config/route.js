
const parkingReservation = require('./parkingReservation')
const customRoute = [
  ...parkingReservation,
  {
    // 首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/views/home/index_c/index',
    auth: false,
    isHome: true,
  },
  {
    // 用户中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
  },
  {
    // 完善用户资料
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/cardinfo',
    path: '/cardinfo_c/index',
    subpackage: 'views/user',
  },
  {
    // 活动优惠列表
    rule: '/a\\/hui\\/\\d*\\/promotion\\/index',
    path: '/index_c/index',
    subpackage: 'views/promotion',
    auth: false,
  },
  {
    // 商户列表首页
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/shop\\/list',
    path: '/index_c/index',
    subpackage: 'views/shop',
    auth: false,
  },
  {
    // 礼品列表
    rule: '((mallcoo.cn\\/a\\/gift\\/\\d*(|\\/list)$)|(mallcoo.cn\\/a\\/gift\\/\\d*(|\\/list)\\?))',
    path: '/index_c/index',
    subpackage: 'views/gift',
    auth: true,
  },
  {
    // 礼品详情
    rule: 'mallcoo.cn\\/a\\/gift\\/\\d*\\/detail',
    shortRule: '\\d*\\/gift\\/det',
    path: '/detail_c/detail',
    subpackage: 'views/gift',
    auth: true,
  },
  // 扫码积分
  {
    rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral\\?))',
    path: '/selfintegral_c/index',
    subpackage: 'views/user',
    auth: true,
  },
  {
    // 积分查询
    rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list\\?))',
    path: '/point/list_c/index',
    auth: true,
    subpackage: 'views/user',
  },
  // 服务列表
  {
    rule: 'mallcoo.cn\\/a\\/content\\/\\d*\\/service\\/list',
    path: '/service/list_c/index',
    subpackage: 'views/content',
    auth: true,
  },
  {
    // 账户设置
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/info',
    path: '/info_c/index',
    subpackage: 'views/user',
    auth: true,
  },
  // 直播列表
  {
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/general\\/liveRoomList',
    path: '/liveRoomList_c/liveRoomList',
    subpackage: 'views/general',
  },
  // // 登录
  // {
  //   rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/Login',
  //   path: '/pages/identity_c/identity',
  // },
  // 会员权益
  {
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/Right\\/Privilege',
    path: '/right/privilege_c/index',
    subpackage: 'views/user',
    auth: true,
    isNew: true,
  },
  {
    // 会员迁移
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XHJ\\/centerTransfer',
    path: '/transfer/centerTransfer/index',
    subpackage: 'views/user',
    isNew: true,
  },
  {
    // 迁移确认
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XHJ\\/transferConfirm',
    path: '/transfer/transferConfirm/index',
    subpackage: 'views/user',
    isNew: true,
  },
  {
    // 登记
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XHJ\\/checkTransfer',
    path: '/transfer/checktransfer/index',
    subpackage: 'views/user',
    isNew: true,
  },
  {
    // 客服
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XHJ\\/serviceOnline',
    path: '/serviceOnline/index',
    subpackage: 'views/user',
    isNew: true,
  },
  // 扫码积分提交页面
  {
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral\\/confirm',
    path: '/selfintegral_confirm/index',
    subpackage: 'views/user',
    auth: true,
    isNew: true,
  },
  {
    // 商户优惠信息
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XHJ\\/shopPrivilege',
    path: '/right/shopPrivilege/index',
    subpackage: 'views/user',
    isNew: true,
  },
  {
    // 变更资料页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XHJ\\/changeinfo',
    path: '/changeinfo_c/index',
    subpackage: 'views/user',
    isNew: true,
    auth: true,
  },
  {
    // 过期积分 可兑换礼品
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XHJ\\/expiredgift',
    path: '/expiredgift/index',
    subpackage: 'views/gift',
    isNew: true,
    auth: true,
  },

  {
    // 场馆预约
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XHJ\\/venueHome',
    path: '/venue/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
  },
  {
    // 场馆预约 详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XHJ\\/venueDetail',
    path: '/venueDetail/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
  },
  {
    // 场馆预约 订单
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XHJ\\/appointmentOrder',
    path: '/appointmentOrder/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
  },

  {
    // 消息中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/Notice\\/List$',
    path: '/message/index_c/index',
    subpackage: 'views/user',
    auth: true,
    isNew: true,
    meta: {
      businessSrc: 16,
    },
  },
  {
    // 消息中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/Notice\\/ListV1',
    path: '/message/indexV1/index',
    subpackage: 'views/user',
    auth: true,
    isNew: true,
    meta: {
      businessSrc: 16,
    },
  },
  {
    //自助积分
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/ocr\\/index',
    path: '/selfintegral_ocr/index',
    auth: true,
    isNew: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 19
    },
  },
]

module.exports = customRoute
