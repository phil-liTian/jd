const sns = require('./sns')
const coupon = require('./coupon')
const park = require('./park')
const customRoute = [
  {
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/list.*(\\?|&)t=1',
    path: '/list_c/index',
    auth: false,
    subpackage: 'views/activity',
  },
  {
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/index?t=1',
    path: '/list_c/index',
    auth: false,
    subpackage: 'views/activity',
  },
  {
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/activity\\/detailV2',
    path: '/detail_c/detail',
    auth: false,
    subpackage: 'views/activity',
  },
  {
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/list.*(\\?|&)t=2',
    path: '/list_c/index',
    auth: false,
    subpackage: 'views/promotion',
  },
  {
    rule: 'mallcoo.cn\\/a\\/tuan\\/\\d*\\/tuan\\/index',
    path: '/index_c/index',
    auth: false,
    subpackage: 'views/tuan',
  },
  {
    // 团购列表
    rule: 'mallcoo.cn\\/a\\/tuan\\/\\d*\\/tuan\\/index',
    path: '/index_c/index',
    auth: false,
    subpackage: 'views/tuan',
  },
  {
    // 团购支付结果
    rule: 'mallcoo.cn\\/a\\/tuan\\/\\d*\\/order\\/payresult',
    path: '/order/payresult_c/result',
    subpackage: 'views/tuan',
    auth: true,
    meta: {
      businessSrc: 4,
    },
  },
  {
    // 团购订单列表
    rule: '/a\\/tuan\\/\\d*\\/order\\/index',
    path: '/order/index_c/index',
    subpackage: 'views/tuan',
    auth: true,
    meta: {
      businessSrc: 4,
    },
  },
  {
    /* 园区服务 */
    rule: 'mallcoo.cn\/a\/custom\/\\d*\/communalService',
    path: '/communalService/index',
    subpackage: 'newPackage',
    meta: {
      businessSrc: 20000,
      mrk: '5f4ac8',
    },
    isNew: true,
  },
  {
    // 自助积分
    rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral\\?))',
    path: '/selfintegral_c/index',
    auth: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 19,
    },
  },
  {
    // AI小票积分
    rule: '((mallcoo.cn\\/a\\/user\\/12972\\/aipj$)|(mallcoo.cn\\/a\\/user\\/12972\\/aipj\\?))',
    path: '/selfintegral_aipj_12972/index',
    auth: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 19,
    },
    isNew: true,
  },
  {
    // AI小票积分
    rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/aipj$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/aipj\\?))',
    path: '/selfintegral_aipj/index',
    auth: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 19,
    },
    isNew: true,
  },
  {
    rule: '/a\\/user\\/12972\\/applydetail',
    path: '/applydetail/index',
    auth: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 19,
    },
    isNew: true,
  },
  {
    //自助积分提交结果详情页
    rule: '/a\\/user\\/\\d*\\/applyrecorddetals',
    path: '/applyrecorddetals_c/index',
    auth: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 19,
    },
    isNew: true,
  },
  {
    rule: '/a\\/user\\/12972\\/applyrecord',
    path: '/applyrecord_12972/index',
    auth: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 19,
    },
    isNew: true,
  },
  {
    rule: '/a\\/user\\/12972\\/applylist',
    path: '/applylist/index',
    auth: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 19,
    },
    isNew: true,
  },
  {
    rule: '/a\\/user\\/12972\\/replenish',
    path: '/replenish/index',
    auth: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 19,
    },
    isNew: true,
  },
  {
    // 账户设置
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/info',
    path: '/info_c/index',
    auth: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 16,
    },
  },
  {
    // 物品租借首页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/Lease\\/LeaseItemsList',
    path: '/rent/lease_c/index',
    auth: true,
    subpackage: 'views/content',
    meta: {
      businessSrc: 24,
    },
  },
  {
    // 商户列表
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/shop\\/list',
    path: '/index_c/index',
    auth: false,
    subpackage: 'views/shop',
    meta: {
      businessSrc: 34,
    },
  },
  {
    // 商户详情
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/shop\\/detail',
    path: '/detail_c/detail',
    auth: false,
    subpackage: 'views/shop',
    meta: {
      businessSrc: 34,
    },
  },
  {
    // 美食列表
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/food\\/list',
    path: '/index/index',
    auth: false,
    subpackage: 'views/food',
    isNew: true,
    meta: {
      businessSrc: 34,
    },
  },
  {
    // 艺术文化
    rule: 'mallcoo.cn\/a\/custom\/\\d*\/artculture',
    path: '/artculture/index',
    subpackage: 'newPackage',
    meta: {
      businessSrc: 20000,
      mrk: '',
    },
    isNew: true,
  },
  {
    // 积分换礼
    rule: '((/a\\/gift\\/\\d*(|\\/list)$)|(/a\\/gift\\/\\d*(|\\/list)\\?))',
    path: '/index_c/index',
    auth: true,
    subpackage: 'views/gift',
    meta: {
      businessSrc: 2,
    },
  },
  {
    // 礼品详情
    rule: '/a\\/gift\\/\\d*\\/detail',
    path: '/detail_c/detail',
    auth: true,
    subpackage: 'views/gift',
    meta: {
      hasRef: true,
      businessSrc: 2,
      businessSrcKey: 'gid',
    },
  },
  {
    /* 身份认证 */
    rule: '/a\\/custom\\/\\d*\\/authenticate(\\?|$)',
    path: '/authenticate/index/index',
    auth: true,
    subpackage: 'newPackage',
    isNew: true,
    meta: {
      mrk: '10a37a',
    },
  },
  {
    /* 身份认证结果页 */
    rule: '/a\\/custom\\/\\d*\\/authenticateResult',
    path: '/authenticate/result/index',
    auth: true,
    subpackage: 'newPackage',
    isNew: true,
    meta: {
      mrk: 'b79b4e',
    },
  },
  {
    /* 身份认证结果页 */
    rule: '/a\\/custom\\/\\d*\\/authenticateDetail',
    path: '/authenticate/detail/index',
    auth: true,
    subpackage: 'newPackage',
    isNew: true,
    meta: {
      mrk: '32ab1e',
    },
  },
  {
    /* 会员二维码 */
    rule: '/a\\/custom\\/\\d*\\/cardQrCode',
    path: '/cardQrCode/index',
    auth: true,
    subpackage: 'views/user',
    isNew: true,
    meta: {
      mrk: '0762ca',
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/informationOverview',
    path: '/informationOverview/index',
    auth: false,
    isNew: true,
    subpackage: 'newPackage',
    meta: {
      businessSrc: 20000,
      mrk: 'f1b5d7',
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/informationList',
    path: '/informationList/index',
    auth: false,
    isNew: true,
    subpackage: 'newPackage',
    meta: {
      businessSrc: 20000,
      mrk: '3d3620',
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/informationDetail',
    path: '/informationDetail/index',
    auth: false,
    isNew: true,
    subpackage: 'newPackage',
    meta: {
      businessSrc: 20000,
      mrk: 'cdd4ef',
    },
  },
  {
    // 跳转七鱼客服插件
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/zhonghuan\\/redirectQY',
    path: '/QYPlugin/index',
    subpackage: 'newPackage',
    auth: true,
    isNew: true,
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
  ...sns,
  ...coupon,
  ...park,
  {
    /* 专属预约车位 */
    rule: '/a\\/custom\\/\\d*\\/parkReservation/index',
    path: '/index/index',
    auth: true,
    subpackage: 'views/parkReservation',
    isNew: true,
    meta: {
      mrk: '2c3119',
    },
  },
  {
    /* 预约车位详情 */
    rule: '/a\\/custom\\/\\d*\\/parkReservation/detail',
    path: '/detail/index',
    auth: true,
    subpackage: 'views/parkReservation',
    isNew: true,
    meta: {
      mrk: '785551',
    },
  },
  {
    /* 我的预约列表 */
    rule: '/a\\/custom\\/\\d*\\/parkReservation/orderList',
    path: '/orderList/index',
    auth: true,
    subpackage: 'views/parkReservation',
    isNew: true,
    meta: {
      mrk: '44682a',
    },
  },
  {
    /* 获取手机号中转页 */
    rule: '/a\\/custom\\/\\d*\\/setMobileRedirect',
    path: '/setMobileRedirect/index',
    auth: true,
    subpackage: 'views/user',
    isNew: true,
    meta: {
      mrk: 'c82064',
    },
  },
  {
    /* 蓝牙连接打印机*/
    rule: '/a\\/custom\\/\\d*\\/blueToothPrint',
    path: '/blueToothPrint/blueToothPrint',
    auth: true,
    subpackage: 'newPackage',
    isNew: true,
    meta: {
      // mrk: 'c82064',
    },
  },
]
module.exports = customRoute
