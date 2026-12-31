module.exports = [
  {
    rule: 'mallcoo\\.cn\\/a\\/custom\\/\\d*\\/visitor$',
    path: '/index',
    subpackage: 'views/visitor',
    isNew: true,
    auth: true,
    meta: { businessSrc: 15, mrk: '' },
  },
  {
    rule: 'mallcoo\\.cn\\/a\\/custom\\/\\d*\\/visitor\\/list',
    path: '/list/index',
    subpackage: 'views/visitor',
    isNew: true,
    auth: true,
    meta: { businessSrc: 15, mrk: '' },
  },
  {
    rule: 'mallcoo\\.cn\\/a\\/custom\\/\\d*\\/visitor\\/pass',
    path: '/pass/index',
    subpackage: 'views/visitor',
    isNew: true,
    auth: true,
    meta: { businessSrc: 15, mrk: '' },
  },
]
