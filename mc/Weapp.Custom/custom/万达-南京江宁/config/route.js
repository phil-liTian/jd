const customRoute = [
  {
    //首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/views/home/index_c/index',
    auth: false,
    isHome: true,
  },
  {
    // 新增成长值列表 （积分换礼）
    rule: '((mallcoo.cn\\/a\\/gift\\/\\d*(|\\/list)$)|(mallcoo.cn\\/a\\/gift\\/\\d*(|\\/list)\\?))',
    path: '/index_c/index',
    subpackage: 'views/gift',
  },
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/fansprice\\/index",
    path: "/index_c/index",
    subpackage: 'views/fans_price',
    isNew: true
  },
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/wwcard\\/index",
    path: "/index/index",
    subpackage: 'views/wwcard',
    isNew: true
  },
  {
    //会员登录
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/memberlogin\\/index",
    path: '/member_login/index_c/index',
    subpackage: 'newPackage',
    isNew: true,
  },
  {
    //开卡——index
    rule: "mallcoo.cn\\/a\\/user\\/\\d*\\/obc",
    path: "/obc/index_c/index",
    subpackage: 'views/user',
    retain: false
  },
  {
    //支付宝海报
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/wdjn\\/zfbPoster",
    path: '/zfbPoster/index',
    subpackage: 'newPackage',
    isNew: true,
  },
  {
    //支付宝微信海报
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/wdjn\\/payPoster",
    path: '/payPoster/index',
    subpackage: 'newPackage',
    isNew: true,
  },
  {
    //抽奖列表
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/wdjn\\/tasklist",
    path: '/tasklist/index',
    subpackage: 'newPackage',
    isNew: true,
  },
  {
    //品牌列表
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/wdjn\\/brandlist",
    path: '/brandlist/index',
    subpackage: 'newPackage',
    isNew: true,
  },
  {
    //授权会员
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/wdjn\\/autorpg",
    path: '/autorpg/index',
    subpackage: 'newPackage',
    isNew: true,
  }
]

module.exports = customRoute
