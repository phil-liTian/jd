const customRoute = [
  {
    //首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/custom/home/index/index',
    isHome: true,
    "meta": {
      "showPopJifen": true,
      businessSrc: 15
    }
  },
  {
    //选择商场
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/selectmall',
    path: '/home/selectmall/index',
    subpackage: 'custom',
    isNew: true,
    'meta': {
      'businessSrc': 20000,
    },
  },
  {
    //新奇特
    rule: 'mallcoo.cn\\/a\\/newstrange\\/\\d*$',
    path: '/index/index',
    subpackage: 'custom/newstrange',
    isNew: true,
    'meta': {
      'businessSrc': 20000,
    },
  },
  {
    //我的
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
    "meta": {
      "showPopJifen": true,
      businessSrc: 16
    }
  },
  {
    //会员权益
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/Right\\/Privilege',
    path: '/rights/privilege_c/index',
    subpackage: 'views/user',
    auth: true,
    meta: {
      businessSrc: 16
    },
  },
  {
    //首页仅带参数
    rule: 'mallcoo.cn\\/a\\/parking\\/\\[0-9]*?',
    path: '/index_1/index',
    isPark: true,
    subpackage: 'views/park',
    meta: {
      "showPopJifen": true,
      businessSrc: 5
    },
  },
  {
    //首页带参数
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\?',
    path: '/index_1/index',
    isPark: true,
    subpackage: 'views/park',
    meta: {
      "showPopJifen": true,
      businessSrc: 5
    },
  },
  {
    //首页
    rule: '((mallcoo.cn\\/a\\/parking\\/\\d*$)|(mallcoo.cn\\/a\\/parking\\/\\d*\\?))',
    path: '/index_1/index',
    isPark: true,
    subpackage: 'views/park',
    meta: {
      "showPopJifen": true,
      businessSrc: 5
    },
  },
  {
    //首页
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/Home_Index',
    path: '/index_1/index',
    isPark: true,
    subpackage: 'views/park',
    meta: {
      "showPopJifen": true,
      businessSrc: 5
    },
  },
  {
    //首页
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/home\\/index',
    path: '/index_1/index',
    isPark: true,
    subpackage: 'views/park',
    meta: {
      "showPopJifen": true,
      businessSrc: 5
    },
  },
  {
    //首页
    rule: 'mallcoo.cn\\/a\\/park\\/\\d*\\/Park\\/Details',
    path: '/index_1/index',
    isPark: true,
    subpackage: 'views/park',
    meta: {
      "showPopJifen": true,
      businessSrc: 5
    },
  },
  {
    //首页
    rule: 'mallcoo.cn\\/a\\/park\\/\\d*\\/park\\/list',
    path: '/index_1/index',
    isPark: true,
    subpackage: 'views/park',
    meta: {
      "showPopJifen": true,
      businessSrc: 5
    },
  },
  {
    //首页
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/ParkFee\\/PayByPlate',
    path: '/index_1/index',
    isPark: true,
    subpackage: 'views/park',
    meta: {
      "showPopJifen": true,
      businessSrc: 5
    },
  },
  {
    //商户列表
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/shop\\/list',
    path: '/index_c/index',
    subpackage: 'views/shop',
    meta: {
      businessSrc: 34
    },
  },
  {
    //商户详情
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/shop\\/detail',
    path: '/detail_c/index',
    subpackage: 'views/shop',
    meta: {
      businessSrc: 34
    },
  },
  {
    //活动列表
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/list.*(\\?|&)t=1',
    path: '/list_c/index',
    subpackage: 'views/activity',
    meta: {
      businessSrc: 7
    },
  },
  {
    //优惠列表
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/list.*(\\?|&)t=2',
    path: '/list_c/index',
    subpackage: 'views/promotion',
    meta: {
      businessSrc: 7
    },
  },
  {
    //自助积分
    rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral\\?))',
    path: '/selfintegral_c/index',
    subpackage: 'views/user',
    auth: true,
    meta: {
      businessSrc: 19
    },
  },
  {
    //自助积分提交结果
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/selfIntegralok\\?',
    path: '/selfintegralok_c/index',
    subpackage: 'views/user',
    auth: true,
    meta: {
      businessSrc: 19
    },
  },
  {
    //积分商场首页
    rule:"((mallcoo.cn\\/a\\/shopping\\/\\d*$)|(mallcoo.cn\\/a\\/shopping\\/\\d*\\?)|(mallcoo.cn\\/a\\/shopping\\/\\d*\\/home))",
    path: "/home_c/index",
    subpackage: 'views/shopping',
    meta: {
      businessSrc: 3
    },
  }
  // {
  //   //自助积分提交结果列表详情页
  //   rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/applyrecorddetals',
  //   path: '/applyrecorddetals_c/index',
  //   subpackage: 'views/user',
  //   auth: true,
  // },
  // {
  //   //自助积分提交结果列表
  //   rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/applyrecord',
  //   path: '/applyrecord_c/index',
  //   subpackage: 'views/user',
  //   auth: true,
  // },
]

module.exports = customRoute
