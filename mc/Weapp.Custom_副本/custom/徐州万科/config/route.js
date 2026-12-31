const customRoute = [
  {
    //小程序跳转
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XZWK\\/navigateToAsset',
    path: '/index/index',
    isNew: true,
    subpackage: 'newPackage/navigateToAsset',
  },
  {
    //个人中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
  },
]
module.exports = customRoute
