const customRoute = [
  {
    // 小程序跳转
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/dycfl\\/ticketActivity',
    path: '/index/index',
    isNew: true,
    subpackage: 'views/ticket_c',
  },
  {
    rule: '\\/a\\/custom\\/\\d*\\/tonew',
    path: '/pages/tonew/index',
  },
]
module.exports = customRoute
