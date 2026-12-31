const customRoute = [
  {
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/views/home/index_c/index',
    isHome: true,
  },
  {
    //任务系统
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/task\\/index',
    path: '/index_c/index',
    isNew: true,
    subpackage: 'views/task',
  },
  {
    //任务系统
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/task\\/award',
    path: '/award_c/index',
    isNew: true,
    subpackage: 'views/task',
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
