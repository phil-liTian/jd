const loginRoute = [
  // 北京荟聚 portal
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/(wxhj|whhj)/portal',
    subpackage: 'newPackage',
    path: '/portal/index',
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
]

module.exports = loginRoute
