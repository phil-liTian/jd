const customRoute = [
  {
    /* 全民惠列表 */
    rule: '/a\/custom\/\d*\/qmVoucher/list',
    path: '/list/index',
    subpackage: 'views/qmVoucher',
    isNew: true,
  },
  {
    /* 全民惠详情 */
    rule: '/a\/custom\/\d*\/qmVoucher/detail',
    path: '/detail/index',
    subpackage: 'views/qmVoucher',
    isNew: true,
  },
  // {
  //   // 自助积分
  //   rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral\\?))',
  //   path: '/selfintegral_c/index',
  //   subpackage: 'views/user',
  //   auth: true,
  // },
]
module.exports = customRoute
