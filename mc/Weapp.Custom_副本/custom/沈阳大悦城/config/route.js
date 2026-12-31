const customRoute = [
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/remainCount/index',
    path: '/remainCount/index',
    isNew: true,
    subpackage: 'views/park',
    meta: {
      businessSrc: 20000,
      mrk: '323542',
    },
  },
  {
    rule: '\\/a\\/custom\\/\\d*\\/tonew',
    path: '/pages/tonew/index',
  },
]

module.exports = customRoute
