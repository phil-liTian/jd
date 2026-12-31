const customRoute = [
  {
    //小程序跳转
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/plugin",
    path: '/plugin/index',
    isNew: true,
    subpackage: 'newPackage',
  },
]
module.exports = customRoute
