const customRoute = [
  {
    //城市会员
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/qbwc\\/citymember\\?',
    path: '/city',
    subpackage: 'custom/city',
    auth: true,
    isNew: true,
  },
  {
    //专属权益
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/qbwc\\/citymemberright\\?',
    path: '/index',
    subpackage: 'custom/exclusive',
    auth: true,
    isNew: true,
  },
  {
    //个人中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
    auth: true,
  }
]
module.exports = customRoute
