const customRoute = [
  {
    //首页 当前版本基于dev 3.3
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/views/home/index_c/index',
    auth: true,
    isHome: true,
  },
  {
    //定制个人中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
    auth: false,
  },
  {
    //选择商场
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/fxdc\\/selectmall',
    path: '/moremall/index',
    subpackage:'custom',
    isNew: true,
  },
  {
    //跳转第三方h5
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/Common\\/ToThirParty',
    path: '/ToThirParty/index',
    subpackage: 'custom',
    auth: true,
    isNew: true,
  },
  {
    //勋章详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/fxdc\\/medal',
    path: '/index/index',
    subpackage: 'custom/medal',
    auth: true,
    isNew: true,
  },
]

module.exports = customRoute
