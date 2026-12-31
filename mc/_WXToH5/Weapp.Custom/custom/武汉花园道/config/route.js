const customRoute = [
  {
    //首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/views/home/index_c/index',
    auth: false,
    isHome: true,
  },
  {
    //登录
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/Login',
    path: '/user/identity/identity',
    subpackage: 'custom',
  },
  {
    //用户中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/user/center/center',
    subpackage: 'newPackage',
    isNew: true,
  },
  {
    //个人信息
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/cardinfo',
    path: '/cardinfo_c/index',
    subpackage: 'views/user',
  },
  {
    //我的积分
    rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list\\?))',
    path: '/user/point/list',
    subpackage: 'newPackage',
  },
  {
    //我的消费
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HYD\\/myconsume',
    path: '/user/consume/list',
    subpackage: 'newPackage',
    isNew: true,
  },
]

module.exports = customRoute
