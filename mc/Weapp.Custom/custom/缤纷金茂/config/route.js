let sns_circle = require('./sns_circle.js')
let sns_topic = require('./sns_topic.js')
const customRoute = [
  {
    //自助积分
    rule:
      '((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral\\?))',
    path: '/selfintegral_c/index',
    auth: true,
    isNew: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 19,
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
      businessSrc: 19,
    },
  },
  {
    //首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/custom/home/index/index',
    auth: false,
    isHome: true,
    meta: {
      businessSrc: 15,
    },
  },
  {
    //中转页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/minipage',
    path: '/custom/minipage/minipage',
    auth: false,
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    //中转页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/mall',
    path: '/custom/mall/mall',
    auth: false,
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    //金茂会员打卡
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/user\\/signin',
    path: '/user/signin/index',
    subpackage: 'newPackage',
    auth: false,
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    //活动列表（指定分类）11297    正式 11257
    rule: 'mallcoo.cn\\/a\\/hui/11257/promotion\\/list.*(\\?|&)t=1',
    path: '/list_c/index',
    isNew: true,
    subpackage: 'views/activity',
    meta: {
      businessSrc: 7,
    },
  },
  {
    //活动列表(分类展示)11297    正式11257
    rule: 'mallcoo.cn\\/a\\/hui/\\d*\\/promotion\\/index',
    path: '/index_c/index',
    isNew: true,
    subpackage: 'views/promotion',
    meta: {
      businessSrc: 8,
    },
  },
  {
    //活动列表（指定分类）测试路由
    rule: 'mallcoo.cn\\/a\\/hui/\\d*\\/promotion\\/list.*(\\?|&)t=1',
    path: '/list_c/index',
    isNew: true,
    subpackage: 'views/activity',
    meta: {
      businessSrc: 7,
    },
  },
  {
    //活动列表(分类展示)测试路由
    rule: 'mallcoo.cn\\/a\\/hui/\\d*\\/promotion\\/index',
    path: '/index_c/index',
    isNew: true,
    subpackage: 'views/promotion',
    meta: {
      businessSrc: 8,
    },
  },
  {
    //活动详情
    rule: 'mallcoo.cn\\/a\\/hui/11257/activity\\/detailV2',
    path: '/detail_c/detail',
    isNew: true,
    subpackage: 'views/activity',
    meta: {
      hasRef: true,
      businessSrc: 7,
      businessSrcKey: 'id',
    },
  },
  {
    //活动详情
    rule: 'mallcoo.cn\\/a\\/hui/11257/promotion\\/detail',
    path: '/detail_c/detail',
    isNew: true,
    subpackage: 'views/promotion',
    meta: {
      hasRef: true,
      businessSrc: 8,
      businessSrcKey: 'id',
    },
  },
  {
    //团购详情
    rule: 'mallcoo.cn\\/a\\/tuan/11257/tuan\\/detail',
    path: '/detail_c/detail',
    shortRule: '11257/tuan\\/detail',
    isNew: true,
    subpackage: 'views/tuan',
    meta: {
      hasRef: true,
      businessSrc: 4,
      businessSrcKey: 'tid',
    },
  },
  // {
  //   //登录
  //   rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/Login',
  //   path: '/views/identity_c/identity',
  // },
  // {
  //   //注册
  //   rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/Register',
  //   path: '/views/identity_c/identity',
  // },
  {
    //个人中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
    meta: {
      businessSrc: 16,
    },
  },
  {
    //账号管理
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/info',
    path: '/info_c/index',
    subpackage: 'views/user',
    meta: {
      businessSrc: 16,
    },
  },
  {
    //积分列表
    rule:
      '((mallcoo.cn\\/a\\/custom\\/\\d*\\/bfjmpoint\\/list$)|(mallcoo.cn\\/a\\/custom\\/\\d*\\/bfjmpoint\\/list\\?))',
    path: '/user/point/list/index',
    isNew: true,
    subpackage: 'newPackage',
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 登出
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/logout',
    path: '/logout/index',
    subpackage: 'views/user',
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 智慧停车
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/parking\\/SmartPark',
    path: '/SmartPark_c/index',
    subpackage: 'views/park',
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    /* 更多服务 */
    rule: '/a\\/custom\\/\\d*\\/moreService/index',
    path: '/moreService/index',
    auth: true,
    subpackage: 'newPackage',
    isNew: true,
    meta: {
      mrk: 'a03c3e',
      businessSrc: 20000,
    },
  },
  {
    //活动详情列表
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/detail',
    path: '/detail_c_1/detail',
    subpackage: 'views/promotion',
    meta: {
      hasRef: true,
      businessSrc: 8,
      businessSrcKey: 'id',
    },
  },
  {
    //跳转第三方h5
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/Common\\/ToThirdParty',
    path: '/ToThirdParty/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    rule: '/a\\/shopping\\/\\d*\\/order\\/confirm',
    path: '/order/confirm_c/index',
    subpackage: 'views/shopping',
    auth: true,
    meta: {
      businessSrc: 3,
    },
  },
  {
    rule: '/a\\/shopping\\/\\d*\\/order\\/detail',
    path: '/order/detail_c/index',
    subpackage: 'views/shopping',
    auth: true,
    meta: {
      businessSrc: 3,
    },
  },

  ...sns_circle,
  ...sns_topic,
]

module.exports = customRoute
