const customRoute = [
  {
    // 登录
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/Login',
    path: '/identity/identity',
    subpackage: 'custom'
  },
  {
    // 团购列表
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/reguang\\/index',
    path: '/index/index',
    subpackage: 'views/tuan_c',
    isNew: 'true'
  }
]

module.exports = customRoute
