const customRoute = [
  {
    // 外卖首页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/foodorder\\/index',
    path: '/foodorder/index',
    subpackage: 'views/shopping',
    isNew: true,
  },
  {
    // 外卖商户列表
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/wmshoplist\\/index',
    path: '/wmshoplist/index',
    subpackage: 'views/shopping',
    isNew: true,
  },
]
module.exports = customRoute
