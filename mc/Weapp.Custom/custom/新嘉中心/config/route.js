const customRoute = [
  {
    // 商户列表
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/shop\\/list',
    path: '/index_c/index',
    subpackage: 'views/shop',
    isNew: true,
    meta: {
      businessSrc: 34,
    },
  },
  {
    // 商户详情
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/shop\\/detail',
    path: '/detail_c/detail',
    subpackage: 'views/shop',
    isNew: true,
    meta: {
      businessSrc: 34,
    },
  },
  {
    // 扫码升级会员等级
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XJZX\\/QRActivity',
    path: '/qrActivity/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
  },
]
module.exports = customRoute
