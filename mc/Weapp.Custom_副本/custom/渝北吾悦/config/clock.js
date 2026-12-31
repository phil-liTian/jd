const clock = [
  /* 到店打卡 */
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/clock\\/index',
    path: '/index/index',
    shortRule: '\\d*\\/clock\\/index',
    isNew: true,
    subpackage: 'views/clock',
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/clock\\/detail',
    path: '/detail/index',
    shortRule: '\\d*\\/clock\\/detail',
    isNew: true,
    subpackage: 'views/clock',
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/clock\\/my',
    path: '/my/index',
    shortRule: '\\d*\\/clock\\/my',
    isNew: true,
    subpackage: 'views/clock',
  },
]
module.exports = clock
