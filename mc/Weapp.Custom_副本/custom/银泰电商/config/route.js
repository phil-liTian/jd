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
    //个人中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/user/center/center',
    subpackage: 'custom',
   },
]
module.exports = customRoute
