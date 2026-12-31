const snsCircle = [
  {
    // 社群首页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/circle\\/index',
    path: '/circle/index/index',
    shortRule: '\\d*\\/circle\\/index',
    isNew: true,
    subpackage: 'views/sns',
    'meta': {
      'businessSrc': 20000,
    },
  },
  {
    // 社群列表
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/circle\\/list',
    path: '/circle/list/index',
    isNew: true,
    subpackage: 'views/sns',
    'meta': {
      'businessSrc': 20000,
    },
  },
  {
    // 社群详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/circle\\/detail',
    path: '/circle/detail/index',
    isNew: true,
    subpackage: 'views/sns',
    'meta': {
      'businessSrc': 20000,
    },
  },
  {
    // 社群券列表
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/circle\\/coupon',
    path: '/circle/coupon/index',
    isNew: true,
    subpackage: 'views/sns',
    'meta': {
      'businessSrc': 20000,
    },
  },
  {
    // 我的赞
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/circle\\/myLike',
    path: '/circle/myLike/index',
    isNew: true,
    subpackage: 'views/sns',
    meta: {
      mrk: '1acf37',
      businessSrc: 20000,
    },
  },
  {
    // 店铺详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/circle\\/shopDetail',
    path: '/circle/shopDetail/index',
    isNew: true,
    subpackage: 'views/sns',
    meta: {
      mrk: '8b523b',
      businessSrc: 20000,
    },
  },
]
module.exports = snsCircle
