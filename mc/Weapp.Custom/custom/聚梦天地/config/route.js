const customRoute = [
  {
    // 勋章列表
    rule: '/a\\/custom\\/\\d*\\/userCert',
    path: '/userCert/index',
    auth: true,
    isNew: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 20000,
      mrk: 'd061b1',
    },
  },
  {
    rule: '/a\\/custom\\/\\d*\\/smartPack',
    path: '/smartPark/index',
    auth: true,
    isNew: true,
    subpackage: 'views/park',
    meta: {
      businessSrc: 20000,
      mrk: '4affdb',
    },
  },
]
module.exports = customRoute
