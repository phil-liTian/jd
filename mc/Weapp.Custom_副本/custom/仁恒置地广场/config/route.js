const customRoute = [
  {
    // 品牌列表
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/rhzd\\/authorLogin',
    path: '/authorLogin/index',
    subpackage: 'newPackage',
    isNew: true,
  },
  {
    // 首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/views/home/index_c/index',
    auth: false,
    isHome: true,
  },
  {
    // 商户列表
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/shop\\/list',
    path: '/index_c/index',
    subpackage: 'views/shop',
    meta: {
      businessSrc: 34,
    },
  },
  {
    // 用户中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    auth: false,
    subpackage: 'views/user',
  },
  {
    // 注册
    rule: 'mallcoo.cn\\/a\\/user\\/(12243|10296)/Register',
    path: '/pages/identity_12243/identity',
     meta: { businessSrc: 99999 }, 
  },
  {
    // 登录
    rule: 'mallcoo.cn\\/a\\/user\\/(12243|10296)/Login',
    path: '/pages/identity_12243/identity',
    meta: { businessSrc: 99999 }, 
  },
  {
    //商场选择
    rule: '/a\\/home\\/\\d*\\/chooseMall\\/index',
    path: '/views/home/chooseMall_c/index',
    meta: {
      businessSrc: 15,
    },
  },
]

module.exports = customRoute
