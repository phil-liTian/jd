const customRoute = [
  {
    //首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/views/home/index_c/index',
    auth: false,
    isHome: true,
    subpackage: 'custom',
  },
  {
    //用户中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    auth: true,
    replaceattr: true,
  },
  {
    //我的订单
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/myordertype',
    path: '/myordertype_c/index',
    isNew: true,
    auth: true,
    subpackage: 'views/user',
  },
  {
    //储值卡
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/NXYXC\\/storedvaluecard',
    path: '/index/index',
    isNew: true,
    subpackage: 'custom/storedvaluecard',
  },
  {
    //用户中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    auth: false,
    subpackage: 'views/user',
  },
  {
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/right\\/raiders',
    path: '/right/raiders_c/index',
    auth: true,
    subpackage: 'views/user',
  },
  {
    //小程序跳转
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/common\\/navigateToAsset',
    path: '/index/index',
    isNew: true,
    subpackage: 'newPackage/navigateToAsset',
  },
]
module.exports = customRoute
