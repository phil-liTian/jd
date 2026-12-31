const customRoute = [
  {
    // 账户设置
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/info',
    path: '/info_c/index',
    auth: true,
    subpackage: 'views/user',
  },
  {
    // 券包
    rule:
      '((mallcoo.cn\\/a\\/coupon\\/\\d*$)|(mallcoo.cn\\/a\\/coupon\\/\\d*\\?)|(mallcoo.cn\\/a\\/coupon\\/\\d*\\/mycoupon\\/index))',
    path: '/mycoupon_c/index',
    subpackage: 'views/coupon',
    auth: true,
  },
  {
    // 满赠详情
    rule: 'mallcoo.cn\\/a\\/incentive\\/\\d*\\/IncentiveInfo\\/detail\\?',
    path: '/detail_c/detail',
    subpackage: 'views/incentive',
  },
  {
    // 满赠领取
    rule: 'mallcoo.cn\\/a\\/incentive\\/\\d*\\/order\\/confirm',
    path: '/receive_c/receive',
    subpackage: 'views/incentive',
    auth: true,
  },
  {
    // 领取结果
    rule: 'mallcoo.cn\\/a\\/incentive\\/\\d*\\/order\\/info',
    path: '/receiveResult_c/receiveResult',
    subpackage: 'views/incentive',
    auth: true,
  },
  {
    // 停车信息
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/ParkFee\\/FeeDetails',
    path: '/ParkFee/FeeDetails_c/FeeDetails',
    subpackage: 'views/park',
  },
  {
    // 车场首页
    rule:
      '((mallcoo.cn\\/a\\/parking\\/\\d*$)|(mallcoo.cn\\/a\\/parking\\/\\d*\\?))',
    path: '/index_c/index',
    subpackage: 'views/park',
  },
  {
    // 车场首页
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/ParkFee\\/PayByPlate',
    path: '/index_c/index',
    subpackage: 'views/park',
  },
  {
    // 绑定车牌
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/BindCar\\/AddBindCar',
    path: '/BindCar_c/AddBindCar',
    subpackage: 'views/park',
  },
  {
    // 销售订单列表
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/TGL\\/salelist',
    path: '/sale/list/list',
    subpackage: 'newPackage',
    isNew: true,
  },
  {
    // 销售订单详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/TGL\\/saledetail',
    path: '/sale/detail/detail',
    subpackage: 'newPackage',
    isNew: true,
  },
  {
    // 文章列表
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/TGL\\/content',
    path: '/content/index',
    subpackage: 'newPackage',
    isNew: true,
  },
  {
    // 首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/views/home/index_c/index',
    auth: false,
    isHome: true,
  },
  {
    // 用户中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    auth: false,
    subpackage: 'views/user',
  },
  {
    // 物质精神
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/TGL\\/ClaimList',
    path: '/purchase/index/index',
    subpackage: 'newPackage',
    isNew: true,
  },
  {
    // 认购详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/TGL\\/ClaimDetail',
    path: '/purchase/detail/detail',
    subpackage: 'newPackage',
    isNew: true,
  },
  {
    // 认购确认页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/TGL\\/ClaimConfirm',
    path: '/purchase/confirm/index',
    subpackage: 'newPackage',
    isNew: true,
  },
  {
    // 认证成功凭证
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/TGL\\/ClaimPurchase',
    path: '/purchase/rzsuccess/index',
    subpackage: 'newPackage',
    isNew: true,
  },
  {
    // 积分换礼列表
    rule:
      '((mallcoo.cn\\/a\\/gift\\/\\d*(|\\/list)$)|(mallcoo.cn\\/a\\/gift\\/\\d*(|\\/list)\\?))',
    path: '/index_c/index',
    subpackage: 'views/gift',
  },
  {
    // 积分换礼详情
    rule: 'mallcoo.cn\\/a\\/gift\\/\\d*\\/detail',
    path: '/detail_c/detail',
    subpackage: 'views/gift',
  },
  {
    // 积分换礼确认信息
    rule: 'mallcoo.cn\\/a\\/gift\\/\\d*\\/Exchange',
    path: '/confirm_c/index',
    subpackage: 'views/gift',
  },
  {
    // 积分换礼兑换详情
    rule: 'mallcoo.cn\\/a\\/gift\\/\\d*\\/recorddetail',
    path: '/order_c/detail',
    subpackage: 'views/gift',
  },
  {
    // 积分换礼兑换结果
    rule: 'mallcoo.cn\\/a\\/gift\\/\\d*\\/result',
    path: '/payresult_c/index',
    subpackage: 'views/gift',
  },
  {
    // 积分换礼兑换记录
    rule: 'mallcoo.cn\\/a\\/gift\\/\\d*\\/record',
    path: '/order_c/list',
    subpackage: 'views/gift',
  },
  {
    // 活动详情
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/activity\\/detailV2',
    path: '/detail_c/detail',
    subpackage: 'views/activity',
    isNew: true,
  },
  {
    // 活动报名结果
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/activity\\/SignUpResult',
    path: '/joininfor_c/infoend',
    subpackage: 'views/activity',
  },
  {
    // 报名信息填写
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/activity\\/signupV2',
    path: '/joininfor_c/index',
    subpackage: 'views/activity',
    isNew: true,
  },
  {
    // 支付结果
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/activity\\/payresult',
    path: '/record_c/result',
    subpackage: 'views/activity',
    isNew: true,
  },
  {
    // 自助积分(定制首页)
    rule:
      '((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral\\?))',
    path: '/selfintegral_c/index',
    subpackage: 'views/user',
    isNew: true,
  },
  {
    // 自助积分(标准版首页)
    rule:
      '((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegralnew$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegralnew\\?))',
    path: '/selfintegral_new/index',
    subpackage: 'views/user',
    isNew: true,
  },
  {
    // 自助积分指南
    rule:
      '((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegralguide$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegralguide\\?))',
    path: '/selfintegralguide_c/index',
    subpackage: 'views/user',
  },
  {
    // 自助积分识别
    rule:
      '((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegralidentify$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegralidentify\\?))',
    path: '/selfintegralidentify_c/index',
    subpackage: 'views/user',
  },
  {
    // 自助积分识别结果
    rule:
      '((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegralok$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegralok\\?))',
    path: '/selfintegralok_c/index',
    subpackage: 'views/user',
  },
  {
    // 自助积分上传
    rule:
      '((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegralup$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegralup\\?))',
    path: '/selfintegralup/index',
    subpackage: 'views/user',
    isNew: true,
  },
  {
    // 自助积分提交结果
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/applyrecord',
    path: '/applyrecord_c/index',
    subpackage: 'views/user',
  },
  {
    // 自助积分提交结果详情页
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/applyrecorddetals',
    path: '/applyrecorddetals_c/index',
    subpackage: 'views/user',
  },
  {
    // 积分查询
    rule:
      '((mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list\\?))',
    path: '/point_c/list',
    subpackage: 'views/user',
  },
  {
    // 升级攻略
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/right\\/raiders',
    path: '/raiders_c/index',
    subpackage: 'views/user',
  },
  {
    //登录
    rule: '/a\\/user\\/\\d*\\/Login',
    path: '/pages/identity/identity',
    meta: {
      businessSrc: 99999,
    },
    replaceattr: true,
  },
  {
    // 绑卡
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/obc\\/changecard',
    path: '/obc/choosecard_c/choosecard',
    subpackage: 'views/user',
    auth: false,
  },
  {
    // 完善用户资料
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/cardinfo',
    path: '/cardinfo_c/index',
    subpackage: 'views/user',
  },
  {
    // 开卡——index
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/obc',
    path: '/obc/index_c/index',
    subpackage: 'views/user',
  },
  {
    // 我的勋章列表
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/TGL\\/myMedals',
    path: '/medal/myMedals/index',
    subpackage: 'newPackage',
    isNew: true,
  },
  {
    // 我的勋章-历史成就
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/TGL\\/historyMedals',
    path: '/medal/historyMedals/index',
    subpackage: 'newPackage',
    isNew: true,
  },
  {
    // 勋章详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/TGL\\/medalDetail',
    path: '/medal/medalDetail/index',
    subpackage: 'newPackage',
    isNew: true,
  },
  {
    // 无感积分
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/quickpoint',
    path: '/quickpoint/quickpoint',
    subpackage: 'newPackage',
    auth: true,
    isNew: true,
  },
  {
    // 潮流社区首页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/TGL\\/trendy',
    path: '/trendy/trendy',
    subpackage: 'newPackage',
    isNew: true,
    meta: {
      mrk: '093d0d',
      businessSrc: 20000,
    },
  },
  {
    // 会员计划页面
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/TGL\\/memberPlan',
    path: '/memberPlan/memberPlan',
    subpackage: 'newPackage',
    isNew: true,
    meta: {
      mrk: 'cced09',
      businessSrc: 20000,
    },
  },
  {
    // 优惠分类
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/promotion\\/index',
    path: '/promotion/index',
    subpackage: 'newPackage',
    isNew: true,
  },
  {
    // 优惠详情
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/detail',
    path: '/detail_c/detail',
    subpackage: 'views/promotion',
    isNew: true,
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/redirect\\/thirdparty',
    path: '/thirdparty/index',
    subpackage: 'views/redirect',
    isNew: true,
    // auth: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/redirect\\/sanlitun',
    path: '/sanlitun/index',
    subpackage: 'views/redirect',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/tgl\\/yuanjing',
    path: '/index/index',
    subpackage: 'views/yuanjing',
    isNew: true,
    // auth: true,
    meta: {
      mrk: '1dc6b5',
      businessSrc: 20000,
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/tgl\\/yuanjingTransfer',
    path: '/transfer/index',
    subpackage: 'views/yuanjing',
    isNew: true,
    meta: {
      businessSrc: 20000,
    },
  },
  {
    // VIC预约首页
    rule: '/a\\/custom\\/\\d*\\/tgl\\/vicReservation($|\\?)',
    path: '/index/index',
    subpackage: 'views/vicReservation',
    isNew: true,
    meta: {
      mrk: 'c73594',
      businessSrc: 20000,
    },
  },
  {
    // VIC预约详情页
    rule: '/a\\/custom\\/\\d*\\/tgl\\/vicReservationDetail',
    path: '/detail/index',
    subpackage: 'views/vicReservation',
    isNew: true,
    meta: {
      mrk: 'c10697',
      businessSrc: 20000,
    },
  },
  {
    // VIC确认订单页
    rule: '/a\\/custom\\/\\d*\\/tgl\\/vicReservationConfirm',
    path: '/confirm/index',
    subpackage: 'views/vicReservation',
    isNew: true,
    meta: {
      mrk: '9c4fc2',
      businessSrc: 20000,
    },
  },
  {
    // VIC订单列表页
    rule: '/a\\/custom\\/\\d*\\/tgl\\/vicOrderList',
    path: '/orderList/index',
    subpackage: 'views/vicReservation',
    isNew: true,
    meta: {
      mrk: '50ad2f',
      businessSrc: 20000,
    },
  },
  {
    // VIC订单详情页
    rule: '/a\\/custom\\/\\d*\\/tgl\\/vicOrderDetail',
    path: '/orderDetail/index',
    subpackage: 'views/vicReservation',
    isNew: true,
    meta: {
      mrk: 'af83c8',
      businessSrc: 20000,
    },
  },
  {
    // VIC预约结果页
    rule: '/a\\/custom\\/\\d*\\/tgl\\/vicReservationResult',
    path: '/result/index',
    auth: true,
    subpackage: 'views/vicReservation',
    isNew: true,
    meta: {
      mrk: '20eb44',
      businessSrc: 20000,
    },
  },
]

module.exports = customRoute
