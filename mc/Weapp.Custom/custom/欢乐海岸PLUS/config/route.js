const customRoute = [
  {
    //专属礼包
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HLHAPlus\\/giftbag',
    path: '/index_c/index',
    auth: true,
    isNew: true,
    subpackage: "views/giftbag"
  },
  {
    //个人中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
    auth: false,
  },
  {
    //首页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HLHAPlus/parkingNoLogin',
    path: '/index_nologin/index',
    subpackage: 'views/park',
    auth: false,
    isNew: true,
  },
  {
    //剩余车位
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HLHAPlus\\/remainingParking',
    path: '/remaining-parking/index',
    subpackage: 'newPackage',
    isNew: true,
  },
]
module.exports = customRoute
