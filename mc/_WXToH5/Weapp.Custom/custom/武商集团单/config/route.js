const customRoute = [
  {
    // 开绑卡成功页
    rule: 'mallcoo.cn\\/a\\/user\\/(10135|10008|10822|10748|10572|10244|10757|10750|10747|10714|10486|10138)\\/success',
    subpackage: 'views/user',
    path: '/obc/success_c/success',
    isNew: true,
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/invite\\/index',
    subpackage: 'views/content',
    path: '/invitereward_c/index/index',
    auth: true,
    meta: {
      businessSrc: 23,
    },
  },
  // 邀请记录
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/invite\\/record',
    subpackage: 'views/content',
    path: '/invitereward_c/inviterecord/index',
    auth: true,
    meta: {
      businessSrc: 23,
    },
  },
  {
    // 邀请奖励
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/invite\\/reward',
    subpackage: 'views/content',
    path: '/invitereward_c/rewardlist/index',
    auth: true,
    meta: {
      businessSrc: 23,
    },
  },
  {
    // 邀请海报
    rule: 'mallcoo.cn\\/a\\/custom\\/10244\\/invite\\/poster',
    subpackage: 'views/content',
    shortRule: '10244\\/ivt\\/pst',
    path: '/invitereward_c/poster_10244/index',
    isNew: true,
  },
  {
    // 邀请海报
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/invite\\/poster',
    subpackage: 'views/content',
    shortRule: '\\d*\\/ivt\\/pst',
    path: '/invitereward_c/poster/index',
    meta: {
      businessSrc: 23,
    },
  },
  {
    // 开卡——换绑
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/\\/changecard',
    subpackage: 'views/user',
    path: '/obc/choosecard/choosecard',
    isNew: true,
    replaceattr: true,
  },
  {
    // 绑换卡页面
    rule: 'mallcoo.cn\\/a\\/user\\/(10138|10135|10008|10822|10748|10572|10244|10757|10750|10747|10714|10486)\\/obc',
    subpackage: 'views/user',
    path: '/obc/index_c/index',
    isNew: true,
  },
  {
    // 10822 10757 10750 10748 10747 10714 10573 10572 10486 10244
    // 定制券列表
    rule:
      '((mallcoo.cn\\/a\\/coupon\\/(10138|10008|10135|10714|10750|10822|10757|10748|10747|10573|10572|10486|10244)$)|(mallcoo.cn\\/a\\/coupon\\/(10138|10008|10135|10714|10750|10822|10757|10748|10747|10573|10572|10486|10244)\\?)|(mallcoo.cn\\/a\\/coupon\\/(10138|10008|10135|10714|10750|10822|10757|10748|10747|10573|10572|10486|10244)\\/mycoupon\\/index))',
    subpackage: 'views/coupon',
    path: '/mycoupon_10714/index',
    auth: true,
    isNew: true,
  },
  {
    // 定制券列表
    rule: '((mallcoo.cn\\/a\\/coupon\\/\\d*$)|(mallcoo.cn\\/a\\/coupon\\/\\d*\\?)|(mallcoo.cn\\/a\\/coupon\\/\\d*\\/mycoupon\\/index))',
    subpackage: 'views/coupon',
    path: '/mycoupon_c/index',
    auth: true,
  },
  {
    // 定制券详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/coupondetail',
    subpackage: 'views/coupon',
    path: '/TicketDetail/index',
    auth: true,
    isNew: true,
  },
  {
    // 定制券详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/couponUsedLog',
    subpackage: 'views/coupon',
    path: '/usedLog/index',
    auth: true,
    isNew: true,
  },
  {
    // 首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/views/home/index_c/index',
    auth: false,
    isHome: true,
    meta: {
      showPopJifen: 1,
      businessSrc: 15,
    },
  },
  {
    // 用户中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    auth: false,
    subpackage: 'views/user',
    meta: {
      showPopJifen: 2,
      businessSrc: 16,
    },
  },
  {
    // 我的消费
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/consume',
    path: '/consume/index',
    auth: false,
    subpackage: 'newPackage',
    isNew: true,
  },
  {
    // 我的权益
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/myRights',
    path: '/myRights/index',
    auth: false,
    subpackage: 'newPackage',
    isNew: true,
  },
  {
    // 自助积分
    rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral\\?))',
    path: '/selfintegral_c/index',
    subpackage: 'views/user',
    auth: true,
    meta: {
      businessSrc: 19,
    },
  },
  {
    // 完善用户资料
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/cardinfo',
    path: '/cardinfo_c/index',
    subpackage: 'views/user',
    meta: {
      businessSrc: 16,
    },
  },
  // 积分明细
  {
    rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list\\?))',
    path: '/point/list_c/index',
    auth: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 16,
    },
  },
  {
    // 礼品详情
    rule: 'mallcoo.cn\\/a\\/gift\\/\\d*\\/detail',
    shortRule: '\\d*\\/gift\\/det',
    path: '/detail_c/detail',
    subpackage: 'views/gift',
    auth: true,
    meta: {
      hasRef: true,
      businessSrc: 2,
      businessSrcKey: 'gid',
    },
  },
  // {
  //   // 积分换礼详情
  //   rule: 'mallcoo.cn\\/a\\/gift\\/\\d*\\/detail',
  //   path: '/detail_c/detail',
  //   subpackage: 'views/gift',
  //   isNew: true,
  // },
]
module.exports = customRoute
