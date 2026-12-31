const customRoute = [
  {
    // 首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/views/home/index_c/index',
    auth: false,
    isHome: true,
    meta: {
      businessSrc: 15,
    },
  },
  {
    // 用户中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
    isNew: true,
    meta: {
      businessSrc: 16,
    },
  },
  {
    // 绿色低碳首页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/lowCarbon/index',
    path: '/greenLowCarbon/index',
    subpackage: 'newPackage',
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },

]
module.exports = customRoute
