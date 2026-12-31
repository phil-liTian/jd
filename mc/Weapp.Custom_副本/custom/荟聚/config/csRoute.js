const csRoute = [
  {
    // 车场页面
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/park\\/parkpay',
    path: '/parkpay_c/index',
    subpackage: 'views/park',
    isNew: true,
    meta: {
      businessSrc: 5,
    },
  },
  {
    // 车场页面
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/yjhj/invoiceList',
    path: '/invoiceList/index',
    subpackage: 'views/invoice',
    isNew: true,
    meta: {
      businessSrc: 20000,
      mrk: '11491a',
    },
  },
  {
    // 车场页面
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/yjhj/(index|park)',
    path: '/invoiceIndex/index',
    subpackage: 'views/invoice',
    isNew: true,
    meta: {
      businessSrc: 20000,
      mrk: 'db705a',
    },
  },
]

module.exports = csRoute
