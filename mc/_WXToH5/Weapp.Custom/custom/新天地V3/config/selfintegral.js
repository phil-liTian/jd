module.exports = [
  {
    // 自助积分
    rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral\\?))',
    path: '/selfintegral_c/index',
    auth: true,
    subpackage: 'views/user',
    'meta': {
      'businessSrc': 19,
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xtd\\/zhifubaoPoint',
    path: '/zhifubaoPoint/index',
    isNew: true,
    subpackage: 'views/user',
    meta: {
      mrk: 'f341c1',
    },
  },
  {
    // 积分查询
    rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list\\?))',
    path: '/point_c/list/index',
    auth: true,
    subpackage: 'views/user',
    'meta': {
      'businessSrc': 16,
    },
  },
]
