const customRoute = [
  {
    // 会员权益
    rule: '/a\\/user\\/\\d*\\/Right\\/Privilege',
    path: '/right/privilege/index_c/index',
    isNew: true,
    auth: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 16,
    },
  },
  {
    //升降级攻略2.0
    rule: '/a\\/user\\/\\d*\\/right\\/raiders',
    path: '/right/raiders_c/index',
    subpackage: 'views/user',
    auth: true,
    meta: {
      businessSrc: 16,
    },
  },
  {
    rule: '/a\\/custom\\/\\d*\\/getTicket',
    path: '/ticket/index',
    isNew: true,
    subpackage: 'pages',
    meta: {
      businessSrc: 20000,
      mrk: '14695b',
    },
  },
  {
    // 积分查询
    rule: '((/a\\/user\\/\\d*\\/point\\/list$)|(/a\\/user\\/\\d*\\/point\\/list\\?))',
    path: '/point/list_c/index',
    isNew: true,
    auth: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 16,
    },
  },
  {
    // 积分详情
    rule: '/a\\/user\\/\\d*\\/point\\/listDetails',
    path: '/point/details_c/index',
    isNew: true,
    auth: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 16,
    },
  },
  {
    // 历史商业积分查询
    rule: '((/a\\/user\\/\\d*\\/point\\/history\\/list$)|(/a\\/user\\/\\d*\\/point\\/history\\/list\\?))',
    path: '/point/history/list/index',
    isNew: true,
    auth: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 16,
    },
  },
  {
    // 历史商业积分详情
    rule: '/a\\/user\\/\\d*\\/point\\/history\\/listDetails',
    path: '/point/history/details/index',
    isNew: true,
    auth: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 16,
    },
  },
  {
    /* 门禁管理 */
    rule: '/a\\/custom\\/\\d*\\/accessControl/index',
    path: '/accessControl/index/index',
    auth: true,
    subpackage: 'newPackage',
    isNew: true,
    meta: {
      mrk: '72bd24',
    },
  },
  {
    /* 门禁记录 */
    rule: '/a\\/custom\\/\\d*\\/accessControl/record',
    path: '/accessControl/record/index',
    auth: true,
    subpackage: 'newPackage',
    isNew: true,
    meta: {
      mrk: '3ffcdb',
    },
  },
  {
    rule: '/a\\/custom\\/\\d*\\/h5redirect',
    path: '/h5redirect/index',
    auth: true,
    subpackage: 'newPackage',
    isNew: true,
    meta: {
      businessSrc: 20001,
    },
  },
  {
    // webview 容器页面，通过 url 参数渲染 H5 内容
    rule: '/a\\/custom\\/\\d*\\/webview',
    path: '/webview/index',
    auth: true,
    subpackage: 'newPackage',
    isNew: true,
    meta: {
      businessSrc: 20001,
    },
  },
  {
    rule: '/a\\/custom\\/\\d*\\/posOAuth',
    path: '/posOAuth/index',
    auth: true,
    subpackage: 'newPackage',
    isNew: true,
    meta: {
      mrk: 'csutomposoauth',
    },
  },
  {
    rule: '/a\\/custom\\/\\d*\\/ownerCertification/index',
    path: '/ownerCertification/index/index',
    auth: true,
    subpackage: 'views/user',
    isNew: true,
    meta: {
      mrk: '9f1a29',
    },
  },
  {
    rule: '/a\\/custom\\/\\d*\\/ownerCertification/result',
    path: '/ownerCertification/result/index',
    auth: true,
    subpackage: 'views/user',
    isNew: true,
    meta: {
      mrk: '0243b5',
    },
  },
  {
    // 自主积分
    rule: '((/a\\/user\\/\\d*\\/selfintegral$)|(/a\\/user\\/\\d*\\/selfintegral\\?))',
    path: '/selfintegral_c/index',
    isNew: true,
    auth: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 19,
    },
  },
 
  {
    //活动优惠列表
    rule: '/a\\/hui\\/\\d*\\/promotion\\/index',
    path: '/index_c/index',
    subpackage: 'views/promotion',
    meta: {
      businessSrc: 8,
    },
  },
  
  {
    //活动列表
    rule: '/a\\/hui\\/\\d*\\/promotion\\/list.*(\\?|&)t=1',
    path: '/list_c/index',
    subpackage: 'views/activity',
    meta: {
      businessSrc: 7,
    },
  },

  {
    //礼品列表
    rule: '((/a\\/gift\\/\\d*(|\\/list)$)|(/a\\/gift\\/\\d*(|\\/list)\\?))',
    path: '/index_c/index',
    subpackage: 'views/gift',
    meta: {
      businessSrc: 2,
    },
  },

  {
    //团购列表
    rule: '/a\\/tuan\\/\\d*\\/tuan\\/index',
    path: '/index_c/index',
    subpackage: 'views/tuan',
    meta: {
      businessSrc: 4,
    },
  },
  {
    //首页
    rule: '(/a/home/\\d*/?$)|(/a/home/\\d*/?\\?)',
    path: '/views/home/index_c/index',
    auth: false,
    isHome: true,
    meta: {
      showPopJifen: 1,
      businessSrc: 15,
    },
  },
  {
    //服务
    rule: '/a\\/service\\/\\d*\\/service\\/index',
    path: '/views/service/index/index',
    auth: false,
    isNew: true,
    meta: {
      showPopJifen: 1,
      businessSrc: 15,
    },
  },
  {
    //快速积芸豆
    rule: '/a\\/newPoints\\/\\d*\\/newPoints\\/index',
    path: '/index',
    subpackage: 'views/newPoints',
    auth: false,
    isNew: true,
    meta: {
      showPopJifen: 1,
      mrk: 'd66303',
      businessSrc: 15,
    },
  },
  {
    //快速积芸豆
    rule: '/a\\/newPoints\\/\\d*\\/newPoints\\/risk',
    path: '/risk/index',
    subpackage: 'views/newPoints',
    auth: false,
    isNew: true,
    meta: {
      businessSrc: 15,
    },
  },
  {
    //车场首页
    rule: '((/a\\/parking\\/\\d*$)|(/a\\/parking\\/\\d*\\?)|(/a\\/parking\\/\\d*\\/Home_Index)|(/a\\/parking\\/\\d*\\/home\\/index)|(/a\\/park\\/\\d*\\/Park\\/Details)|(/a\\/park\\/\\d*\\/park\\/list)|(/a\\/parking\\/\\d*\\/ParkFee\\/PayByPlate))',
    path: '/index/index',
    subpackage: 'views/park',
    meta: {
      showPopJifen: 3,
      businessSrc: 5,
    },
  },
  {
    //申请开票
    rule: '/a\\/parking\\/\\d*\\/Invoice\\/ApplyInvoice',
    path: '/Invoice/ApplyInvoice',
    subpackage: 'views/park',
    meta: {
      businessSrc: 5,
    },
  },
  {
    //绑定车辆
    rule: '/a\\/parking\\/\\d*\\/BindCar\\/AddBindCar',
    path: '/BindCar/AddBindCar',
    subpackage: 'views/park',
    auth: true,
    meta: {
      businessSrc: 5,
    },
  },
  {
    //我的订单
    rule: '/a\\/myOrder\\/\\d*\\/myOrder\\/index',
    path: '/index',
    subpackage: 'views/myOrder',
    auth: false,
    isNew: true,
    meta: {
      showPopJifen: 1,
      businessSrc: 15,
    },
  },
  {
    //签到详情/首页
    rule: '/a\\/user\\/\\d*\\/checkin\\/detail',
    path: '/checkin/index_c/index',
    subpackage: 'views/user',
    auth: true,
    meta: {
      businessSrc: 10,
    },
  },
  {
    //签到详情/首页
    rule: '/a\\/invoicecenter\\/\\d*\\/invoice\\/apply\\?',
    path: '/apply_c/index',
    subpackage: 'views/invoicecenter',
    auth: true,
    meta: {
      businessSrc: 32,
    },
  },
  {
    //签到详情/首页
    rule: '/a\\/invoicecenter\\/\\d*\\/invoice\\/detail',
    path: '/detail_c/index',
    subpackage: 'views/invoicecenter',
    auth: true,
    meta: {
      businessSrc: 32,
    },
  },
  {
    //自助积分提交结果
    rule: '/a\\/user\\/\\d*\\/applyrecord',
    path: '/applyrecord_c/index',
    subpackage: 'views/user',
    auth: true,
    meta: {
      businessSrc: 19,
    },
  },
  {
    //自助积分提交表单填写
    rule: '/a\\/user\\/\\d*\\/userinfosubmit',
    path: '/userinfosubmit_c/index',
    subpackage: 'views/user',
    auth: true,
    meta: {
      businessSrc: 19,
    },
  },
  {
    //积分领取（扫码积分）
    rule: '((/a\\/p\\/)|(/a\\/p1))',
    path: '/pointobtain_c/index',
    subpackage: 'views/user',
    auth: true,
    meta: {
      businessSrc: 20,
    },
  },
  {
    //积分领取（老版）
    rule: 'api./qr\\/',
    path: '/pointobtain_c/index',
    subpackage: 'views/user',
    auth: true,
    meta: {
      businessSrc: 20,
    },
  },
  {
    //签到奖品列表
    rule: '/a\\/user\\/\\d*\\/checkin\\/list',
    path: '/checkin/list_c/index',
    subpackage: 'views/user',
    auth: true,
    meta: {
      businessSrc: 10,
    },
  },
]
module.exports = customRoute
