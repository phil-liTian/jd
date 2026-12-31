const snsRoute = [
  /* 首页 */
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/sns\\/index',
    path: '/index/index',
    auth: false,
    subpackage: 'views/sns',
    isNew: true,
    meta: {
      businessSrc: 20000,
      mrk: '49c243',
    },
  }, {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/sns\\/detail',
    path: '/detail/index',
    auth: false,
    isNew: true,
    subpackage: 'views/sns',
    meta: {
      businessSrc: 20000,
      mrk: '636973',

    },
  }, {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/sns\\/add',
    path: '/add/index',
    auth: false,
    isNew: true,
    subpackage: 'views/sns',
    meta: {
      businessSrc: 20000,
      mrk: '735640',
    },
  }, {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/sns\\/my',
    path: '/my/index',
    auth: false,
    isNew: true,
    subpackage: 'views/sns',
    meta: {
      businessSrc: 20000,
      mrk: '242e57',
    },
  }, {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/sns\\/link',
    path: '/link/index',
    auth: false,
    isNew: true,
    subpackage: 'views/sns',
    meta: {
      businessSrc: 20000,
      mrk: 'd1729d',
    },
  },{
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/sns\\/contentList',
    path: '/contentList/index',
    auth: false,
    isNew: true,
    subpackage: 'views/sns',
    meta: {
      businessSrc: 20000,
      mrk: '2022be',
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/sns\\/commentList',
    path: '/commentList/index',
    auth: false,
    isNew: true,
    subpackage: 'views/sns',
    meta: {
      businessSrc: 20000,
      mrk: '7cc688',
    },
  },
]
module.exports = snsRoute
