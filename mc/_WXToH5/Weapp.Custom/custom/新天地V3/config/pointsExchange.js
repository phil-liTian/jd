module.exports = [
  /* 积分转换 */
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/pointsExchange\\/index',
    path: '/exchange/index',
    shortRule: '\\d*\\/pointsExchange\\/index',
    isNew: true,
    auth: true,
    subpackage: 'views/pointsExchange',
    meta: {
      businessSrc: 20000,
    },
  },
  /* 积分转换记录 */
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/pointsExchangeRecord\\/index',
    path: '/record/index',
    shortRule: '\\d*\\/pointsExchangeRecord\\/index',
    isNew: true,
    auth: true,
    subpackage: 'views/pointsExchange',
    meta: {
      businessSrc: 20000,
    },
  },
]
