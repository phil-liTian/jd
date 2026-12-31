const customRoute = [
  {
    //用户注册协议
    rule: '/a\\/user\\/\\d*\\/Register\\?(.*)#p=agreement',
    path: '/views/identity/agreement/agreement',
    isNew: true,
    meta: {
      businessSrc: 99999,
    },
  },
  {
    // 自助积分识别
    rule:
      '((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral\\?))',
    path: '/selfintegral/index',
    subpackage: 'views/user',
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/tgl\\/yuanjing',
    path: '/index/index',
    subpackage: 'views/yuanjing',
    isNew: true,
    // auth: true,
    meta: {
      mrk: '1dc6b5',
      businessSrc: 20000,
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/tgl\\/yuanjingTransfer',
    path: '/transfer/index',
    subpackage: 'views/yuanjing',
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 积分换礼列表
    rule:
      '((mallcoo.cn\/a\/gift\/\d*(|\/list)$)|(mallcoo.cn\/a\/gift\/\d*(|\/list)\?))',
    path: '/index_c/index',
    subpackage: 'views/gift',
    isNew: true,
  },
]
module.exports = customRoute
