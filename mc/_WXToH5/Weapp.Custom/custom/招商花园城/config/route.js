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
   },{
    //车场首页
    rule: "((mallcoo.cn\\/a\\/parking\\/\\d*$)|(mallcoo.cn\\/a\\/parking\\/\\d*\\?))",
    auth: true,
    replaceattr:true
  },{
    //车场首页
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/Home_Index',
    auth: true,
    replaceattr:true
  },{
    //车场首页
    rule: "mallcoo.cn\\/a\\/parking\\/\\d*\\/home\\/index",
    auth: true,
    replaceattr:true
  },{
    //车场首页
    rule: "mallcoo.cn\\/a\\/park\\/\\d*\\/Park\\/Details",
    auth: true,
    replaceattr:true
  },{
    //车场首页
    rule: "mallcoo.cn\\/a\\/park\\/\\d*\\/park\\/list",
    auth: true,
    replaceattr:true
  },{
    //车场首页
    rule: "mallcoo.cn\\/a\\/parking\\/\\d*\\/ParkFee\\/PayByPlate",
    auth: true,
    replaceattr:true
  },
  {
    //车场过渡页，判断是够登录
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/oauthpark\\/index',
    path: '/oauthpark_c/oauthpark',
    auth: true,
    subpackage: 'views/park',
    isNew: true,
  }
]
module.exports = customRoute
