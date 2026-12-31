const snsCircle = require('.//sns_circle')
const snsTopic = require('./sns_topic')
const greenEnergy = require('./greenEnergy')
const customRoute = [
  {
    // 首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/views/home/index_c/index',
    auth: false,
    isHome: true,
  },
  {
    //券包详情页
    rule: '/a\\/coupon\\/\\d*\\/mycoupon\\/details',
    path: '/mycoupon_c/details',
    subpackage: 'views/coupon',

    auth: true,
    meta: {
      hasRef: true,
      businessSrc: 31,
      businessSrcKey: 'couponID',
    },
  },
  {
    // 自助积分
    rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral\\?))',
    path: '/selfintegral_c/index',
    subpackage: 'views/user',
    auth: true,
  },
  {
    // 礼品列表
    rule: '((mallcoo.cn\\/a\\/gift\\/\\d*(|\\/list)$)|(mallcoo.cn\\/a\\/gift\\/\\d*(|\\/list)\\?))',
    path: '/index_c/index',
    subpackage: 'views/gift',
    isNew: true,
  },
  {
    // 签到详情/首页
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/checkin\\/detail',
    path: '/checkin/index_c/index',
    subpackage: 'views/user',
    auth: true,
    isNew: true,
  },
  // {
  //   // 定制活动列表
  //   rule: '(mallcoo.cn\\/a\\/custom\\/\\d*\\/activity\\/index)|(mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/index)',
  //   path: '/activity/index/index',
  //   isNew: true,
  //   subpackage: 'custom',
  // },
  {
    // 定制试用中心列表
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/probation\\/index',
    path: '/index/index',
    isNew: true,
    subpackage: 'views/probation',
  },
  {
    // 定制试用中心详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/probation\\/detail',
    path: '/detail/detail',
    isNew: true,
    subpackage: 'views/probation',
  },
  {
    // 定制试用中心订单确认
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/probation\\/order\\/confirm',
    path: '/order/confirm/confirm',
    isNew: true,
    subpackage: 'views/probation',
  },
  {
    // 定制试用中心订单列表
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/probation\\/order\\/list',
    path: '/order/list/orderlist',
    isNew: true,
    subpackage: 'views/probation',
  },
  {
    // 定制试用中心订单详情页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/probation\\/order\\/detail',
    path: '/order/detail/detail',
    isNew: true,
    subpackage: 'views/probation',
  },
  {
    // 定制试用中心试用报告列表
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/probation\\/report\\/list',
    path: '/report/list/list',
    isNew: true,
    subpackage: 'views/probation',
  },
  {
    // 定制试用中心试用报告详情页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/probation\\/report\\/detail',
    path: '/report/detail/detail',
    isNew: true,
    subpackage: 'views/probation',
  },
  {
    // 定制试用中心新增试用报告
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/probation\\/report\\/add',
    path: '/report/add/add',
    isNew: true,
    subpackage: 'views/probation',
  },
  {
    // 完善用户资料
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/cardinfo',
    path: '/cardinfo_c/index',
    subpackage: 'views/user',
    auth: true,
  },
  {
    // 个人中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
    auth: false,
  },
  {
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/Right\\/Privilege',
    path: '/right/privilege_c/index',
    auth: true,
    subpackage: 'views/user',
  },
  {
    /* 积分兑换 */
    rule: '/a\\/custom\\/\\d*\\/exchangePoint/index',
    path: '/exchangePoint/index',
    auth: true,
    subpackage: 'views/user',
    isNew: true,
    meta: {
      mrk: '715b9e',
    },
  },
  {
    /* 兑换记录 */
    rule: '/a\\/custom\\/\\d*\\/exchangePoint/record',
    path: '/exchangePoint/record/index',
    auth: true,
    subpackage: 'views/user',
    isNew: true,
    meta: {
      mrk: '29f51f',
    },
  },
  {
    /* 全民惠列表 */
    rule: '/a\\/custom\\/\\d*\\/qmVoucher/list',
    path: '/list/index',
    subpackage: 'views/qmVoucher',
    isNew: true,
    meta: {
      mrk: '383003',
    },
  },
  {
    /* 全民惠详情 */
    rule: '/a\\/custom\\/\\d*\\/qmVoucher/detail',
    path: '/detail/index',
    subpackage: 'views/qmVoucher',
    isNew: true,
    meta: {
      mrk: '7ef175',
    },
  },
  {
    /* 型动列表 */
    rule: '/a\\/custom\\/\\d*\\/xdActivity/list',
    path: '/list/index',
    subpackage: 'views/xdActivity',
    isNew: true,
    auth: false,
    meta: {
      mrk: '6b0b72',
    },
  },
  {
    /* 型动详情 */
    rule: '/a\\/custom\\/\\d*\\/xdActivity/detail',
    path: '/detail/index',
    subpackage: 'views/xdActivity',
    isNew: true,
    auth: false,
    meta: {
      mrk: 'ec4efe',
    },
  },
  {
    /* 型动权益详情 */
    rule: '/a\\/custom\\/\\d*\\/xdActivity/rightsDetail',
    path: '/rightsDetail/index',
    subpackage: 'views/xdActivity',
    isNew: true,
    auth: false,
  },
  {
    //活动优惠分类
    rule: '/a\\/hui\\/\\d*\\/promotion\\/list.*(\\?|&)t=1',
    path: '/index_c/index',
    subpackage: 'views/activity',
    meta: {
      businessSrc: 8,
    },
  },
  {
    //活动优惠分类
    rule: '/a\\/hui\\/\\d*\\/promotion\\/list.*(\\?|&)t=2',
    path: '/index/index',
    subpackage: 'views/promotion',
    meta: {
      businessSrc: 8,
    },
  },
  ...snsCircle,
  ...snsTopic,
  ...greenEnergy,
]

module.exports = customRoute
