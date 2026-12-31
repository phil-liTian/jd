const customRoute = [
  {
    //个人中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
    auth: false,
    meta: {
      businessSrc: 16
    }
  },
  {
    //首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/views/home/index_c/index',
    auth: false,
    isHome: true,
    meta: {
      businessSrc: 15
    }
  },
  {
    // 个人信息
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/cardinfo',
    path: '/cardinfo_c/index',
    subpackage: 'views/user',
    meta: {
      businessSrc: 16
    }
  },
    //支付页跳转
    {
      rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/redirect\\/pay',
      path: '/pay/index',
      subpackage: 'views/redirect',
      isNew: true,
      // auth: false
      meta:{
        businessSrc: 20000
      }
    },
      //第三方中间页跳转
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/redirect\\/thirdparty',
    path: '/thirdparty/index',
    subpackage: 'views/redirect',
    isNew: true,
    // auth: true,
    meta:{
      businessSrc: 20000
    }
  },
  // 自助积分
  {
    "rule": "((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral\\?))",
    "path": "/selfintegral_c/index",
    "auth": true,
    "subpackage": "views/user",
    "meta": {
      "businessSrc": 19
    }
  },
  // 上传小票
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/sj\\/userinfoSubmit',
    path: '/customUserinfoSubmit/index',
    subpackage: "views/user",
    isNew: true,
    auth: true,
    meta:{
      businessSrc: 20000
    }
  },
  // 上传小票成功
  {
    "rule": "mallcoo.cn\\/a\\/user\\/\\d*\\/selfIntegralok\\?",
    "path": "/selfintegralok_c/index",
    "subpackage": "views/user",
    "auth": true,
    "meta": {
      "businessSrc": 19
    }
  }
]
module.exports = customRoute
