const customRoute = [
  {
    // 积分兑换花币
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/pointsTransfer/index',
    path: '/pointsTransfer/index',
    isNew: true,
    subpackage: 'views/user',
    auth: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 积分兑换花币
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/pointsTransfer/record',
    path: '/pointsTransferRecord/index',
    isNew: true,
    auth: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 会员权益
    rule: '/a\\/user\\/\\d*\\/Right\\/Privilege',
    path: '/right/privilege/index_c/index',
    isNew: true,
    auth: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 16,
    },
  },
  {
    rule: '/a\\/custom\\/\\d*\\/getTicket',
    path: '/ticket/index',
    isNew: true,
    subpackage: 'pages',
    meta: {
      businessSrc: 20000,
      mrk: '14695b',
    },
  },
  {
    // 积分查询
    rule: '((/a\\/user\\/\\d*\\/point\\/list$)|(/a\\/user\\/\\d*\\/point\\/list\\?))',
    path: '/point/list_c/index',
    isNew: true,
    auth: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 16,
    },
  },
  {
    // 积分详情
    rule: '/a\\/user\\/\\d*\\/point\\/listDetails',
    path: '/point/details_c/index',
    isNew: true,
    auth: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 16,
    },
  },
  {
    // 历史商业积分查询
    rule: '((/a\\/user\\/\\d*\\/point\\/history\\/list$)|(/a\\/user\\/\\d*\\/point\\/history\\/list\\?))',
    path: '/point/history/list/index',
    isNew: true,
    auth: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 16,
    },
  },
  {
    // 历史商业积分详情
    rule: '/a\\/user\\/\\d*\\/point\\/history\\/listDetails',
    path: '/point/history/details/index',
    isNew: true,
    auth: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 16,
    },
  },
  {
    // 首页
    rule: '(/a/home/\\d*/?$)|(/a/home/\\d*/?\\?)',
    path: '/views/home/index_c/index',
    auth: false,
    meta: {
      showPopJifen: 1,
      businessSrc: 15,
    },
    isHome: true,
  },
  {
    /* 门禁管理 */
    rule: '/a\\/custom\\/\\d*\\/accessControl/index',
    path: '/accessControl/index/index',
    auth: true,
    subpackage: 'newPackage',
    isNew: true,
    meta: {
      mrk: '72bd24',
    },
  },
  {
    /* 门禁记录 */
    rule: '/a\\/custom\\/\\d*\\/accessControl/record',
    path: '/accessControl/record/index',
    auth: true,
    subpackage: 'newPackage',
    isNew: true,
    meta: {
      mrk: '3ffcdb',
    },
  },
  {
    /* 中转去新小程序 */
    rule: '/a/custom/\d*/tonew',
    path: '/tonew/index',
    subpackage: 'pages',
    isNew: true,
  },
]

module.exports = customRoute
