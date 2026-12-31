// 上海环球港（MallID: 10057）定制路由
const customRoute = [
  {
    // 积分明细页覆盖：积分清零提示改调海鼎 MemberPointExpired（api/customv3/SHHQG/GetPointExpired）
    rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list\\?))',
    path: '/point/list_c/index',
    auth: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 20000,
    },
  },
]

module.exports = customRoute
