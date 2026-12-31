const customRoute = [
  {
    //个人中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
    auth: true,
  },
  {
    // 漕Plus信息
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/collectInfo',
    path: '/collectInfo/index',
    subpackage: 'newPackage',
    auth: true,
    isNew: true
  },
  {
    // 领取黑卡页面
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/YXC\\/QRActivity',
    path: '/blackCard/index',
    subpackage: 'newPackage',
    auth: true,
    isNew: true
  }
]
module.exports = customRoute
