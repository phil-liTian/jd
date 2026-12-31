const bonusRegistration = require('./bonusRegistration')
const selfintegral = require('./selfintegral')
const coupon = require('./coupon')
const oldRoute = require('./oldRoute')
const customRoute = [
  {
    // 首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/views/home/index_c/index',
    auth: false,
    isHome: true,
  },
  {
    // 登录
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/Login',
    path: '/pages/identity_c/identity',
    meta: {
      businessSrc: 99999,
      mrk: 'wsk_user/login',
    },
  },
  {
    // 开卡——index
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/obc',
    path: '/obc/index_c/index',
    subpackage: 'views/user',
    meta: {
      businessSrc: 99999,
    },
  },
  {
    // 开卡、绑卡成功页
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/success',
    path: '/obc/success_c/index',
    subpackage: 'views/user',
    meta: {
      businessSrc: 99999,
    },
  },
  {
    // 用户中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
    auth: true,
    meta: {
      showPopJifen: true,
      businessSrc: 16,
    },
  },
  {
    // 调整记录
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/historyUpdate',
    path: '/membership/history/index',
    subpackage: 'views/user',
    auth: true,
    isNew: true,
    meta: {
      // showPopJifen: true,
      // businessSrc: 16,
    },
  },
  {
    // 更改会籍
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/membership',
    path: '/membership/index/index',
    subpackage: 'views/user',
    auth: true,
    isNew: true,
    meta: {
      // showPopJifen: true,
      // businessSrc: 16,
    },
  },
  {
    // 支付宝无感积分图片展示页
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/zhifubaoImage',
    path: '/zhifubaoImage/index',
    subpackage: 'views/user',
    auth: true,
    isNew: true,
    meta: {
      businessSrc: 19,
    },
  },
  {
    // 个人信息管理
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL/userSettingManage',
    path: '/userSettingManage/index',
    subpackage: 'views/user',
    auth: true,
    isNew: true,
    meta: {
      businessSrc: 20000,
      mrk: 'ed73c1',
    },
  },
  {
    // 个人信息管理
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL/userSettingManage',
    path: '/userSettingManage/index',
    subpackage: 'views/user',
    auth: true,
    isNew: true,
    meta: {
      businessSrc: 20000,
      mrk: 'ed73c1',
    },
  },
  {
    // 账户设置
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/info',
    path: '/info/index',
    subpackage: 'views/user',
    auth: true,
    meta: {
      businessSrc: 16,
    },
  },
  {
    // 同意及授权管理
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL/authManage',
    path: '/authSettingManage/index',
    subpackage: 'views/user',
    auth: true,
    isNew: true,
    meta: {
      businessSrc: 20000,
      mrk: '4e503b',
    },
  },
  {
    // 同意及授权管理
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL/authSettingManageIndex',
    path: '/authSettingManageIndex/index',
    subpackage: 'views/user',
    auth: true,
    isNew: true,
    meta: {
      businessSrc: 20000,
      mrk: '4e503b',
    },
  },
  {
    // 消息中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/Notice\\/List',
    path: '/message/index_c/index',
    subpackage: 'views/user',
    auth: true,
    meta: {
      businessSrc: 16,
    },
  },
  {
    // 商户首页
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/shop\\/list',
    path: '/index_c/index',
    subpackage: 'views/shop',
    meta: {
      mrk: 'wsk_home/shop/list',
      businessSrc: 34,
    },
  },
  {
    // 商户详情
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/shop\\/detail',
    path: '/detail_c/detail',
    subpackage: 'views/shop',
    meta: {
      mrk: 'wsk_home/shop/detail|shop',
      hasRef: true,
      businessSrc: 34,
      businessSrcKey: 'id',
    },
  },
  {
    // 会员权益
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/Right\\/Privilege',
    path: '/right/privilege/index_c/index',
    subpackage: 'views/user',
    isNew: false,
    auth: true,
  },
  {
    // 商场选择
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/chooseMall\\/index',
    path: '/views/home/chooseMall_c/index',
    meta: {
      businessSrc: 15,
    },
  },
  {
    // 会员礼遇
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/hlpromotion',
    path: '/promotions/index',
    subpackage: 'views/proActivity',
    auth: false,
    isNew: true,
    meta: {
      mrk: '876937',
      businessSrc: 20000,
    },
  },
  {
    // 积分专区同热门活动
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/hljfpg',
    path: '/jfpg/index',
    subpackage: 'views/proActivity',
    auth: false,
    isNew: true,
    meta: {
      mrk: '434dba',
      businessSrc: 20000,
    },
  },
  {
    // 热门活动
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/hlactivity',
    path: '/activitys/index',
    subpackage: 'views/proActivity',
    auth: false,
    isNew: true,
    meta: {
      mrk: '78e99b',
      businessSrc: 20000,
    },
  },
  {
    // 礼品列表
    rule:
      '((mallcoo.cn\\/a\\/gift\\/\\d*(|\\/list)$)|(mallcoo.cn\\/a\\/gift\\/\\d*(|\\/list)\\?))',
    path: '/index_c/index',
    subpackage: 'views/gift',
    auth: false,
    isNew: true,
    meta: {
      businessSrc: 2,
    },
  },
  {
    // 礼品详情
    rule: 'mallcoo.cn\\/a\\/gift\\/\\d*\\/detail',
    shortRule: '\\d*\\/gift\\/det',
    path: '/detail_c/detail',
    subpackage: 'views/gift',
    auth: false,
    isNew: true,
    meta: {
      businessSrc: 2,
    },
  },
  {
    // 兑换礼品详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/PointRewardDetail',
    path: '/details-exchange/details-exchange',
    subpackage: 'views/gift',
    auth: true,
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 礼品确认兑换
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/PointRewardOrderConfim',
    path: '/confirm-exchange/confirm-exchange',
    subpackage: 'views/gift',
    auth: true,
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 礼品兑换成功
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/PointRewardSuccess',
    path: '/success-exchange/success-exchange',
    subpackage: 'views/gift',
    auth: true,
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 礼品我的订单
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/PointRewardOrderList',
    path: '/list-exchange/list-exchange',
    subpackage: 'views/gift',
    auth: true,
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 礼品取消兑换成功页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/PointRewardOrderCancel',
    path: '/cancel-exchange/cancel-exchange',
    subpackage: 'views/gift',
    auth: true,
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 团购订单列表
    rule: 'mallcoo.cn\\/a\\/tuan\\/\\d*\\/order\\/index',
    path: '/order_c/index/index',
    subpackage: 'views/tuan',
    auth: true,
    meta: {
      businessSrc: 4,
    },
  },
  {
    // 停车缴费记录页
    rule: 'mallcoo.cn\\/a\\/park(ing)?\\/\\d*\\/Order\\/List',
    path: '/Order_c/List',
    subpackage: 'views/park',
    meta: {
      businessSrc: 5,
    },
  },
  {
    // 报名记录
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/activity\\/SignUpRecord',
    path: '/record_c/index',
    subpackage: 'views/activity',
    auth: true,
    meta: {
      businessSrc: 7,
    },
  },
  {
    // 活动详情
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/activity\\/detailV2',
    path: '/detail_c/detail',
    subpackage: 'views/activity',
    meta: {
      hasRef: true,
      businessSrc: 7,
      businessSrcKey: 'id',
    },
  },
  {
    // 团购详情
    rule: 'mallcoo.cn\\/a\\/tuan\\/\\d*\\/tuan\\/detail',
    shortRule: '\\d*\\/tu\\/de',
    path: '/detail_c/detail',
    subpackage: 'views/tuan',
    meta: {
      hasRef: true,
      businessSrc: 4,
      businessSrcKey: 'tid',
    },
  },

  ...bonusRegistration,
  ...selfintegral,
  ...coupon,
  ...oldRoute,
  {
    /* 无牌车缴费 */
    rule: '/a\\/custom\\/\\d*\\/noPlatePay',
    path: '/noPlatePay/index',
    auth: false,
    subpackage: 'views/park',
    isNew: true,
    meta: {
      businessSrc: 6,
      mrk: 'noPlatePay',
    },
  },
]
module.exports = customRoute
