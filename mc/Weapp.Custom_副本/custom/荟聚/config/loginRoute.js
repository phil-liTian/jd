const loginRoute = [
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/(12799|10228)/(wx|wh)?hj/portal',
    subpackage: 'newPackage',
    path: '/portal/index_12799',
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/(wx|wh)?hj/portal',
    subpackage: 'newPackage',
    path: '/portal/index',
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
]

module.exports = loginRoute
