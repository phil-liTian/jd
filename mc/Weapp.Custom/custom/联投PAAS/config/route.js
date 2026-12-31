const customRoute = [
  {
    rule: "/a\\/custom\\/\\d*\\/memberLevel/index",
    path: "/memberLevel/index",
    auth: true,
    subpackage: "newPackage",
    isHome: false,
    isNew: true,
  },
  {
    rule: "/a\\/custom\\/\\d*\\/levelIntroduction/index",
    path: "/levelIntroduction/index",
    auth: true,
    subpackage: "newPackage",
    isHome: false,
    isNew: true,
  },
  {
    rule: "/a\\/custom\\/\\d*\\/enjoyBenefits/index",
    path: "/enjoyBenefits/index",
    auth: true,
    subpackage: "newPackage",
    isHome: false,
    isNew: true,
  },
  {
    rule: "/a\\/custom\\/\\d*\\/newProductList/list",
    path: "/newProductList/list",
    auth: true,
    subpackage: "newPackage",
    isHome: false,
    isNew: true,
  },

  {
    // 券包列表
    rule:
      "((mallcoo.cn\\/a\\/coupon\\/\\d*$)|(mallcoo.cn\\/a\\/coupon\\/\\d*\\?)|(mallcoo.cn\\/a\\/coupon\\/\\d*\\/mycoupon\\/index))",
    path: "/mycoupon/index_c",
    auth: true,
    subpackage: "views/coupon",
    meta: {
      businessSrc: 31,
    },
    isNew: true,
  },
  {
    //礼品列表
    rule: "((/a\\/gift\\/\\d*(|\\/list)$)|(/a\\/gift\\/\\d*(|\\/list)\\?))",
    path: "/index_c/index",
    subpackage: "views/gift",
    auth: true,
    meta: {
      businessSrc: 2,
    },
    isNew: true,
  },
  {
    //兑换记录
    rule: "/a\\/gift\\/\\d*\\/record",
    path: "/order/list_c",
    subpackage: "views/gift",
    auth: true,
    meta: {
      businessSrc: 2,
    },
    isNew: true,
  },
  {
    //团购列表
    rule: "/a\\/tuan\\/\\d*\\/tuan\\/index",
    path: "/index_c/index",
    subpackage: "views/tuan",
    meta: {
      businessSrc: 4,
    },
    isNew: true,
  },
  {
    //活动优惠分类
    rule: "/a\\/hui\\/\\d*\\/promotion\\/index",
    path: "/index_c/index",
    subpackage: "views/promotion",
    meta: {
      businessSrc: 8,
    },
    isNew: true,
  },
  {
    //团购订单列表
    rule: "/a\\/tuan\\/\\d*\\/order\\/index",
    path: "/order/index_c/index",
    subpackage: "views/tuan",
    auth: true,
    meta: {
      businessSrc: 4,
    },
    isNew: true,
  },
  {
    //中奖记录
    rule: "/a\\/lipstickmachine\\/\\d*\\/winninglist\\/index",
    path: "/winninglist/index_c",
    subpackage: "views/lipstickmachine",
    auth: true,
    meta: {
      businessSrc: 16,
    },
    isNew: true,
  },
  {
    //报名记录
    rule: "/a\\/hui\\/\\d*\\/activity\\/SignUpRecord",
    path: "/record/index_c",
    subpackage: "views/activity",
    auth: true,
    meta: {
      businessSrc: 7,
    },
    isNew: true,
  },
  {
    //活动列表
    rule: "/a\\/hui\\/\\d*\\/promotion\\/list.*(\\?|&)t=1",
    path: "/list_c/index",
    subpackage: "views/activity",
    meta: {
      businessSrc: 7,
    },
    isNew: true,
  },
  {
    //优惠券领取记录
    rule: "/a\\/hui\\/\\d*\\/promotion\\/prizelist",
    path: "/couponRecords_c/couponRecords",
    subpackage: "views/promotion",
    meta: {
      businessSrc: 8,
    },
    isNew: true,
  },

  {
    //二级分类-商城列表
    rule: "/a\\/shopping\\/\\d*\\/product\\/list",
    path: "/product/list_c/list",
    subpackage: "views/shopping",
    auth: true,
    meta: {
      businessSrc: 3,
    },
    isNew: true,
  },
  {
    //订单确认页面
    rule: "/a\\/shopping\\/\\d*\\/order\\/confirm",
    path: "/order/confirm_c/index",
    subpackage: "views/shopping",
    auth: true,
    meta: {
      businessSrc: 3,
    },
    isNew: true,
  },
  {
    //积分商场首页
    //积分商场首页支持匹配https://m./a/shopping/10008?__r=310
    rule:
      "((/a\\/shopping\\/\\d*$)|(/a\\/shopping\\/\\d*\\?)|(/a\\/shopping\\/\\d*\\/home))",
    path: "/home_c/index",
    subpackage: "views/shopping",
    meta: {
      businessSrc: 3,
    },
    isNew: true,
  },
  {
    //账户设置
    rule: "/a\\/user\\/\\d*\\/info",
    path: "/info_c/index",
    subpackage: "views/user",
    auth: true,
    meta: {
      businessSrc: 16,
    },
    isNew: true,
  },
  {
    //订单列表
    rule: "/a\\/shopping\\/\\d*\\/order\\/list",
    path: "/order/list_c/index",
    subpackage: "views/shopping",
    auth: true,
    meta: {
      businessSrc: 3,
    },
    isNew: true,
  },
  //邀请首页
  {
    rule: "/a\\/custom\\/\\d*\\/invite\\/index",
    path: "/views/invitereward/index_c/index",
    auth: true,
    meta: {
      businessSrc: 23,
    },
    isNew: true,
  },
  {
    //邀请海报
    rule: "/a\\/custom\\/\\d*\\/invite\\/poster",
    shortRule: "\\d*\\/ivt\\/pst",
    path: "/views/invitereward/poster_c/index",
    meta: {
      businessSrc: 23,
    },
    isNew: true,
  },
  {
    rule: "/a\\/custom\\/\\d*\\/invite\\/record",
    path: "/views/invitereward/inviterecord_c/index",
    auth: true,
    isNew: true,
    meta: {
      businessSrc: 23,
    },
  },
  {
    //邀请奖励
    rule: "/a\\/custom\\/\\d*\\/invite\\/reward",
    path: "/views/invitereward/rewardlist_c/index",
    auth: true,
    meta: {
      businessSrc: 23,
    },
    isNew: true,
  },
  {
    rule:
      "((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral\\?))",
    path: "/selfintegral_c/index",
    subpackage: "views/user",
    auth: true,
    isNew: true,
    meta: {
      businessSrc: 19,
    },
  },
  {
    //权益详情2.0
    rule: "/a\\/user\\/\\d*\\/Rightdetail\\/PrivilegeDetail",
    path: "/right/privilege/detail_c/detail",
    subpackage: "views/user",
    auth: true,
    meta: {
      businessSrc: 16,
    },
    isNew: true,
  },
  {
    //搜索页面
    rule: "/a\\/shopping\\/\\d*\\/product\\/search",
    // path: '/views/shopping/product/search/index',
    path: "/product/search/index",
    subpackage: "views/shopping",
    meta: {
      businessSrc: 3,
    },
  },
  {
    //搜索结果页面
    rule: "/a\\/shopping\\/\\d*\\/searchresult\\/list\\?",
    path: "/product/searchresult/list",
    subpackage: "views/shopping",
    meta: {
      businessSrc: 3,
    },
    isNew: true,
  },

  {
    // Ticket登录空白页（第三方小程序跳转）
    rule: "/a\\/custom\\/\\d*\\/identity\\/ticketAuth",
    path: "/identity/ticketAuth",
    subpackage: "pages",
    auth: false,
    isNew: true,
  },
]
module.exports = customRoute
