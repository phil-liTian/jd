const customRoute = [
  {
    //小程序跳转
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/redirect/third',
    path: '/third/index',
    isNew: true,
    subpackage: 'views/redirect',
  },
]
module.exports = customRoute
