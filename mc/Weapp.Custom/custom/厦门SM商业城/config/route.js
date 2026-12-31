const customRoute = [
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/billOverview',
    path: '/index/index',
    isNew: true,
    auth: true,
    subpackage: 'views/billOverview',
    meta: {
      businessSrc: 20000,
      mrk: 'c1e0be',
    },
  },
]
module.exports = customRoute
