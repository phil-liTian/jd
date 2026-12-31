const customRoute = [
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/annualAccount',
    path: '/index/index',
    isNew: true,
    auth: true,
    subpackage: 'views/annualAccount',
    meta: {
      businessSrc: 20000,
      mrk: '7cceee',
    },
  },
]
module.exports = customRoute
