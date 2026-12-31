const customRoute = [
 {
    //首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/views/home/index_c/index',
    auth: false,
    isHome: true,
  },
  {
    //用户中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    auth: false,
    subpackage: 'views/user',
  },
  {
    //升降级攻略
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/right\\/raiders',
    path: '/right/raiders/index',
    auth: true,
    subpackage: 'newPackage'
  },
  // 积分明细
  {
    rule: "((mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list\\?))",
    path: "/point/list_c/index",
    auth: true,
    subpackage: 'views/user',
  }
]
module.exports = customRoute
