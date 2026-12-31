const customRoute = [
  {
    // 缴费记录页
    rule: 'mallcoo.cn\\/a\\/custom/\\d*\\/invoiceList',
    path: '/invoiceList/List',
    subpackage: 'views/park',
    isNew: true,
    meta: {
      businessSrc: 5,
    },
  },
]
module.exports = customRoute
