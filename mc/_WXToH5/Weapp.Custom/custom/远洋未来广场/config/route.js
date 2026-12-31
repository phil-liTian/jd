const customRoute = [
  {
    //会员权益处理
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xtd\\/rights$',
    path: '/user/rights/index',
    isNew: true,
    subpackage: 'newPackage',
  },
  {
    //定制会员权益详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xtd\\/RightsDetail',
    path: '/user/rights/detail/index',
    auth: true,
    isNew: true,
    subpackage: 'newPackage',
  },
  {
    //会员权益暂时处理
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/right\\/privilege',
    path: '/user/rights/index',
    subpackage: 'newPackage',
  },
  {
    //积分明细页面
    rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list\\?))',
    path: '/point/list_c/index',
    subpackage: 'views/user',
    auth: true,
  },
]
module.exports = customRoute