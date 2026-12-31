const customRoute = [
  {
    //用户中心
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XHZ\\/SwitchMall',
    path: '/switchMall/index',
    auth: false,
    subpackage: 'newPackage',
    isNew: true,
  },
]
module.exports = customRoute
