const fzRoute = [
  {
    rule: '((mallcoo.cn\\/a\\/user\\/(12036|12068|12170|12481)\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/(12036|12068|12170|12481)\\/selfintegral\\?))',
    path: '/selfintegral_12068/index',
    subpackage: 'views/user',
    auth: true,
    isNew: true,
    'meta': {
      'businessSrc': 19,
    },
  },
  {
    rule: '((mallcoo.cn\\/a\\/user\\/(10435)\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/(10435)\\/selfintegral\\?))',
    path: '/selfintegral_10435/index',
    subpackage: 'views/user',
    auth: true,
    isNew: true,
    'meta': {
      'businessSrc': 19,
    },
  },
  {
    rule: '((mallcoo.cn\\/a\\/user\\/(10435)\\/selfintegralidentify$)|(mallcoo.cn\\/a\\/user\\/(10435)\\/selfintegralidentify\\?))',
    path: '/selfintegralidentify_10435/index',
    subpackage: 'views/user',
    auth: true,
    isNew: true,
    'meta': {
      'businessSrc': 19,
    },
  },
  {
    rule: '((mallcoo.cn\\/a\\/user\\/(12036|12068|12170|12481)\\/selfintegralguide$)|(mallcoo.cn\\/a\\/user\\/(12036|12068|12170|12481)\\/selfintegralguide\\?))',
    path: '/selfintegralguide_12068/index',
    subpackage: 'views/user',
    auth: true,
    isNew: true,
    'meta': {
      'businessSrc': 19,
    },
  },
  {
    rule: '((mallcoo.cn\\/a\\/user\\/(12036|12068|12170|12481)\\/selfintegralidentify$)|(mallcoo.cn\\/a\\/user\\/(12036|12068|12170|12481)\\/selfintegralidentify\\?))',
    path: '/selfintegralidentify_12068/index',
    subpackage: 'views/user',
    auth: true,
    isNew: true,
    'meta': {
      'businessSrc': 19,
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/user\\/(12036|12068|12170|12481)\\/applyrecorddetals',
    path: '/applyrecorddetals_12068/index',
    subpackage: 'views/user',
    auth: true,
    isNew: true,
    'meta': {
      'businessSrc': 19,
    },
  },
  {
    rule: '/a\\/user\\/(12036|12068|12170|12481)\\/selfIntegralok\\?',
    path: '/selfintegralok_12068/index',
    subpackage: 'views/user',
    auth: true,
    isNew: true,
    meta: {
      businessSrc: 19,
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/user\\/(12036|12068|12170|12481)\\/applyrecord',
    path: '/applyrecord_12068/index',
    subpackage: 'views/user',
    auth: true,
    isNew: true,
    'meta': {
      'businessSrc': 19,
    },
  },
  {
    // 商户列表
    rule: 'mallcoo.cn\\/a\\/home\\/(12036|12068|12170|12481)\\/shop\\/list',
    subpackage: 'views/shop',
    path: '/index_12068/index',
    isNew: true,
    'meta': {
      'mrk': 'wsk_home/shop/list',
      'businessSrc': 34,
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/user\\/(12036|12068|12170|12481)\\/userinfosubmit',
    path: '/userinfosubmit_12068/index',
    subpackage: 'views/user',
    auth: true,
    isNew: true,
    'meta': {
      'businessSrc': 19,
    },
  },
]

module.exports = fzRoute
