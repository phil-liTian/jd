const customRoute = [
  {
    //积分明细
    rule: "((mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list\\?))",
    path: '/point/list_c/index',
    auth: true,
    subpackage: 'views/user',
  },
]
module.exports = customRoute
