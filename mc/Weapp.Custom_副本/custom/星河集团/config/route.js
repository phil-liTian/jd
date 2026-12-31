let snsRoute = require('./sns_route.js')
const user = require('./user')
const parking = require('./parking')
const customRoute = [
  ...snsRoute,
  ...parking,
  ...user,
  {
    // 首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/views/home/index_c/index',
    auth: false,
    isHome: true,
    meta: {
      showPopJifen: 3,
      businessSrc: 5,
    },
  },
  {
    // 用户中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
    auth: false,
    meta: {
      showPopJifen: 2,
      businessSrc: 16,
    },
  },
  {
    // 活动列表
    rule: 'mallcoo.cn\\/a\\/activity\\/\\d*\\/custom\\/list',
    path: '/list_c/index',
    auth: false,
    isNew: true,
    subpackage: 'views/activity',
  },
  {
    // 礼品列表
    rule: '((mallcoo.cn\\/a\\/gift\\/\\d*(|\\/list)$)|(mallcoo.cn\\/a\\/gift\\/\\d*(|\\/list)\\?))',
    path: '/index_c/index',
    isNew: true,
    subpackage: 'views/gift',
    meta: {
      businessSrc: 2,
    },
  },
  {
    // 商户列表
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/shop\\/list',
    path: '/index_c/index',
    isNew: true,
    subpackage: 'views/shop',
    meta: {
      mrk: 'wsk_home/shop/list',
      businessSrc: 34,
    },
  },
  {
    // 商户详情
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/shop\\/detail',
    path: '/detail_c/detail',
    isNew: true,
    subpackage: 'views/shop',
    meta: {
      mrk: 'wsk_home/shop/detail|shop',
      hasRef: true,
      businessSrc: 34,
      businessSrcKey: 'id',
    },
  },
  {
    // 签到详情/首页
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/checkin\\/detail',
    path: '/checkin/index_c/index',
    isNew: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 10,
    },
  },
  {
    // 签到奖品列表
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/checkin\\/list',
    path: '/checkin/list_c/index',
    isNew: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 10,
    },
  },
  {
    // 秒杀
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/seckill\\/index',
    path: '/seckill/index',
    isNew: true,
    subpackage: 'views/tuan',
    meta: {
      businessSrc: 4,
    },
  },
  {
    // 物品租借首页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/Lease\\/Index',
    path: '/rent/index_c/index',
    isNew: true,
    subpackage: 'views/content',
    meta: {
      businessSrc: 24,
    },
  },
  {
    // 物品租借列表
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/Lease\\/LeaseItemsList',
    path: '/rent/lease_c/index',
    isNew: true,
    subpackage: 'views/content',
    meta: {
      businessSrc: 24,
    },
  },
  {
    // 服务列表
    rule: 'mallcoo.cn\\/a\\/content\\/\\d*\\/service\\/list',
    path: '/service/list_c/index',
    isNew: true,
    subpackage: 'views/content',
    meta: {
      businessSrc: 15,
    },
  },
  // {
  //   // 自助积分提交结果详情页
  //   rule: '/a\\/user\\/\\d*\\/applyrecorddetals',
  //   path: '/applyrecorddetals_c/index',
  //   auth: true,
  //   isNew: true,
  //   subpackage: 'views/user',
  //   meta: {
  //     businessSrc: 19,
  //   },
  // },
  // {
  //   // 自助积分提交结果
  //   rule: '/a\\/user\\/\\d*\\/applyrecord',
  //   path: '/applyrecord_c/index',
  //   auth: true,
  //   isNew: true,
  //   subpackage: 'views/user',
  //   meta: {
  //     businessSrc: 19,
  //   },
  // },
  {
    // 自助积分指南
    rule: '((/a\\/user\\/\\d*\\/selfintegralguide$)|(/a\\/user\\/\\d*\\/selfintegralguide\\?))',
    path: '/selfintegralguide_c/index',
    isNew: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 19,
    },
  },
  // {
  //   // 自助积分
  //   rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral\\?))',
  //   path: '/selfintegral_c2/index',
  //   auth: true,
  //   subpackage: 'views/user',
  //   meta: {
  //     businessSrc: 19,
  //   },
  // },
  // {
  //   rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/ydg\\/selfintegralDetail',
  //   path: '/selfintegralDetail/index',
  //   auth: true,
  //   subpackage: 'views/user',
  //   isNew: true,
  //   meta: {
  //     businessSrc: 19,
  //   },
  // },
  {
    // 自助积分
    rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral\\?))',
    path: '/selfintegral_c/index',
    isNew: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 19,
    },
  },
  {
    // 券包列表
    rule: '((mallcoo.cn\\/a\\/coupon\\/\\d*$)|(mallcoo.cn\\/a\\/coupon\\/\\d*\\?)|(mallcoo.cn\\/a\\/coupon\\/\\d*\\/mycoupon\\/index))',
    path: '/mycoupon_c/index',
    subpackage: 'views/coupon',
    auth: true,
    meta: {
      businessSrc: 31,
    },
  },
  {
    // 优惠列表
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/list.*(\\?|&)t=2',
    path: '/list_c/list',
    subpackage: 'views/promotion',
    meta: {
      businessSrc: 7,
    },
  },
  {
    // 会员权益2.0
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/Right\\/Privilege',
    path: '/right_c/privilege/index/index',
    subpackage: 'views/user',
    auth: true,
    meta: {
      businessSrc: 16,
    },
  },
  // {
  //   rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/right\\/raiders',
  //   path: '/right_c/raiders/index',
  //   auth: true,
  //   subpackage: 'views/user',
  //   meta: {
  //     'businessSrc': 16,
  //   },
  // },
  {
    // 会员权益
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/Right\\/equity',
    path: '/right_c/equity/index',
    subpackage: 'views/user',
    isNew: true,
    meta: {
      businessSrc: 16,
    },
  },
  {
    // 团购列表
    rule: 'mallcoo.cn\\/a\\/tuan\\/\\d*\\/tuan\\/index',
    path: '/index_c/index',
    subpackage: 'views/tuan',
    meta: {
      businessSrc: 4,
    },
  },
  {
    // 意见反馈
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/Feedback\\/List',
    path: '/Feedback_c/List',
    subpackage: 'views/user',
    auth: true,
    meta: {
      businessSrc: 9,
    },
  },
  // 储值卡业务 start
  {
    // 购物卡首页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XHJT\\/giftcardIndex',
    path: '/giftcard/giftcardIndex/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
  },
  {
    // COCO主卡
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XHJT\\/mainCard',
    path: '/giftcard/mainCard/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
  },
  {
    // 电子购物卡详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XHJT\\/ecardDetail',
    path: '/giftcard/ecardDetail/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
  },
  {
    // 购物卡详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XHJT\\/buyDetail',
    path: '/giftcard/buyDetail/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
  },
  {
    // 确认订单
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XHJT\\/orderconfirm',
    path: '/giftcard/orderConfirm/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
  },
  {
    // 支付结果
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XHJT\\/payResult',
    path: '/giftcard/payResult/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
  },
  {
    // 付款
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XHJT\\/remit',
    path: '/giftcard/remit/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
  },
  {
    // 实体卡绑定
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XHJT\\/cardbind',
    path: '/giftcard/cardBind/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
  },
  {
    // 我的卡包
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XHJT\\/mycardbag',
    path: '/giftcard/myCardbag/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
  },
  {
    // 转赠领取
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XHJT\\/acceptgift',
    path: '/giftcard/acceptgift/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
  },
  {
    // 用户使用协议
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XHJT\\/useprotol',
    path: '/giftcard/useprotol/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
  },
  {
    // 我的订单
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XHJT\\/myorderlist',
    path: '/giftcard/myorderlist/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
  },
  {
    // 订单详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XHJT\\/orderdetail',
    path: '/giftcard/orderdetail/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
  },
  {
    // 消费记录
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XHJT\\/consumelist',
    path: '/giftcard/consumeList/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
  },
  {
    // 线下退款
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XHJT\\/payback',
    path: '/giftcard/payback/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
  },
  {
    // 适用商家
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XHJT\\/suitshop',
    path: '/giftcard/suitshop/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
  },
  {
    // 支付设置
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XHJT\\/payset',
    path: '/giftcard/paySet/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
  },
  {
    // 设置支付密码
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XHJT\\/setpassword',
    path: '/giftcard/setPassword/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
  },
  {
    // 修改密码
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XHJT\\/changepassword',
    path: '/giftcard/changePassword/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
  },
  {
    // 找回密码
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XHJT\\/retrievepassword',
    path: '/giftcard/retrievePassword/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
  },
  // 储值卡业务end
  {
    // 榜单
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XHJT\\/ranking',
    path: '/ranking/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
  },
  {
    // 电商首页
    rule: '((mallcoo.cn\\/a\\/shopping\\/\\d*$)|(mallcoo.cn\\/a\\/shopping\\/\\d*\\?)|(mallcoo.cn\\/a\\/shopping\\/\\d*\\/home))',
    path: '/home_c/index',
    isNew: true,
    subpackage: 'views/shopping',
    meta: {
      businessSrc: 3,
    },
  },
  {
    //二级分类
    rule: 'mallcoo.cn\\/a\\/shopping\\/\\d*\\/product\\/list',
    path: '/product/list_c/list',
    isNew: true,
    subpackage: 'views/shopping',
    meta: {
      businessSrc: 3,
    },
  },
  {
    // 跳转目标项目页面
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XHJT\\/change',
    path: '/change/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: false,
  },
  {
    // 新版小票
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/ocr\\/index',
    path: '/selfintegral/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
  },
  {
    // poc所需资源发放页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XHJT\\/maland',
    path: '/maland/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
  },

]
module.exports = customRoute
