const customRoute = [
  {
    //首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/custom/home/index/index',
    auth: false,
    isHome: true,
    meta: {
      businessSrc: 15
    },
  },
  {
    //智能卫生间
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/Wy\\/IntelligentToilet',
    path: '/intelwc/index/index',
    subpackage: 'views/newPackage',
    isNew: true,
    meta: {
      businessSrc: 20000
    },
  },
  {
    //消费列表
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/Point\\/QueryConsumeList',
    path: '/csRecord/index/index',
    subpackage: 'views/newPackage',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20000
    },
  },
  {
    //消费详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/Point\\/QueryConsumeDetails',
    path: '/csRecord/detail/detail',
    subpackage: 'views/newPackage',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20000
    },
  },
  {
    //寻车
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/Park\\/FindCar',
    path: '/Park_1/index',
    subpackage: 'views/park',
    isPark: true,
    meta: {
      businessSrc: 5
    },
  },
]

module.exports = customRoute
