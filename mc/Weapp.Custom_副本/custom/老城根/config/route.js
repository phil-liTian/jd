const customRoute = [
  {
    //商户首页
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/shop\\/list',
    path: '/index_c/index',
    subpackage: 'views/shop',
    meta: {
      businessSrc: 34
    },
  },
  {
    //用户中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
    "auth": false,
    "meta": {
      "showPopJifen": true,
      businessSrc: 16
    }
  },
]

module.exports = customRoute
