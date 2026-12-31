const customRoute = [
  {
    rule: '\\/a\\/custom\\/\\d*\\/tonew',
    path: '/pages/tonew/index',
  },
  {
    // 用户中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
    isNew: true,
  },
  {
    // 会员优惠
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xadyc/memberDiscount',
    path: '/memberDiscount/index',
    auth: true,
    isNew: true,
    subpackage: 'newPackage',
  },
  {
    // 车场中转页面
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xadyc/parkInterface',
    path: '/parkInterface/index',
    auth: true,
    isNew: true,
    subpackage: 'newPackage',
  },
]
module.exports = customRoute
