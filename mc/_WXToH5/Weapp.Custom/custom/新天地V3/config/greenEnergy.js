module.exports = [
  {
    /* 首页 */
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/greenEnergy\\/index",
    path: "/index/index",
    shortRule: "\\d*\\/greenEnergy\\/index",
    isNew: true,
    auth: true,
    subpackage: "views/greenEnergy",
    meta: {
      businessSrc: 20000,
    },
  },
  /* 我的证书 */
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/greenEnergy\\/myCertificate",
    path: "/myCertificate/index",
    shortRule: "\\d*\\/greenEnergy\\/myCertificate",
    isNew: true,
    auth: true,
    subpackage: "views/greenEnergy",
    meta: {
      businessSrc: 20000,
    },
  },
  /* 商户列表 */
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/greenEnergy\\/shoppingList",
    path: "/shoppingList/index",
    shortRule: "\\d*\\/greenEnergy\\/shoppingList",
    isNew: true,
    subpackage: "views/greenEnergy",
    meta: {
      businessSrc: 20000,
    },
  },
  /* 商户详情 */
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/greenEnergy\\/shoppingDetail",
    path: "/shoppingDetail/index",
    shortRule: "\\d*\\/greenEnergy\\/shoppingDetail",
    isNew: true,
    subpackage: "views/greenEnergy",
    meta: {
      businessSrc: 20000,
    },
  },
  /* 捐赠列表 */
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/greenEnergy\\/donationList",
    path: "/donationList/index",
    shortRule: "\\d*\\/greenEnergy\\/donationList",
    isNew: true,
    subpackage: "views/greenEnergy",
    meta: {
      businessSrc: 20000,
    },
  },
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/greenEnergy\\/donationDetail",
    path: "/donationDetail/index",
    shortRule: "\\d*\\/greenEnergy\\/donationDetail",
    isNew: true,
    subpackage: "views/greenEnergy",
    meta: {
      businessSrc: 20000,
    },
  },
  /* 个人中心 */
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/greenEnergy\\/user",
    path: "/user/index",
    shortRule: "\\d*\\/greenEnergy\\/user",
    isNew: true,
    auth: true,
    subpackage: "views/greenEnergy",
    meta: {
      businessSrc: 20000,
    },
  },
  /* 攻略 */
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/greenEnergy\\/strategy",
    path: "/strategy/index",
    shortRule: "\\d*\\/greenEnergy\\/strategy",
    isNew: true,
    subpackage: "views/greenEnergy",
    meta: {
      businessSrc: 20000,
    },
  },
  /* 积分兑换绿心 */
  {
    rule:
      "mallcoo.cn\\/a\\/custom\\/\\d*\\/greenEnergy\\/jifenExchangeGreenEnergy",
    path: "/jifenExchangeGreenEnergy/index",
    shortRule: "\\d*\\/greenEnergy\\/jifenExchangeGreenEnergy",
    isNew: true,
    auth: true,
    subpackage: "views/greenEnergy",
    meta: {
      businessSrc: 20000,
    },
  },
  /* 排行榜 */
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/greenEnergy\\/rank",
    path: "/rank/index",
    shortRule: "\\d*\\/greenEnergy\\/rank",
    isNew: true,
    auth: true,
    subpackage: "views/greenEnergy",
    meta: {
      businessSrc: 20000,
    },
  },
  /* 绿心明细 */
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/greenEnergy\\/valueDetail",
    path: "/valueDetail/index",
    shortRule: "\\d*\\/greenEnergy\\/valueDetail",
    isNew: true,
    auth: true,
    subpackage: "views/greenEnergy",
    meta: {
      businessSrc: 20000,
    },
  },
  /* 活动列表 */
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/greenEnergy\\/activityList",
    path: "/activityList/index",
    shortRule: "\\d*\\/greenEnergy\\/activityList",
    isNew: true,
    auth: true,
    subpackage: "views/greenEnergy",
    meta: {
      businessSrc: 20000,
    },
  },
  /* 积分换礼列表 */
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/greenEnergy\\/giftList",
    path: "/giftList/index",
    shortRule: "\\d*\\/greenEnergy\\/giftList",
    isNew: true,
    auth: true,
    subpackage: "views/greenEnergy",
    meta: {
      businessSrc: 20000,
    },
  },
  {
    //活动-报名记录
    rule: "mallcoo.cn\\/a\\/hui\\/\\d*\\/activity\\/greenEnergySignUpRecord",
    path: "/activity/record/greenEnergyIndex/index",
    auth: true,
    subpackage: "newPackage",
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    //车场-绑定车辆-缴费
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/park\\/vehicleHub",
    path: "/VehicleHub/VehicleHub",
    auth: true,
    subpackage: "views/park",
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    //文章-文章列表聚合页
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/content\\/articelist",
    path: "/service/articlelist/index",
    auth: false,
    subpackage: "views/content",
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
]
