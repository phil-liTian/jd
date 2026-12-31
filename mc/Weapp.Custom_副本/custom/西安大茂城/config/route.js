const customRoute = [
  {
    //用户中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    auth: false,
    subpackage: 'views/user',
  },
  {
    //用户中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center/upgradeCard',
    path: '/upgradeCard_c/index',
    auth: true,
    isNew: true,
    subpackage: 'views/user',
  },
]
module.exports = customRoute
