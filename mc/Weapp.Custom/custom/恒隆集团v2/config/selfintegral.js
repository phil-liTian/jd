module.exports = [
  {
    // 自助积分提交结果
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/selfIntegralok\\?',
    path: '/selfintegralok_c/index',
    subpackage: 'views/user',
    auth: true,
    meta: {
      businessSrc: 19,
    },
  },
  {
    // 自助积分
    rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral\\?))',
    path: '/selfintegral_c/index',
    subpackage: 'views/user',
    auth: true,
    meta: {
      businessSrc: 19,
    },
  },
]