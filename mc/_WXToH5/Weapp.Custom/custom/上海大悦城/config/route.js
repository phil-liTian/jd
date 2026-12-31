const customRoute = [
  {
    rule: '\\/a\\/custom\\/\\d*\\/tonew',
    path: '/pages/tonew/index',
  },
  {
    // 礼品列表
    rule: '((mallcoo.cn\\/a\\/gift\\/\\d*(|\\/list)$)|(mallcoo.cn\\/a\\/gift\\/\\d*(|\\/list)\\?))',
    path: '/index_c/index',
    subpackage: 'views/gift',
    auth: true,
  },
  {
    // 自助积分
    rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral\\?))',
    path: '/pos_c/index',
    subpackage: 'views/user',
    auth: true,
  },
  {
    // 积分查询
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/point\\/pointlist$',
    path: '/integralview_c/index',
    subpackage: 'views/user',
    auth: true,
    isNew: true,
  },
  {
    // 积分查询
    rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list\\?))',
    path: '/integralview_c/index',
    subpackage: 'views/user',
    auth: true,
  },
  {
    // 会员权益
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/JADYC\\/vipRights$',
    path: '/centerright_c/index',
    subpackage: 'views/user',
    auth: true,
    isNew: true,
  },
  {
    // 用户中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
    auth: false,
  },
  // {
  //   // 用户中心
  //   rule: '((mallcoo.cn\\/a\\/vip\\/\\d*$)|(mallcoo.cn\\/a\\/vip\\/\\d*\\?))',
  //   path: '/index/index',
  //   subpackage: 'views/payvip_c',
  //   auth: true,
  // },
  {
    // 场次选择
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/activity\\/mtlDateChoice',
    path: '/joinMtl/join',
    subpackage: 'views/activity',
    auth: true,
    isNew: true,
    meta: {
      businessSrc: 7,
    },
  },
  {
    // 活动详情
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/activity\\/detailV2',
    path: '/detail_c/detail',
    subpackage: 'views/activity',
    isNew: true,
    meta: {
      hasRef: true,
      businessSrc: 7,
      businessSrcKey: 'id',
    },
  },
]

module.exports = customRoute
