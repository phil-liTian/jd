const drawing = [
  {
    //抽签首页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/drawing\\/index',
    path: '/index/index',
    shortRule: '\\d*\\/drawing\\/index',
    isNew: true,
    subpackage: 'views/drawing',
  },
  {
    //抽签详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/drawing\\/detail',
    path: '/detail/index',
    shortRule: '\\d*\\/drawing\\/detail',
    isNew: true,
    subpackage: 'views/drawing',
  },
  {
    //参与记录
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/drawing\\/record(\\?.*)?$',
    path: '/record/index',
    shortRule: '\\d*\\/drawing\\/record(\\?.*)?$',
    isNew: true,
    subpackage: 'views/drawing',
  },
  {
    //参与记录详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/drawing\\/record-detail',
    path: '/recordDetail/index',
    shortRule: '\\d*\\/drawing\\/recordDetail',
    isNew: true,
    subpackage: 'views/drawing',
  },
]
module.exports = drawing
