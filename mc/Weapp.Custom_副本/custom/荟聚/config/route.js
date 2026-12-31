let csRoute = require('./csRoute.js')
let fzRoute = require('./fzRoute.js')
let osRoute = require('./osRoute.js')
let loginRoute = require('./loginRoute.js')
const greenEnergyRoute = require('./greenEnergyRoute.js')
const hardwareLease = require('./hardwareLease')
const parkingRental = require('./parkingRental')
const helpRoute = require('./help')
const doubleMemberMallList = '11692|10229|10228|10435|11842|10553|12720|12799'
const customRoute = [
  ...csRoute,
  ...fzRoute,
  ...osRoute,
  ...loginRoute,
  ...greenEnergyRoute,
  ...hardwareLease,
  ...parkingRental,
  ...helpRoute,
  {
    // 智能客服
    rule:
      '((mallcoo.cn\\/a\\/customerservice\\/\\d*$)|(mallcoo.cn\\/a\\/customerservice\\/\\d*\\?))',
    subpackage: 'views/customerservice',
    path: '/index',
    auth: false,
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 个人中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
    auth: false,
    meta: {
      businessSrc: 16,
    },
  },
  {
    // 无锡：10229
    // 北京：10435
    // 长沙 11842
    // 武汉 10553
    // 开卡成功页面  无锡荟聚 长沙荟聚  北京荟聚  武汉荟聚  其他荟聚还是用标准页面
    rule: `mallcoo.cn\\/a\\/user\\/(${doubleMemberMallList})\\/success`,
    path: '/obc/success_c/success',
    subpackage: 'views/user',
    auth: false,
    isNew: true,
    meta: {
      businessSrc: 99999,
    },
  },
  {
    // 荟聚宜家联名会员
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/member',
    path: '/member/index',
    subpackage: 'newPackage',
    auth: false,
    isNew: true,
    meta: {
      businessSrc: 20041,
    },
  },
  {
    // 蔚来 app 中转页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/weilai',
    path: '/weilai/index',
    subpackage: 'newPackage',
    auth: false,
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 会员权益
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/wxhj/memberRights',
    path: '/memberRights/index',
    subpackage: 'newPackage',
    auth: false,
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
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
    // 荟聚服务
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HJService',
    subpackage: 'newPackage',
    path: '/hjService/index',
    auth: false,
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 商户列表
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/shop\\/list',
    subpackage: 'views/shop',
    path: '/index_c/index',
    isNew: true,
    meta: {
      mrk: 'wsk_home/shop/list',
      businessSrc: 34,
    },
  },
  {
    // 商户详情
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/shop\\/detail',
    subpackage: 'views/shop',
    path: '/detail_c/detail',
    isNew: true,
    meta: {
      mrk: 'wsk_home/shop/detail|shop',
      hasRef: true,
      businessSrc: 34,
      businessSrcKey: 'id',
    },
  },
  {
    /**
     * 超级搜索V2
     * 武汉荟聚单独定制
     * 生产环境匹配规则写死10552|11916，发布生产后非武汉荟聚商场不会适用此规则
     * 测试环境匹配规则写死10296|10008，开发阶段非武汉荟聚商场会适用此规则，请自行调整
     */
    rule:
      'mallcoo.cn\\/a\\/custom\\/(10296|10008|10552|10553|11916)\\/searchResult',
    subpackage: 'newPackage',
    path: '/searchResultV2/index',
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 超级搜索
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/searchResult',
    subpackage: 'newPackage',
    path: '/searchResult/index',
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    /**
     * 亲子天地
     * 武汉荟聚单独定制
     * 生产环境匹配规则写死10552|10553|11916，发布生产后非武汉荟聚商场不会适用此规则
     * 测试环境匹配规则写死10296|10008，开发阶段非武汉荟聚商场会适用此规则，请自行调整
     */
    rule:
      'mallcoo.cn\\/a\\/custom\\/(10296|10008|10552|11916|10553)\\/whhj/parentChildWorld',
    path: '/parentChildWorld/index',
    isNew: true,
    subpackage: 'newPackage',
    meta: {
      businessSrc: 20000,
    },
  },
  {
    /**
     * 荟聚服务
     * 武汉荟聚单独定制
     * 生产环境匹配规则写死10552|11916，发布生产后非武汉荟聚商场不会适用此规则
     * 测试环境匹配规则写死10296|10008，开发阶段非武汉荟聚商场会适用此规则，请自行调整
     */
    rule:
      'mallcoo.cn\\/a\\/custom\\/(10296|10008|10552|11916|10553|10435)(\\/whhj)?\\/gatherService',
    path: '/gatherService/index',
    isNew: true,
    subpackage: 'newPackage',
    meta: {
      businessSrc: 20000,
    },
  },

  // 荟聚聚合功能
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/wxhj/origation',
    subpackage: 'newPackage',
    path: '/origationService/origation/index',
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/wxhj/myOrder',
    subpackage: 'newPackage',
    path: '/origationService/myOrder/index',
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/wxhj/orderDetail',
    subpackage: 'newPackage',
    path: '/origationService/orderDetail/index',
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/wxhj/couponList',
    subpackage: 'newPackage',
    path: '/origationService/couponList/index',
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/wxhj/applyQuit',
    subpackage: 'newPackage',
    path: '/origationService/applyQuit/index',
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/wxhj/payResult',
    subpackage: 'newPackage',
    path: '/origationService/payResult/index',
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/wxhj/serviceDetail',
    subpackage: 'newPackage',
    path: '/origationService/serviceDetail/index',
    isNew: true,
    auth: false,
    meta: {
      hasRef: true,
      businessSrc: 20000,
      businessSrcKey: 'id',
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/wxhj/agreement',
    subpackage: 'newPackage',
    path: '/origationService/agreement/index',
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/wxhj/quitOrderDetail',
    subpackage: 'newPackage',
    path: '/origationService/quitOrderDetail/index',
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/hj/userScore',
    path: '/score/index',
    subpackage: 'views/user',
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/doubleMemberRedirect',
    path: '/doubleMemberRedirect/index',
    subpackage: 'views/user',
    isNew: true,
    meta: {
      mrk: 'f58d86',
      businessSrc: 20000,
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/gameDoubleMemberRedirect',
    path: '/gameDoubleMemberRedirect/index',
    subpackage: 'views/user',
    isNew: true,
    meta: {
      mrk: '555e2b',
      businessSrc: 20000,
    },
  },

  {
    // 活动详情列表
    rule: `mallcoo.cn\\/a\\/hui\\/(${doubleMemberMallList})\\/promotion\\/detail`,
    path: '/detail_c/detail',
    subpackage: 'views/promotion',
    isNew: true,
    meta: {
      hasRef: true,
      businessSrc: 8,
      businessSrcKey: 'id',
    },
  },
  {
    // 团购详情
    rule: `mallcoo.cn\\/a\\/tuan\\/(${doubleMemberMallList})\\/tuan\\/detail`,
    shortRule: '\\d*\\/tu\\/de',
    subpackage: 'views/tuan',
    path: '/detail_c/detail',
    isNew: true,
    meta: {
      hasRef: true,
      businessSrc: 4,
      businessSrcKey: 'tid',
    },
  },
  {
    // 团购详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/hj\\/park/parkfee_loading',
    subpackage: 'views/park',
    path: '/parkfee_loading_c/index',
    meta: {
      businessSrc: 20000,
    },
    isNew: true,
  },
  {
    // 关于
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/mall\\/about',
    path: '/views/home/mall/about_c/index',
    auth: false,
    meta: {
      businessSrc: 16,
    },
  },
  {
    // 隐私接收设置
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/privateAcceptConfig',
    subpackage: 'views/user',
    path: '/privateAcceptConfig/index',
    meta: {
      businessSrc: 20000,
    },
    isNew: true,
  },
  {
    // 隐私设置
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/privateConfig',
    subpackage: 'views/user',
    path: '/privateConfig/index',
    meta: {
      businessSrc: 20000,
      mrk: '7978db',
    },
    isNew: true,
  },
  {
    // 团购详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/hj\\/park/parkfee_loading',
    subpackage: 'views/park',
    path: '/parkfee_loading_c/index',
    meta: {
      businessSrc: 20000,
    },
    isNew: true,
  },
  {
    // 排队
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/queue(\\?|$)',
    subpackage: 'views/queue',
    auth: true,
    path: '/detail/index',
    meta: {
      businessSrc: 20060,
      mrk: '94172a',
    },
    isNew: true,
  },
  {
    // 排队-预约
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/queueForm',
    subpackage: 'views/queue',
    path: '/form/index',
    meta: {
      businessSrc: 20060,
      mrk: '565f0c',
    },
    isNew: true,
  },
  {
    // 排队-结果
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/queueResult',
    subpackage: 'views/queue',
    path: '/result/index',
    meta: {
      businessSrc: 20060,
      mrk: '993c28',
    },
    isNew: true,
  },
  {
    rule: `/a\\/parking\\/(${doubleMemberMallList})/Park\\/FindCar`,
    subpackage: 'views/park',
    path: '/Park_c/FindCar',
    isNew: true,
    meta: {
      businessSrc: 5,
    },
  },
  {
    // 排队-结果
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/queueRule',
    subpackage: 'views/queue',
    path: '/queueRule/index',
    meta: {
      businessSrc: 20060,
      mrk: '04093e',
    },
    isNew:true,
  },
]

module.exports = customRoute
