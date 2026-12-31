let snsRoute = require('./sns_route.js')
const customRoute = [
  {
    // 升降级攻略
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/right\\/raiders',
    path: '/user/rights/raiders/index',
    auth: true,
    subpackage: 'newPackage',
    meta: {
      businessSrc: 16,
    },
  },
  // 个人中心
  {
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    auth: false,
    subpackage: 'views/user',
    meta: {
      businessSrc: 16,
    },
  },
  {
    rule:
      '((mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list\\?))',
    path: '/point_c/list/index',
    auth: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 16,
    },
  },
  {
    // 搜索
    rule: 'a\\/custom\\/\\d*\\/search',
    path: '/search/index',
    shortRule: 'custom/\\d*\\/search',
    isNew: true,
    subpackage: 'newPackage',
    meta: {
      mrk: 'fb84b8',
    },
  },
  {
    //电商订单列表
    rule: '/a\\/shopping\\/\\d*\\/order\\/list',
    path: '/order/list_c/index',
    auth: true,
    subpackage: 'views/shopping',
    meta: {
      businessSrc: 3,
    },
  },
  {
    //电商订单小票明细
    rule: 'mallcoo.cn\\/a\\/shopping\\/\\d*\\/order\\/ticketDetail',
    path: '/order/ticketDetail/index',
    auth: true,
    isNew: true,
    subpackage: 'views/shopping',
    meta: {
      businessSrc: 3,
    },
  },
  ...snsRoute,
]
module.exports = customRoute
