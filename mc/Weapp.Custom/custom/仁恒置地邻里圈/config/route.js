const customRoute = [
  {
    // 品牌列表
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/rhzd\\/authorLogin',
    path: '/authorLogin/index',
    subpackage: 'newPackage',
    isNew: true,
  },
  {
    // 商户列表
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/shop\\/list',
    path: '/index_c/index',
    subpackage: 'views/shop',
    meta: {
      businessSrc: 34,
    },
  },
  {
    // 用户中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    auth: false,
    subpackage: 'views/user',
  },
  {
    // 我的社区
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/communal',
    path: '/communal/index',
    subpackage: 'views/user',
    isNew: true,
    meta: {
      mrk: '5fa99a',
      businessSrc: 20000,
    },
  },
]

module.exports = customRoute
