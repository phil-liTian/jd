const customRoute = [
  {
    rule : '\\/a\\/custom\\/\\d*\\/tonew',
    path: '/pages/tonew/index',
  },
  {
    // 首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d* /?\\?)',
    path: '/views/home/index_c/index',
    isHome: true,
  },
  {
    // 选择商场
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/selectmall',
    path: '/ho me/selectmall_c/index',
    subpackage:'custom',
    isNew: true,
  },
  {
    // 我的
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
  },
]
module.exports = customRoute
