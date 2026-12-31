const sns = require('./sns')
const customRoute = [
  // {
  //   // 首页
  //   rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
  //   path: '/views/home/index_c/index',
  //   auth: false,
  //   isHome: true,
  // },
  // {
  //   // 个人中心
  //   rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
  //   path: '/center_c/center',
  //   subpackage: 'views/user',
  // },
  {
    // 个人信息
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/cardinfo',
    path: '/cardinfo_c/index',
    subpackage: 'views/user',
  },
  // {
  //   // 积分查询
  //   rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list\\?))',
  //   path: '/point/list_c/index',
  //   auth: true,
  //   subpackage: 'views/user',
  //   meta: {
  //     businessSrc: 16,
  //     mrk: 'wsk_user/Point/List',
  //   },
  // },
  {
    // 勋章列表
    rule: 'mallcoo.cn/a/custom/\d*/medalTaskList',
    path: '/medalTaskList/index',
    auth: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 20000,
      mrk: '7e844e',
    },
  },
  {
    // 排行榜
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/pointRankList',
    path: '/rankList/index',
    auth: true,
    isNew: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 20000,
      mrk: '1322ca',
    },
  },
  ...sns,
]?.map(n => ({
  ...n,
  meta: n.meta || {
    businessSrc: 20000,
  },
}))

module.exports = customRoute
