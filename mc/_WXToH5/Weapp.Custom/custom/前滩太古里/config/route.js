const parkRoute = require("./parkRoute.js")
const htoelParkRoute = require("./hotelParkRoute.js")
const gmRoute = require("./gmRoute.js")
const iceCreamMuseum = require("./iceCreamMuseum")
const commonRoute = require("./commonRoute")

const customRoute = [
  {
    // 首页
    rule: "(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)",
    path: "/views/home/index_c/index",
    auth: false,
    isHome: true,
  },
  {
    // 用户中心
    rule: "mallcoo.cn\\/a\\/user\\/\\d*\\/center",
    path: "/center_c/center",
    subpackage: "views/user",
    isNew: true,
  },
  {
    // 活动优惠列表
    rule: "mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/index",
    path: "/promotion/index/index",
    subpackage: "newPackage",
    isNew: true,
  },
  {
    // 活动日历页面
    rule: "mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/calendar",
    path: "/promotion/calendar_index/index",
    subpackage: "newPackage",
    isNew: true,
    meta: {
      businessSrc: 8,
    },
  },
  {
    // 活动优惠列表
    rule: "mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/list.*(\\?|&)t=2",
    path: "/promotion/list/list",
    subpackage: "newPackage",
    isNew: true,
  },
  {
    // 活动详情列表
    rule: "mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/detail",
    path: "/promotion/detail/detail",
    subpackage: "newPackage",
    isNew: true,
  },
  {
    // 活动券领取记录
    rule: "mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/prizelist",
    path: "/promotion/couponRecords/couponRecords",
    subpackage: "newPackage",
    isNew: true,
  },
  {
    // 活动列表
    rule: "mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/list.*(\\?|&)t=1",
    path: "/list_c/index",
    subpackage: "views/activity",
    isNew: true,
  },
  {
    // 活动详情
    rule: "mallcoo.cn\\/a\\/hui\\/\\d*\\/activity\\/detailV2",
    path: "/detail_c/detail",
    subpackage: "views/activity",
    isNew: true,
  },
  {
    // 场次选择
    rule: "mallcoo.cn\\/a\\/hui\\/\\d*\\/activity\\/DateChoice",
    path: "/join_c/join",
    auth: true,
    subpackage: "views/activity",
    isNew: true,
  },
  {
    // 报名信息填写
    rule: "mallcoo.cn\\/a\\/hui\\/\\d*\\/activity\\/signupV2",
    path: "/joininfor_c/index",
    auth: true,
    subpackage: "views/activity",
    isNew: true,
  },
  {
    // 确认信息
    rule: "mallcoo.cn\\/a\\/hui\\/\\d*\\/activity\\/InfoConfirm",
    path: "/joininfor_c/infoconfirm",
    auth: true,
    subpackage: "views/activity",
    isNew: true,
  },
  {
    // 报名结果
    rule: "mallcoo.cn\\/a\\/hui\\/\\d*\\/activity\\/SignUpResult",
    path: "/joininfor_c/infoend",
    auth: true,
    subpackage: "views/activity",
    isNew: true,
  },
  {
    // 报名记录
    rule: "mallcoo.cn\\/a\\/hui\\/\\d*\\/activity\\/SignUpRecord",
    path: "/record_c/index",
    auth: true,
    subpackage: "views/activity",
    isNew: true,
  },
  {
    // 活动详情
    rule: "mallcoo.cn\\/a\\/hui\\/\\d*\\/activity\\/SignUpDetail",
    path: "/record_c/detail",
    auth: true,
    subpackage: "views/activity",
    isNew: true,
  },
  {
    // 支付结果
    rule: "mallcoo.cn\\/a\\/hui\\/\\d*\\/activity\\/payresult",
    path: "/record_c/result",
    auth: true,
    subpackage: "views/activity",
    isNew: true,
  },

  {
    // 积分换礼列表
    rule:
      "((mallcoo.cn\\/a\\/gift\\/\\d*(|\\/list)$)|(mallcoo.cn\\/a\\/gift\\/\\d*(|\\/list)\\?))",
    path: "/index_c/index",
    subpackage: "views/gift",
    isNew: true,
  },
  {
    // 积分换礼详情
    rule: "mallcoo.cn\\/a\\/gift\\/\\d*\\/detail",
    path: "/detail_c/detail",
    subpackage: "views/gift",
    isNew: true,
  },
  {
    // 积分换礼确认信息
    rule: "mallcoo.cn\\/a\\/gift\\/\\d*\\/Exchange",
    path: "/confirm_c/confirm",
    subpackage: "views/gift",
    isNew: true,
  },
  {
    // 积分换礼兑换详情
    rule: "mallcoo.cn\\/a\\/gift\\/\\d*\\/recorddetail",
    path: "/order_c/detail",
    subpackage: "views/gift",
    isNew: true,
  },
  {
    // 积分换礼兑换结果
    rule: "mallcoo.cn\\/a\\/gift\\/\\d*\\/result",
    path: "/result_c/result",
    subpackage: "views/gift",
    isNew: true,
  },
  {
    // 积分换礼兑换记录
    rule: "mallcoo.cn\\/a\\/gift\\/\\d*\\/record",
    path: "/order_c/list",
    subpackage: "views/gift",
    isNew: true,
  },
  {
    // 商户首页
    rule: "mallcoo.cn\\/a\\/home\\/\\d*\\/shop\\/list",
    path: "/shop/index/index",
    subpackage: "newPackage",
    isNew: true,
  },
  {
    // 商户详情
    rule: "mallcoo.cn\\/a\\/home\\/\\d*\\/shop\\/detail",
    path: "/shop/detail/detail",
    subpackage: "newPackage",
    isNew: true,
  },
  // {
  //   //评论列表
  //   rule: "mallcoo.cn\\/a\\/home\\/\\d*\\/Comment\\/List",
  //   path: "/comment/list/list",
  //   subpackage: "newPackage",
  //   isNew: true,
  // },
  // {
  //   //新增评论
  //   rule: "mallcoo.cn\\/a\\/home\\/\\d*\\/Comment\\/Add",
  //   path: "/comment/add/add",
  //   subpackage: "newPackage",
  //   isNew: true,
  //   auth: true
  // },

  {
    // 团购列表
    rule: "mallcoo.cn\\/a\\/tuan\\/\\d*\\/tuan\\/index",
    path: "/tuan/index/index",
    subpackage: "newPackage",
    isNew: true,
  },
  {
    // 团购详情
    rule: "mallcoo.cn\\/a\\/tuan\\/\\d*\\/tuan\\/detail",
    shortRule: "\\d*\\/tu\\/de",
    path: "/tuan/detail/detail",
    subpackage: "newPackage",
    isNew: true,
  },
  {
    // 团购订单确认
    rule: "mallcoo.cn\\/a\\/tuan\\/\\d*\\/order\\/create",
    path: "/tuan/order/create/create",
    auth: true,
    subpackage: "newPackage",
    isNew: true,
  },
  {
    // 团购订单列表
    rule: "mallcoo.cn\\/a\\/tuan\\/\\d*\\/order\\/index",
    path: "/tuan/order/index/index",
    auth: true,
    subpackage: "newPackage",
    isNew: true,
  },
  {
    // 团购订单详情
    rule: "mallcoo.cn\\/a\\/tuan\\/\\d*\\/order\\/detail",
    path: "/tuan/order/detail/detail",
    auth: true,
    subpackage: "newPackage",
    isNew: true,
  },
  {
    // 团购单列表
    rule: "mallcoo.cn\\/a\\/tuan\\/\\d*\\/order\\/TuanDetail",
    path: "/tuan/order/tuandetail/tuandetail",
    auth: true,
    subpackage: "newPackage",
    isNew: true,
  },
  {
    // 团购申请退款
    rule: "mallcoo.cn\\/a\\/tuan\\/\\d*\\/Refund\\/Apply\\?",
    path: "/tuan/refund/apply/index",
    auth: true,
    subpackage: "newPackage",
    isNew: true,
  },
  {
    // 团购申请退款详情
    rule: "mallcoo.cn\\/a\\/tuan\\/\\d*\\/Refund\\/ApplyDetail\\?",
    path: "/tuan/refund/applydetail/applydetail",
    auth: true,
    subpackage: "newPackage",
    isNew: true,
  },
  {
    // 团购支付结果
    rule: "mallcoo.cn\\/a\\/tuan\\/\\d*\\/order\\/payresult",
    path: "/tuan/order/payresult/result",
    auth: true,
    subpackage: "newPackage",
    isNew: true,
  },
  {
    // 券包列表
    rule:
      "((mallcoo.cn\\/a\\/coupon\\/\\d*$)|(mallcoo.cn\\/a\\/coupon\\/\\d*\\?)|(mallcoo.cn\\/a\\/coupon\\/\\d*\\/mycoupon\\/index))",
    path: "/mycoupon_c/index",
    auth: true,
    subpackage: "views/coupon",
    isNew: true,
  },
  {
    // 新品推荐
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/newproduct\\/index",
    path: "/newproduct/index/index",
    subpackage: "newPackage",
    isNew: true,
  },
  {
    // 新品推荐详情页
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/newproduct\\/detail",
    path: "/newproduct/detail/index",
    subpackage: "newPackage",
    isNew: true,
  },
  {
    // 对话平台demo
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/conversation\\/index",
    subpackage: "newPackage",
    path: "/conversation/index/index",
    isNew: true,
    auth: true,
  },
  {
    // 自助积分
    rule:
      "((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral\\?))",
    path: "/selfintegral_c/index",
    subpackage: "views/user",
    isNew: true,
    auth: true,
  },
  {
    // 自助积分指南
    rule:
      "((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegralguide$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegralguide\\?))",
    path: "/selfintegralguide_c/index",
    subpackage: "views/user",
    isNew: true,
  },
  {
    // 敬请期待
    rule: "mallcoo.cn\\/a\\/home\\/\\d*\\/other\\/Comingsoon",
    path: "/comingsoon_c/comingsoon",
    subpackage: "views/general",
    isNew: true,
  },
  {
    // 文章详情
    rule: "mallcoo.cn\\/a\\/content\\/\\d*\\/article\\/detail",
    path: "/classify_detail_c/index",
    subpackage: "views/article",
    isNew: true,
  },
  {
    rule: "mallcoo.cn\\/a\\/user\\/\\d*\\/cardinfo",
    path: "/cardinfo_c/index",
    subpackage: "views/user",
    auth: true,
  },
  {
    // 积分领取
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/point\\/index",
    path: "/point/index_c/index",
    subpackage: "views/user",
    isNew: true,
    auth: true,
  },
  {
    // 渠道码 扫码结果
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/scan\\/regiResult",
    path: "/regiResult/index",
    subpackage: "views/scan",
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20015,
    },
  },
  {
    // 渠道码  填写信息
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/scan\\/regiFront",
    path: "/regiFront/index",
    subpackage: "views/scan",
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20015,
    },
  },
  {
    // 碳中和
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/tanzh\\/index",
    path: "/tanzh/index",
    subpackage: "newPackage",
    isNew: true,
  },
  {
    // 捐赠成功
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/domationSuccess\\/index",
    path: "/domationSuccess/index",
    subpackage: "newPackage",
    isNew: true,
  },
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/QTTGL\\/FindCar",
    path: "/map/index",
    subpackage: "custom",
    isNew: true,
  },
  {
    // 扫码空白页
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/face\\/bind",
    path: "/faceBind/index",
    subpackage: "views/runway",
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20017,
    },
  },
  {
    // 智能跑道
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/runway\\/runHome",
    path: "/runHome/index",
    subpackage: "views/runway",
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20017,
    },
  },
  {
    // m-t.mallcoo.cn/a/user/11692/Right/Privilege
    // 会员权益
    rule: "mallcoo.cn\\/a\\/user\\/\\d*\\/Right\\/Privilege",
    path: "/right/index_c/index",
    subpackage: "views/user",
    isNew: false,
    auth: true,
  },
  {
    // 权益详情
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/QTTGL\\/Right\\/detail",
    path: "/right/detail_c/index",
    subpackage: "views/user",
    isNew: true,
    auth: true,
  },
  {
    rule: "mallcoo.cn\\/a\\/user\\/\\d*\\/right\\/raiders",
    path: "/right/raiders_c/index",
    auth: true,
    subpackage: "views/user",
    meta: {
      businessSrc: 16,
    },
  },
  {
    // 智能跑道协议
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/qttgl\\/runwayAgree",
    path: "/agreement/index",
    subpackage: "views/runway",
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20017,
    },
  },
  {
    // 保利虚拟形象
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/qttgl\\/virtualImage",
    path: "/virtualImage/index",
    subpackage: "views/user",
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20013,
    },
  },
  {
    // 自定义页面，后台配置组件
    rule: "mallcoo.cn\\/a\\/view\\/\\d*\\/page\\/index",
    path: "/views/index_c/index",
    auth: false,
    meta: {
      businessSrc: 17,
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
  },
  ...gmRoute,
  ...parkRoute,
  ...iceCreamMuseum,
  ...htoelParkRoute,
  ...commonRoute,
  {
    //https://m.mallcoo.cn/a/custom/{mid}/pluginOauth?appId={小程序插件appid}&path={编码后的小程序路径}（示例：plugin-private%3A%2F%2Fwxd53cdcb4adbb4b6e%2Fpages%2Fsinge%2Fsinge）
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/pluginOauth",
    path: "/pluginOauth",
    subpackage: "views/oauth_c",
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
]

module.exports = customRoute
