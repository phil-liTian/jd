const customRoute = [
  {
    //对话平台demo
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/conversation\\/index',
    subpackage: 'views/conversation',
    path: '/index/index',
    isNew: true,
    auth: true,
  },
]

module.exports = customRoute
