const customRoute = [
  {
    /* 积分兑换 */
    rule: '/a\\/custom\\/\\d*\\/exchangePoint/index',
    path: '/exchangePoint/index',
    auth: true,
    subpackage: 'views/user',
    isNew: true,
    meta: {
      mrk: '715b9e',
    },
  },
  {
    /* 兑换记录 */
    rule: '/a\\/custom\\/\\d*\\/exchangePoint/record',
    path: '/exchangePoint/record/index',
    auth: true,
    subpackage: 'views/user',
    isNew: true,
    meta: {
      mrk: '29f51f',
    },
  },
  {
    //活动分类
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/index',
    path: '/index_c/index',
    subpackage: 'views/promotion',
    'meta': {
      'businessSrc': 8,
    },
  },
  {
    //活动列表
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/list.*(\\?|&)t=1',
    path: '/list_c/index',
    subpackage: 'views/activity',
    'meta': {
      'businessSrc': 7,
    },
  },
  {
    //个人中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
    'meta': {
      'businessSrc': 16,
    },
  },
  {
    //礼品列表
    rule: '((mallcoo.cn\\/a\\/gift\\/\\d*(|\\/list)$)|(mallcoo.cn\\/a\\/gift\\/\\d*(|\\/list)\\?))',
    path: '/index_c/index',
    subpackage: 'views/gift',
    'meta': {
      'businessSrc': 2,
    },
  },
  {
    //自助积分
    rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral\\?))',
    path: '/selfintegral_c/index',
    auth: true,
    subpackage: 'views/user',
    'meta': {
      'businessSrc': 19,
    },
  },
  // {
  //   //拍照积分 表单提交页面（自助积分）
  //   rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/userinfosubmit',
  //   path: '/photo/index/index',
  //   auth: true,
  //   subpackage: 'custom',
  //   "meta": {
  //     "businessSrc": 19
  //   }
  // },
  // { //迁移到标准版
  //   //积分领取
  //   rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/point\\/index',
  //   path: '/custom/point/index',
  //   isNew: true,
  //   auth: true,
  // },
]
module.exports = customRoute
