let snsCircle = require('./sns_circle.js')
let snsTopic = require('./sns_topic.js')
let customParkRoute = require('./parkRoute.js')
let greenEnergy = require('./greenEnergy.js')
const styleActivity = require('./style-activity.js')
const customRoute = [
  {
    // 首页
    rule: '(/a/home/\\d*/?$)|(/a/home/\\d*/?\\?)',
    path: '/views/home/index_c/index',
    auth: false,
    isHome: true,
    'meta': {
      'businessSrc': 15,
    },
  },
  {
    // 服务列表
    rule: 'mallcoo.cn\\/a\\/content\\/\\d*\\/service\\/list',
    path: '/content/service/list/index',
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 15,
    },
    // isNew: true,//标准4.0
  },
  {
    // 用户中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/user/center/center',
    auth: false,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 16,
    },
  },
  {
    // 会员权益处理
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xtd\\/rights$',
    path: '/user/rights/index',
    isNew: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 16,
    },
  },
  {
    // 会员权益暂时处理
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/right\\/privilege',
    path: '/user/rights/index',
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 16,
    },
  },
  // {
  //   //自助积分
  //   rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral\\?))',
  //   path: '/user/selfintegral/index',
  //   auth: true,
  //   subpackage: 'newPackage',
  // },
  // 新
  {
    // 自助积分 10778  岭南天地
    rule: '((mallcoo.cn\\/a\\/user\\/(10778|10008)\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/(10778|10008)\\/selfintegral\\?))',
    path: '/selfintegral_10778/index',
    auth: true,
    isNew: true,
    subpackage: 'views/user',
    'meta': {
      'businessSrc': 19,
    },
  },
  {
    // 自助积分 10780  武汉天地
    rule: '((mallcoo.cn\\/a\\/user\\/(10780|10008)\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/(10780|10008)\\/selfintegral\\?))',
    path: '/selfintegral_10780/index',
    auth: true,
    isNew: true,
    subpackage: 'views/user',
    'meta': {
      'businessSrc': 19,
    },
  },
  {
    // 自助积分
    rule: '((mallcoo.cn\\/a\\/user\\/(10764|10763)\\/selfintegral$)|(mallco.cn\\/a\\/user\\/(10764|10763)\\/selfintegral\\?))',
    path: '/selfintegral_10764/index',
    auth: true,
    isNew: true,
    subpackage: 'views/user',
    'meta': {
      'businessSrc': 19,
    },
  },
  {
    // 自助积分 10775  瑞虹天地
    rule: '((mallcoo.cn\\/a\\/user\\/(10775)\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/(10775)\\/selfintegral\\?))',
    path: '/selfintegral_10775/index',
    auth: true,
    isNew: true,
    subpackage: 'views/user',
    'meta': {
      'businessSrc': 19,
    },
  },
  {
    // 自助积分 12152 蟠龙天地
    rule: '((mallcoo.cn\\/a\\/user\\/(12152)\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/(12152)\\/selfintegral\\?))',
    path: '/selfintegral_12152/index',
    auth: true,
    isNew: true,
    subpackage: 'views/user',
    'meta': {
      'businessSrc': 19,
    },
  },
  {
    // 自助积分
    rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral\\?))',
    path: '/selfintegral_c/index',
    auth: true,
    subpackage: 'views/user',
    'meta': {
      'businessSrc': 19,
    },
  },
  {
    // 商户首页
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/shop\\/list',
    path: '/shop/index/index',
    subpackage: 'newPackage',
    'meta': {
      'mrk': 'wsk_home/shop/list',
      'businessSrc': 34,
    },
  },
  // ------------2019-05-09 新增-----------------
  {
    // 商户详情
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/shop\\/detail',
    path: '/shop/detail/index',
    subpackage: 'newPackage',
    'meta': {
      'mrk': 'wsk_home/shop/detail|shop',
      'hasRef': true,
      'businessSrc': 34,
      'businessSrcKey': 'id',
    },
  },
  {
    // 我的订单
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xtd\\/myordertype',
    path: '/user/myordertype/index',
    isNew: true,
    auth: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 20000,
    },
  },
  {
    // 勋章
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xtd\\/medals',
    path: '/user/medals/index',
    isNew: true,
    auth: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 28,
    },
  },
  {
    // 意见反馈
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xtd\\/feedbackentry',
    path: '/user/feedbackentry/index',
    isNew: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 20000,
    },
  },
  {
    // 常见问题
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xtd\\/faq',
    path: '/user/faq/index',
    isNew: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 20000,
    },
  },
  {
    // 活动详情
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/activity\\/detailV2',
    path: '/activity/detail/index',
    subpackage: 'newPackage',
    'meta': {
      'hasRef': true,
      'businessSrc': 7,
      'businessSrcKey': 'id',
    },
  },
  {
    // 活动-报名记录
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/activity\\/SignUpRecord',
    path: '/activity/record/index/index',
    auth: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 7,
    },
  },
  {
    // 活动-活动订单详情（确认订单）
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/activity\\/SignUpDetail',
    path: '/activity/record/detail/index',
    auth: true,
    subpackage: 'newPackage',
    'meta': {
      'hasRef': true,
      'businessSrc': 7,
      'businessSrcKey': 'id',
    },
  },
  {
    // 场次选择
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/activity\\/DateChoice',
    path: '/activity/join/join',
    auth: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 7,
    },
  },
  {
    // 活动列表
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/list.*(\\?|&)t=1',
    path: '/activity/list/index',
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 7,
    },
  },
  {
    // 活动列表
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xtd\\/activitylist',
    path: '/activity/list/index',
    isNew: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 7,
    },
  },
  {
    // 活动订单（信息确认）
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xtd\\/activityConfirm',
    path: '/activity/joininfor/confirm/index',
    auth: true,
    isNew: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 7,
    },
  },
  {
    // 礼品列表
    rule: '((mallcoo.cn\\/a\\/gift\\/\\d*(|\\/list)$)|(mallcoo.cn\\/a\\/gift\\/\\d*(|\\/list)\\?))|(mallcoo.cn\\/a\\/custom\\/\\d*\\/xtd\\/giftlist)',
    path: '/index_c/index',
    isNew: true,
    subpackage: 'views/gift',
    'meta': {
      'businessSrc': 2,
    },
  },

  {
    // 礼品详情详情
    rule: 'mallcoo.cn\\/a\\/gift\\/\\d*\\/detail',
    path: '/detail_c/index',
    isNew: true,
    subpackage: 'views/gift',
    'meta': {
      'hasRef': true,
      'businessSrc': 2,
      'businessSrcKey': 'gid',
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xtd\\/giftgrouplist',
    path: '/giftgrouplist_c/index',
    isNew: true,
    subpackage: 'views/gift',
    'meta': {
      'businessSrc': 2,
    },
  },
  {
    // 礼品确认订单页
    rule: 'mallcoo.cn\\/a\\/gift\\/\\d*\\/Exchange',
    path: '/gift/confirm/index',
    auth: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 2,
    },
  },
  {
    // 礼品兑换记录详情页
    rule: 'mallcoo.cn\\/a\\/gift\\/\\d*\\/recorddetail',
    path: '/gift/order/detail/index',
    auth: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 2,
    },

  },
  {
    // 兑换记录
    rule: 'mallcoo.cn\\/a\\/gift\\/\\d*\\/record',
    path: '/gift/order/list/index',
    auth: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 2,
    },
  },
  {
    // 收货地址
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/ShippingAddressSelect',
    path: '/gift/address/add/index',
    auth: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 2,
    },
  },
  {
    // 管理地址
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/ShippingAddressList',
    path: '/gift/address/manage/index',
    auth: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 2,
    },
  },
  {
    // 填写地址
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/ShippingAddressSubmit',
    path: '/gift/address/fill/index',
    auth: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 2,
    },
  },
  {
    // 券包列表
    rule: '((mallcoo.cn\\/a\\/coupon\\/\\d*$)|(mallcoo.cn\\/a\\/coupon\\/\\d*\\?)|(mallcoo.cn\\/a\\/coupon\\/\\d*\\/mycoupon\\/index))',
    path: '/index_c/index',
    auth: true,
    subpackage: 'views/coupon',
    'meta': {
      'businessSrc': 31,
    },
  },
  {
    // 优惠列表
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/list.*(\\?|&)t=2',
    path: '/promotion/index/index', // "/views/promotion/list/list"
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 7,
    },
  },
  {
    // 优惠列表
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xtd\\/offerlist',
    path: '/promotion/index/index',
    isNew: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 7,
    },
  },
  {
    // 优惠详情
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/detail',
    path: '/promotion/detail/index',
    subpackage: 'newPackage',
    'meta': {
      'hasRef': true,
      'businessSrc': 8,
      'businessSrcKey': 'id',
    },
  },
  // {
  //   //券包详情页
  //   rule: 'mallcoo.cn\\/a\\/coupon\\/\\d*\\/mycoupon\\/details',
  //   path: '/detail_c/index',
  //   auth: true,
  //   subpackage: 'views/coupon',
  // },
  {
    // 券包列表
    rule: 'mallcoo.cn\\/a\\/coupon\\/\\d*\\/mycoupon\\/index',
    path: '/index_c/index',
    auth: true,
    subpackage: 'views/coupon',
    'meta': {
      'businessSrc': 31,
    },
  },
  {
    // 定制会员权益详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xtd\\/RightsDetail',
    path: '/user/rights/detail/index',
    auth: true,
    isNew: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 20000,
    },
  },
  // {   页面还是定制，只不过不改变标准的路由，逻辑在bin.js   task5
  //   //登录
  //   rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/Login',
  //   path: '/views/identity_c/index',
  // },
  // {
  //   //注册
  //   rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/Register',
  //   path: '/views/identity_c/index',
  // },
  {
    // 升降级攻略
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/right\\/raiders',
    path: '/user/rights/raiders/index',
    auth: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 16,
    },
  },
  {
    // 完善用户资料
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/cardinfo',
    path: '/user/cardinfo/index',
    auth: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 16,
    },
  },
  {
    // 账户设置
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/info',
    path: '/info_c/index',
    auth: true,
    subpackage: 'views/user',
    'meta': {
      'businessSrc': 16,
    },
  },
  {
    // 商户收藏列表
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/shop\\/favouriteList',
    path: '/content/shopcollection/index',
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 34,
    },
  },
  {
    // 小程序跳转
    rule: 'mallcoo.cn\\/a\\/redirect\\/\\d*\\/navigateToMiniProgram',
    path: '/redirect/redirect',
    isNew: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 20000,
    },
  },
  {
    // 大促销主会场
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/dcx\\/home',
    path: '/dcx/home/index',
    isNew: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 20000,
    },
  },
  {
    // 大促销分会场
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/dcx\\/detail',
    path: '/dcx/detail/index',
    isNew: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 20000,
    },
  },
  {
    // 大屏扫码登录
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xtd\\/scanlogin',
    path: '/scan/login/index',
    isNew: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 20000,
    },
  },
  {
    // 自助积分提交结果
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/selfIntegralok\\?',
    path: '/user/selfintegralok/index',
    auth: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 19,
    },
  },
  {
    // 自助积分提交表单填写
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/userinfosubmit',
    path: '/user/userinfosubmit/index',
    auth: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 19,
    },
  },
  {
    // 积分商场首页
    rule: 'mallcoo.cn\\/a\\/shopping\\/\\d*$',
    path: '/home_c/index',
    subpackage: 'views/shopping',
    'meta': {
      'businessSrc': 3,
    },
  },
  {
    // 积分商场首页
    rule: 'mallcoo.cn\\/a\\/shopping\\/\\d*\\/home',
    path: '/home_c/index',
    subpackage: 'views/shopping',
    'meta': {
      'businessSrc': 3,
    },
  },
  {
    // 积分商城分类列表
    rule: 'mallcoo.cn\\/a\\/shopping\\/\\d*\\/product\\/categorylist',
    path: '/product/categorylist_c/index',
    subpackage: 'views/shopping',
    'meta': {
      'businessSrc': 3,
    },
  },
  {
    // 积分查询
    rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list\\?))',
    path: '/point_c/list/index',
    auth: true,
    subpackage: 'views/user',
    'meta': {
      'businessSrc': 16,
    },
  },
  // 剩余车位查询
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xtd\\/ParkList',
    path: '/park/parklist/index',
    isNew: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 20000,
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xtd\\/qr',
    path: '/user/dzselfintegralok/index',
    isNew: true,
    subpackage: 'newPackage',
    auth: true,
    'meta': {
      'businessSrc': 20000,
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xtd\\/bindBank',
    path: '/bindBank/index',
    isNew: true,
    subpackage: 'views/user',
    auth: true,
    'meta': {
      'businessSrc': 20000,
    },
  },
  // 智能寻车无地图
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xtd\\/findCarNoMap',
    path: '/Park-nomap_c/FindCar',
    isNew: true,
    subpackage: 'views/park',
    auth: true,
    'meta': {
      'businessSrc': 20000,
    },
  },
  // 过期积分
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xtd\\/expirePoint',
    path: '/expirePoint/index',
    isNew: true,
    subpackage: 'views/user',
    auth: true,
    'meta': {
      'businessSrc': 20000,
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xtd\\/greengather',
    path: '/greengather/index',
    isNew: true,
    subpackage: 'newPackage',
    auth: true,
    'meta': {
      'businessSrc': 20000,
    },
  },
  // @user: holmes — 岭南天地积分说明页优先于通用路由
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/10778\\/xtd\\/zhifubaoPoint(?:$|[?#])',
    path: '/zhifubaoPoint_10778/index',
    isNew: true,
    subpackage: 'views/user',
    meta: {
      mrk: 'f341c1',
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/10778\\/xtd\\/servicePoint(?:$|[?#])',
    path: '/servicePoint_10778/index',
    isNew: true,
    subpackage: 'views/user',
    meta: {
      mrk: '1eca77',
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xtd\\/zhifubaoPoint',
    path: '/zhifubaoPoint/index',
    isNew: true,
    subpackage: 'views/user',
    meta: {
      mrk: 'f341c1',
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xtd\\/servicePoint',
    path: '/servicePoint/index',
    isNew: true,
    subpackage: 'views/user',
    meta: {
      mrk: '1eca77',
    },
  },
  {
    // 黑卡聚合页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xtd\\/blackcard',
    path: '/blackcard/index',
    isNew: true,
    auth: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 20000,
    },
  },
  {
    // 自定义页面，后台配置组件
    'rule': 'mallcoo.cn\\/a\\/view\\/\\d*\\/page\\/index',
    'path': '/custom/index_c/index',
    'auth': false,
    meta: {
      businessSrc: 17,
    },
  },
  {
    // 微信运动h5
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/weRunGame',
    path: '/weRunGame/index',
    subpackage: 'newPackage',
    auth: true,
    isNew: true,
    meta: {
      businessSrc: 20000,
      mrk: 565363,
    },
  },
  ...snsCircle,
  ...snsTopic,
  ...customParkRoute,
  ...greenEnergy,
  ...styleActivity,
  // 第三方中间页跳转
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/redirect\\/thirdparty',
    path: '/thirdparty/index',
    subpackage: 'views/redirect',
    isNew: true,
    // auth: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    /* 联名活动 */
    rule: '/a\\/custom\\/\\d*\\/jointActivity/index',
    path: '/jointActivity/index',
    auth: false,
    subpackage: 'newPackage',
    isNew: true,
    meta: {
      mrk: '9900ef',
    },
  },
  {
    // 新天地年会
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xtd\\/employeeCoupon',
    path: '/employeeCoupon/index',
    isNew: true,
    subpackage: 'views/user',
    meta: {
      mrk: '6b689f',
      businessSrc: 20000,
    },
  },
  {
    /* 免费升级会员 */
    rule: '/a\\/custom\\/\\d*\\/jointActivity/upLevel',
    path: '/jointActivity/upLevel/index',
    auth: false,
    subpackage: 'newPackage',
    isNew: true,
    meta: {
      mrk: '9f1a29',
    },
  },
  {
    /* 联合活动结果 */
    rule: '/a\\/custom\\/\\d*\\/jointActivity/result',
    path: '/jointActivity/result/index',
    auth: true,
    subpackage: 'newPackage',
    isNew: true,
    meta: {
      mrk: '0243b5',
    },
  },
  {
    /* 选择商场 */
    rule: '/a\\/custom\\/\\d*\\/jointActivity/chooseMall',
    path: '/jointActivity/chooseMall/index',
    auth: false,
    subpackage: 'newPackage',
    isNew: true,
    meta: {
      mrk: '59b34a',
    },
  },
  // ------------2025-08-13 新增-----------------
  {
    // 定制地图
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/shop\\/custommap',
    path: '/shop/map/index',
    subpackage: 'newPackage',
    isNew: true,
    'meta': {
      'mrk': 'wsk_home/shop/custommap',
    },
  },
  
]

module.exports = customRoute
