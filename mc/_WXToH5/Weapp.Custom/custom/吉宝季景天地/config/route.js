const customRoute = [
  {
    //首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/views/home/index_c/index',
    auth: false,
    isHome: true,
    "meta": {
      "businessSrc": 15
    }
  },
  {
    //用户中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
    isNew: true,
    "meta": {
      "businessSrc": 16
    }
  },
  {
    // 积分共享首页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/pointTransfer/index',
    path: '/pointTransfer/index/index',
    subpackage: 'views/user',
    isNew: true,
    "meta": {
      "businessSrc": 20000
    }
  },
  {
    // 积分共享记录页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/pointTransfer/record',
    path: '/pointTransfer/record/index',
    subpackage: 'views/user',
    isNew: true,
    "meta": {
      "businessSrc": 20000
    }
  },
  {
    // 绿色低碳首页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/lowCarbon/index',
    path: '/index/index',
    subpackage: 'views/lowCarbon',
    isNew: true,
    "meta": {
      "businessSrc": 20000
    }
  },
  {
    // 绿色低碳记录页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/lowCarbon/record',
    path: '/record/index',
    subpackage: 'views/lowCarbon',
    isNew: true,
    "meta": {
      "businessSrc": 20000
    }
  },
  {
    // 会员攻略
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/member/rights',
    path: '/rights/index',
    subpackage: 'newPackage',
    isNew: true,
    "meta": {
      "businessSrc": 20000
    }
  },
  {
    rule: "((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral\\?))",
    path: "/selfintegral_c/index",
    auth: true,
    subpackage: 'views/user',
    isNew: true,
    "meta": {
      "businessSrc": 19
    }
  }

]
module.exports = customRoute
