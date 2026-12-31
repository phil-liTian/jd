const certificationRoute = require('./certificationRoute')
const customRoute = [
  ...certificationRoute,
  {
    // 小程序跳转
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/redirect/navigateToMiniProgram',
    path: '/redirect/redirect',
    isNew: true,
    subpackage: 'newPackage',
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 会员卡升级
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/df\\/upGrade',
    path: '/upGrade/index',
    isNew: true,
    subpackage: 'newPackage',
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/views/home/index_c/index',
    auth: false,
    isHome: true,
    'meta': {
      'showPopJifen': true,
      businessSrc: 15,
    },
  },
  {
    // 商户首页
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/shop\\/list',
    path: '/index_c/index',
    subpackage: 'views/shop',
    meta: { mrk: 'wsk_home/shop/list', businessSrc: 34 },
  },
  {
    // 用户中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
    'meta': {
      'showPopJifen': true,
      businessSrc: 16,
    },
  },
  {
    // 会员权益定制页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/dfxtd\\/rights$',
    path: '/rights_c/index',
    isNew: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 积分商场首页
    // 积分商场首页支持匹配https://m.mallcoo.cn/a/shopping/10008?__r=310
    rule: '((mallcoo.cn\\/a\\/shopping\\/\\d*$)|(mallcoo.cn\\/a\\/shopping\\/\\d*\\?)|(mallcoo.cn\\/a\\/shopping\\/\\d*\\/home))',
    path: '/home_c/index',
    subpackage: 'views/shopping',
    meta: { businessSrc: 3 },
  },
  {
    // 积分抵现动态二维码
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/pointcredit',
    path: '/pointcredit/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
  },
  {
    //邀新活动
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/DFXTD\\/inviteActivity',
    path: '/invite/index',
    isNew: true,
    subpackage: 'newPackage',
    meta: {
      businessSrc: 20000
    }
  },
]
module.exports = customRoute
