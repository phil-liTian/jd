const customRoute = [
  {
    //用户中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    auth: false,
    subpackage: 'views/user',
  },
  {
    //自助积分
    rule: "((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral\\?))",
    path:"/selfintegral_c/index",
    auth:true,
    subpackage:'views/user'
  }
]
module.exports = customRoute
