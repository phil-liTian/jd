const customRoute = [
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
]
module.exports = customRoute
