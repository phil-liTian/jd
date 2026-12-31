const customRoute = [
  {
    /*  */
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/redirect\\/validateLogin',
    path: '/validateLogin/index',
    subpackage: 'views/redirect',
    auth: true,
    isNew: true,
  },
]
module.exports = customRoute
