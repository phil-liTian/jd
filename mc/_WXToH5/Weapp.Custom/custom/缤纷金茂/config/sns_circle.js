const sns_circle = [
  {
    //社群首页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/circle\\/index',
    path: '/sns/circle/index/index',
    shortRule: "\\d*\\/circle\\/index",
    isNew: true,
    subpackage: 'newPackage',
    meta: {
      businessSrc: 20000
    },
  },
  {
    //社群列表
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/circle\\/list',
    path: '/sns/circle/list/index',
    isNew: true,
    subpackage: 'newPackage',
    meta: {
      businessSrc: 20000
    },
  },
  {
    //社群详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/circle\\/detail',
    path: '/sns/circle/detail/index',
    isNew: true,
    subpackage: 'newPackage',
    meta: {
      businessSrc: 20000
    },
  },
  {
    //社群券列表
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/circle\\/coupon',
    path: '/sns/circle/coupon/index',
    isNew: true,
    subpackage: 'newPackage',
    meta: {
      businessSrc: 20000
    },
  },
]
module.exports = sns_circle
