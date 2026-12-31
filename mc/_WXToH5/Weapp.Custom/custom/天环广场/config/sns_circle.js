const sns_circle = [
  {
    //社群首页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/circle\\/index',
    path: '/circle/index/index',
    shortRule: '\\d*\\/circle\\/index',
    isNew: true,
    subpackage: 'views/sns',
  },
  {
    //社群列表
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/circle\\/list',
    path: '/circle/list/index',
    isNew: true,
    subpackage: 'views/sns',
  },
  {
    //社群详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/circle\\/detail',
    path: '/circle/detail/index',
    isNew: true,
    subpackage: 'views/sns',
  },
  {
    //社群券列表
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/circle\\/coupon',
    path: '/circle/coupon/index',
    isNew: true,
    subpackage: 'views/sns',
  },
  {
    // 我的文章
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/circle\\/myArticle',
    path: '/circle/myArticle/index',
    isNew: true,
    subpackage: 'views/sns',
  },
]
module.exports = sns_circle
