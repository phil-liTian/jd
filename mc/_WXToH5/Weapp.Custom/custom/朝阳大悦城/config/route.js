const customRoute = [
  {
    //首页 当前版本基于dev 3.3
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/home/index/index',
    isHome: true,
    subpackage: 'custom',
  },
  {
    //选择兴趣
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/home\\/selectTag',
    path: '/chooseHabit/index/index',
    isNew: true,
    subpackage: 'custom',
  },
]

module.exports = customRoute
