const customRoute = [
  {
    // 首页
    rule: "(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)",
    path: "/views/home/index_c/index",
    auth: false,
    isHome: true,
    meta: {
      businessSrc: 15,
    },
  },
  {
    // 用户中心
    rule: "mallcoo.cn\\/a\\/user\\/\\d*\\/center",
    path: "/center_c/center",
    subpackage: "views/user",
    meta: {
      businessSrc: 16,
    },
  },

  {
    // 自定义页面
    rule: "mallcoo.cn\\/a\\/view\\/\\d*\\/page\\/index",
    path: "/index",
    subpackage: "views/index_c",
    auth: false,
    meta: {
      businessSrc: 17,
    },
  },
  {
    // 勋章认证
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/ytg/medalCertification",
    path: "/medalCertification/index",
    isNew: true,
    auth: true,
    subpackage: "newPackage",
    meta: {
      businessSrc: 20018,
    },
  },
  // 定制活动列表页
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/ydg/activityList",
    path: "/list/index",
    isNew: true,
    subpackage: "newPackage",
    meta: {
      businessSrc: 20019,
    },
  },
  // 定制活动详情页
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/ydg/detail",
    path: "/detail/detail",
    isNew: true,
    subpackage: "newPackage",
    meta: {
      businessSrc: 20019,
      hasRef: true,
      businessSrcKey: "id",
    },
  },
  // 定制信息确认页
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/ydg/joininfor",
    path: "/joininfor/index",
    isNew: true,
    subpackage: "newPackage",
    meta: {
      businessSrc: 20019,
    },
  },
  // 定制报名记录页
  {
    rule: "mallcoo.cn\\/a\\/hui\\/\\d*\\/activity/SignUpRecord",
    path: "/record_c/index",
    isNew: true,
    subpackage: "views/activity",
    meta: {
      businessSrc: 7,
    },
  },
  // 定制报名详情
  {
    rule: "mallcoo.cn\\/a\\/hui\\/\\d*\\/activity/SignUpDetail",
    path: "/record_c/detail",
    isNew: true,
    subpackage: "views/activity",
    meta: {
      hasRef: true,
      businessSrc: 7,
      businessSrcKey: "id",
    },
  },
  // 定制支付结果
  {
    rule: "mallcoo.cn\\/a\\/hui\\/\\d*\\/activity/payresult",
    path: "/record_c/result",
    isNew: true,
    subpackage: "views/activity",
    meta: {
      businessSrc: 7,
    },
  },
  // 月租车
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/ydg/hireCar",
    path: "/hireCar/index",
    isNew: true,
    subpackage: "newPackage",
    meta: {
      businessSrc: 20020,
    },
  },
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/ydg/applyRecord",
    path: "/applyRecord/index",
    isNew: true,
    subpackage: "newPackage",
    meta: {
      businessSrc: 20020,
    },
  },
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/ydg/orderRecord",
    path: "/orderRecord/index",
    isNew: true,
    subpackage: "newPackage",
    meta: {
      businessSrc: 20020,
    },
  },
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/ydg/applyHire",
    path: "/applyHire/index",
    isNew: true,
    subpackage: "newPackage",
    meta: {
      businessSrc: 20020,
    },
  },
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/ydg/buyCard",
    path: "/buyCard/index",
    isNew: true,
    subpackage: "newPackage",
    meta: {
      businessSrc: 20020,
    },
  },
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/ydg/buyResult",
    path: "/buyResult/index",
    isNew: true,
    subpackage: "newPackage",
    meta: {
      businessSrc: 20020,
    },
  },
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/ydg/orderDetail",
    path: "/orderDetail/index",
    isNew: true,
    subpackage: "newPackage",
    meta: {
      businessSrc: 20020,
      hasRef: true,
      businessSrcKey: "id",
    },
  },

  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/ydg/invoinceRecord",
    path: "/invoinceRecord/index",
    isNew: true,
    subpackage: "newPackage",
    meta: {
      businessSrc: 20020,
    },
  },
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/ydg/applyInvoince",
    path: "/applyInvoince/index",
    isNew: true,
    subpackage: "newPackage",
    meta: {
      businessSrc: 20020,
    },
  },

  // 定制 会员权益
  {
    rule: "mallcoo.cn\\/a\\/user\\/\\d*\\/Right\\/Privilege",
    path: "/right/privilege/index/index",
    auth: true,
    subpackage: "newPackage",
    meta: {
      businessSrc: 16,
    },
  },
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/ydg/shoplist",
    path: "/shoplist/index",
    isNew: true,
    subpackage: "newPackage",
    meta: {
      businessSrc: 20021,
    },
  },
  {
    rule:
      "((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral\\?))",
    path: "/user/selfintegral/index",
    auth: true,
    subpackage: "newPackage",
    meta: {
      businessSrc: 19,
    },
  },
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/ydg\\/selfintegralDetail",
    path: "/user/selfintegralDetail/index",
    auth: true,
    subpackage: "newPackage",
    isNew: true,
    meta: {
      businessSrc: 19,
    },
  },
  // 打卡签到
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/ydg/clockIn",
    path: "/clockIn/index",
    isNew: true,
    subpackage: "newPackage",
    meta: {
      businessSrc: 20022,
    },
  },
  // 精选店铺
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/selectedShopList",
    path: "/selectedShopList/index",
    isNew: true,
    subpackage: "views/index_c",
    meta: {
      mrk: "827aa0",
      businessSrc: 20000,
    },
  },
  /* 人气臻品 */
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/starProductsList",
    path: "/starProductsList/index",
    isNew: true,
    subpackage: "views/index_c",
    meta: {
      mrk: "810700",
      businessSrc: 20000,
    },
  },
  /* 当季上新 */
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/newSeasonList",
    path: "/newSeasonList/index",
    isNew: true,
    subpackage: "views/index_c",
    meta: {
      mrk: "db8308",
      businessSrc: 20000,
    },
  },
  /* 新店速递 */
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/newArrivalList",
    path: "/newArrivalList/index",
    isNew: true,
    subpackage: "views/index_c",
    meta: {
      mrk: "f1858b",
      businessSrc: 20000,
    },
  },
  // 绿意生活

  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/ydg\\/greenlife\\/index",
    path: "/green/index/index",
    isNew: true,
    auth: true,
    subpackage: "newPackage",
    meta: {
      mrk: "9a28eb",
    },
  },
  // 绿意生活扫码
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/ydg\\/greenlife\\/scan",
    path: "/green/scan/index",
    isNew: true,
    auth: true,
    subpackage: "newPackage",
    meta: {
      mrk: "902e54",
    },
  },
  // 绿意生活记录
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/ydg\\/greenlife\\/record",
    path: "/green/record/index",
    isNew: true,
    auth: true,
    subpackage: "newPackage",
    meta: {
      mrk: "f9e91e",
    },
  },
  // 绿意生活排名
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/ydg\\/greenlife\\/rank",
    path: "/green/rank/index",
    isNew: true,
    auth: true,
    subpackage: "newPackage",
    meta: {
      mrk: "97d163",
    },
  },
  // 绿意生活-礼品列表
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/ydg\\/gift\\/index",
    path: "/gift/index/index",
    isNew: true,
    subpackage: "newPackage",
    meta: {
      businessSrc: 2,
    },
  },
  // 绿意生活-礼品详情
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/ydg\\/gift\\/detail",
    path: "/gift/detail/detail",
    isNew: true,
    subpackage: "newPackage",
    meta: {
      businessSrc: 2,
    },
  },
  // 绿意生活-礼品确认订单
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/ydg\\/gift\\/Exchange",
    path: "/gift/confirm/confirm",
    isNew: true,
    auth: true,
    subpackage: "newPackage",
    meta: {
      businessSrc: 2,
    },
  },
  // 绿意生活-礼品兑换记录详情
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/ydg\\/gift\\/recorddetail",
    path: "/gift/order/detail",
    isNew: true,
    auth: true,
    subpackage: "newPackage",
    meta: {
      businessSrc: 2,
    },
  },
  // 绿意生活-礼品兑换记录
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/ydg\\/gift\\/record",
    path: "/gift/order/list",
    isNew: true,
    auth: true,
    subpackage: "newPackage",
    meta: {
      businessSrc: 2,
    },
  },
  // 绿意生活-礼品兑换成功页
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/ydg\\/gift\\/result",
    path: "/gift/payresult/result",
    isNew: true,
    auth: true,
    subpackage: "newPackage",
    meta: {
      businessSrc: 2,
    },
  },
  // 绿意生活-礼品兑换申请退款
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/ydg\\/gift\\/refund\\/apply",
    path: "/gift/refund/apply/index",
    isNew: true,
    auth: true,
    subpackage: "newPackage",
    meta: {
      businessSrc: 2,
    },
  },
  // 绿意生活-礼品兑换退款详情
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/ydg\\/gift\\/refund\\/detail",
    path: "/gift/refund/detail/index",
    isNew: true,
    auth: true,
    subpackage: "newPackage",
    meta: {
      businessSrc: 2,
    },
  },
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/redirect\\/thirdparty",
    path: "/thirdparty/index",
    subpackage: "views/redirect",
    isNew: true,
    // auth: true,
    meta: {
      businessSrc: 20000,
    },
  }, //https://m.mallcoo.cn/a/custom/11124/tgl/yuanjing
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/tgl\\/yuanjing",
    path: "/index/index",
    subpackage: "views/yuanjing",
    isNew: true,
    // auth: true,
    meta: {
      mrk: "1dc6b5",
      businessSrc: 20000,
    },
  },
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/tgl\\/yuanjingTransfer",
    path: "/transfer/index",
    subpackage: "views/yuanjing",
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // 积分换礼列表
    rule: "((mallcoo.cn\\/a\\/gift\\/\\d*(|\\/list)$)|(mallcoo.cn\\/a\\/gift\\/\\d*(|\\/list)\\?))",
    path: "/index_c/index",
    subpackage: "views/gift",
    isNew: true,
  }
]
module.exports = customRoute
