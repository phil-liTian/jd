const customRoute = [
  {
    //首页
    rule: 'mallcoo.cn\\/a\\/shopping\\/\\d*$',
    path: '/shopping/home/index',
    subpackage: 'custom',
    auth: false,
    isHome: true,
  },
  {
    //首页
    rule: 'mallcoo.cn\\/a\\/shopping\\/\\d*\\/home',
    path: '/shopping/home/index',
    subpackage: 'custom',
   },
   {
    //首页
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/selectmall',
    path: '/shopping/selectmall/index',
    subpackage: 'custom',
    isNew: true,
   },
   {
    //会员登录
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/memberlogin\\/index",
    path: '/index_c/index',
    subpackage: 'views/member_login',
    isNew: true,
  },
]
module.exports = customRoute
