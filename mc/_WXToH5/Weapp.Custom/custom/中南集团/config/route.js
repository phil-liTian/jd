const customRoute = [
  {
    //首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/home/index/index',
    subpackage: 'custom',
    auth: false,
    isHome: true,
  },
   {
    //首页
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/selectmall',
    path: '/home/selectmall/index',
    subpackage: 'custom',
    isNew: true,
   },
   {
    //积分商场首页
    //积分商场首页支持匹配https://m.mallcoo.cn/a/shopping/10008?__r=310
    rule: "((mallcoo.cn\\/a\\/shopping\\/\\d*$)|(mallcoo.cn\\/a\\/shopping\\/\\d*\\?)|(mallcoo.cn\\/a\\/shopping\\/\\d*\\/home))",
    subpackage: 'views/shopping',
    path: "/home_c/index"
  },
  //  {
  //   //积分商场首页
  //   rule: "mallcoo.cn\\/a\\/shopping\\/\\d*$",
  //   subpackage: 'views/shopping',
  //   path: "/home_c/index"
  // },
  // {
  //   //积分商场首页
  //   rule: "mallcoo.cn\\/a\\/shopping\\/\\d*\\/home",
  //   subpackage: 'views/shopping',
  //   path: "/home_c/index"
  // },
]
module.exports = customRoute
