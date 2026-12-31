const customRoute = [
  // {
  //   //会员信息
  //   rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/obc',
  //   path: '/obc/index_c/index',
  //   subpackage: 'views/user',
  //   auth: true,
  //   meta: {
  //     businessSrc: 99999
  //   },
  // },
  // {
  //   // 验证手机
  //   rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/obc\\/validate',
  //   path: '/obc/validate_c/index',
  //   subpackage: 'views/user',
  //   auth: false,
  //   isNew: true,
  //   meta: {
  //     businessSrc: 99999,
  //   },
  // },

  // {
  //   // 绑卡
  //   rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/obc\\/changecard',
  //   path: '/obc/choosecard_c/choosecard',
  //   subpackage: 'views/user',
  //   auth: false,
  //   meta: {
  //     businessSrc: 99999,
  //   },
  // },
  // {
  //   // 修改密码
  //   rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/obc\\/password',
  //   path: '/obc/password_c/password',
  //   subpackage: 'views/user',
  //   auth: false,
  //   meta: {
  //     businessSrc: 99999,
  //   },
  // },
  {
    // 储值卡领取券
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/deposit\\/ReceivingCoupons',
    path: '/receivingcoupons/index',
    subpackage: 'newPackage',
    auth: true,
    isNew: true,
    'meta': {
      'businessSrc': 20000,
    },
  },
  {
    // 储值卡
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/deposit\\/storedvaluecard',
    path: '/storedvaluecard/index/index',
    isNew: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 20000,
    },
  },
  {
    // 发红包
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/deposit\\/sendpacket',
    path: '/redpackets/sendpacket/index',
    isNew: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 20000,
    },
  },
  {
    // 领红包
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/deposit\\/receivepacket',
    path: '/redpackets/receivepacket/index',
    isNew: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 20000,
    },
  },
  {
    // 支付成功
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/deposit\\/paysuccess',
    path: '/redpackets/paysuccess/index',
    isNew: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 20000,
    },
  },
  {
    // 储值卡支付
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/card\\/cardPay',
    path: '/card/cardPay/index',
    isNew: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 20000,
    },
  },
  {
    // 储值卡支付 订单详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/deposit\\/payOrder',
    path: '/card/payOrder/index',
    isNew: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 20000,
    },
  },
  {
    // 储值卡支付 订单列表
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/deposit\\/orderList',
    path: '/card/orderList/index',
    isNew: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 20000,
    },
  },
  {
    // 兑换积分
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/exchange\\/changeHome',
    path: '/exchange/changeHome/index',
    isNew: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 20000,
    },
  },
  {
    // 兑换成功
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/exchange\\/changeSuccess',
    path: '/exchange/changeSuccess/index',
    isNew: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 20000,
    },
  },
  {
    // 个人中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
    'meta': {
      'showPopJifen': true,
      businessSrc: 16,
    },
  },
]
module.exports = customRoute
