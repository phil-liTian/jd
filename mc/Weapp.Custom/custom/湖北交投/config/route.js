const customRoute = [
  {
    // 失物认领
    rule: '/a\\/custom\\/\\d*\\/lostRegister/index',
    path: '/views/home/lostAndFound/lostRegister/index',
    auth: false,
    isHome: false,
    isNew: true,
    meta: {
      mrk: '8a8d59'
    }
  },
  {
    // 失物招领列表
    rule: '/a\\/custom\\/\\d*\\/foundList/index',
    path: '/views/home/lostAndFound/foundList/index',
    auth: false,
    isHome: false,
  },
  {
    // 失物招领详情
    rule: '/a\\/custom\\/\\d*\\/foundDetail/index',
    path: '/views/home/lostAndFound/foundDetail/index',
    auth: false,
    isHome: false,
  },
  {
    // 登记结果
    rule: '/a\\/custom\\/\\d*\\/registrationResult/index',
    path: '/views/home/lostAndFound/registrationResult/index',
    auth: false,
    isHome: false,
  },
  {
    // 登记详情
    rule: '/a\\/custom\\/\\d*\\/registrationDetail/index',
    path: '/views/home/lostAndFound/registrationDetail/index',
    auth: false,
    isNew: true,
    isHome: false,
  },
  {
    /* 路况信息 */
    rule: '/a\\/custom\\/\\d*\\/roadInfo/index',
    path: '/roadInfo/index',
    subpackage: 'newPackage',
    isNew: true,
    meta: {
      mrk: '578f8c',
    },
  },

  {
    /* 路况信息 */
    rule: '/a\\/custom\\/\\d*\\/polymers/index',
    path: '/polymers/index',
    subpackage: 'newPackage',
    isNew: true,
  },

  // 路径规划
  {
    rule: '/a\\/custom\\/\\d*\\/pathPlanning/index',
    path: '/views/web/index',
    auth: true,
    isNew: true,
    isHome: false,
  },
  {
    rule: '/a\\/custom\\/\\d*\\/redirect/index',
    path: '/views/web/index',
    auth: true,
    isNew: true,
    isHome: false,
    meta: {
      mrk: 'c3c1ce'
    }
  },

  // 导航中转
  {
    rule: '/a\\/custom\\/\\d*\\/map/index',
    path: '/views/map/index',
    auth: true,
    isNew: true,
    isHome: false,
  },

  // // 个人中心
  // 车辆管理
  {
    rule: '/a\\/custom\\/\\d*\\/carManagement/index',
    path: '/cIndex/carManagement/index',
    auth: true,
    subpackage: 'newPackage',
    isHome: false,
  },
  // // 添加车辆
  {
    rule: '/a\\/custom\\/\\d*\\/addCar/index',
    path: '/cIndex/addCar/index',
    auth: true,
    subpackage: 'newPackage',
    isHome: false,
  },
  {
    // 外卖首页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/foodorder\\/index',
    path: '/foodorder/index',
    subpackage: 'views/shopping',
    isNew: true,
  },
  {
    // 外卖商户列表
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/wmshoplist\\/index',
    path: '/wmshoplist/index',
    subpackage: 'views/shopping',
    isNew: true,
  },
  // 服务区详情
  {
    rule: '/a\\/custom\\/\\d*\\/serviceDetail/index',
    path: '/routerPlan/service-detail/index',
    auth: true,
    subpackage: 'newPackage',
    isNew: true,
    isHome: false,
    meta: {
      mrk: 'f515e1'
    }
  },
  // 景区详情
  {
    rule: '/a\\/custom\\/\\d*\\/scenicspotsDetail/index',
    path: '/routerPlan/scenicspots-detail/index',
    auth: true,
    subpackage: 'newPackage',
    isNew: true,
    meta: {
      mrk: '796368'
    }
  },
  // 充电、加油中间
  {
    rule: '/a\\/custom\\/\\d*\\/middlePage/index',
    path: '/middlePage/index',
    auth: true,
    subpackage: 'newPackage',
    isHome: false,
  },
  // aichat承载webview
  {
    rule: '/hbcia\\/hbci\\/aichat\\/index',
    path: '/aichat/webview/index',
    isNew: true,
    subpackage: 'newPackage',
    isHome: false,
  },
  // 方收银台
  {
    rule: '/a\\/custom\\/\\d*\\/thirdpay/index',
    path: '/pages/thirdPay/index',
    isNew: true,
    isHome: false,
  },
  //充电优惠卷
  {
    rule: '/a\\/custom\\/\\d*\\/chargingCoil/index',
    path: '/chargingCoil/index',
    isNew: true,
    subpackage: 'newPackage',
    isHome: false,
  },
  {
    //自助积分
    rule: '((/a\\/user\\/\\d*\\/selfintegral$)|(/a\\/user\\/\\d*\\/selfintegral\\?))',
    path: '/selfintegral_c/index',
    auth: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 19,
    },
  },
  {
    //自助积分提交结果
    rule: '/a\\/user\\/\\d*\\/applyrecord',
    path: '/applyrecord_c/index',
    auth: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 19,
    },
  },
  {
    rule : '\\/a\\/custom\\/\\d*\\/tonew',
    path: '/pages/tonew/index',
  },
]
module.exports = customRoute
