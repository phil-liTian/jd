const customRoute = [
  {
    // 首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/views/home/index_c/index',
    auth: false,
    isHome: true,
  },
  {
    // 智能卫生间
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/Wy\\/IntelligentToilet',
    path: '/intelwc/index/index',
    subpackage: 'views/newPackage',
    isNew: true,
  },
  {
    // 消费列表
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/Point\\/QueryConsumeList',
    path: '/csRecord/index/index',
    subpackage: 'views/newPackage',
    isNew: true,
    auth: true,
  },
  {
    // 消费详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/Point\\/QueryConsumeDetails',
    path: '/csRecord/detail/detail',
    subpackage: 'views/newPackage',
    isNew: true,
    auth: true,
  },
  {
    // 寻车
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/Park\\/FindCar',
    path: '/Park_1/index',
    subpackage: 'views/park',
    isPark: true,
  },
  {
    // 切换商场
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/changeshop\\/index',
    path: '/changeshop/index',
    subpackage: 'views/newPackage',
    isNew: true,
  },
  {
    // 搜索切换商场
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/searchshop\\/index',
    path: '/searchshop/index',
    subpackage: 'views/newPackage',
    isNew: true,
  },
  {
    // 搜索商品
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/searchproduct\\/index',
    path: '/searchproduct/index',
    subpackage: 'views/newPackage',
    isNew: true,
  },
  {
    // 个人中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
  },
  {
    // 精选好券
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/choicecoupon\\/index',
    path: '/choicecoupon/index',
    subpackage: 'views/newPackage',
    isNew: true,
    auth: false,
  },
  {
    // 吾悦精选
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/greatchoice\\/index',
    path: '/greatchoice/index',
    subpackage: 'views/newPackage',
    isNew: true,
    auth: false,
  },
  {
    // 我的订单
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/order_c\\/index',
    path: '/order_c/index',
    subpackage: 'views/newPackage',
    isNew: true,
    auth: false,
  },
  // 第三方中间页跳转
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/redirect\\/thirdparty',
    path: '/thirdparty/index',
    subpackage: 'views/redirect',
    isNew: true,
    auth: true,
  },
  // 支付页跳转
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/redirect\\/pay',
    path: '/pay/index',
    subpackage: 'views/redirect',
    isNew: true,
    // auth: false
  },
  {
    // 消费账单
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XCWY\\/bill',
    path: '/bill/index',
    subpackage: 'views/newPackage',
    isNew: true,
    auth: true,
  },
  {
    // 幸福成长值
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/happiness\\/index',
    path: '/happiness/index',
    subpackage: 'views/newPackage',
    isNew: true,
    auth: true,
  },
  {
    // 积分明细页面
    rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list\\?))',
    path: '/point/list_c/index',
    subpackage: 'views/user',
    auth: true,
  },
  {
    // 完善用户资料
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/cardinfo_c',
    path: '/cardinfo_c/index',
    subpackage: 'views/user',
    isNew: true,
    auth: false,
  },
  {
    // nft 首页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/nft/index',
    path: '/index/index',
    subpackage: 'views/nft',
    isNew: true,
    auth: false,
  },
  {
    // nft 藏品详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/nft/detail',
    path: '/detail/index',
    subpackage: 'views/nft',
    isNew: true,
    auth: false,
  },
  {
    // nft 我的订单
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/nft/myOrder',
    path: '/myOrder/index',
    subpackage: 'views/nft',
    isNew: true,
    auth: false,
  },
  {
    // nft 藏品列表
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/nft/collectionList',
    path: '/collectionList/index',
    subpackage: 'views/nft',
    isNew: true,
    auth: false,
  },
  {
    // nft 我的
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/nft/my',
    path: '/my/index',
    subpackage: 'views/nft',
    isNew: true,
    auth: false,
  },
  {
    // nft 支付结果
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/nft/payStatus',
    path: '/payStatus/index',
    subpackage: 'views/nft',
    isNew: true,
    auth: false,
  },
  {
    // nft 藏品兑换
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/nft/exchange',
    path: '/exchange/index',
    subpackage: 'views/nft',
    isNew: true,
    auth: false,
  },
  {
    // nft 分享
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/nft/share',
    path: '/share/index',
    subpackage: 'views/nft',
    isNew: true,
    auth: false,
  },
  {
    // nft 用户协议
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/nft/userAgreement',
    path: '/userAgreement/index',
    subpackage: 'views/nft',
    isNew: true,
    auth: false,
  },
  {
    // nft 用户协议
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/nft/collectionDetail',
    path: '/collectionDetail/index',
    subpackage: 'views/nft',
    isNew: true,
    auth: false,
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/index',
    path: 'custom/index/index',
    subpackage: '',
    isNew: true,
    auth: false,
  },
  {
    // 线上投诉功能--意见反馈
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/complaint\\/index',
    path: '/complaint/index',
    subpackage: 'views/newPackage',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20000,
      mrk: '07bedc',
    },
  },
  {
    // 线上投诉功能--反馈列表
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/complaint\\/list',
    path: '/complaint/list/index',
    subpackage: 'views/newPackage',
    isNew: true,
    auth: false,
    meta: {
      businessSrc: 20000,
      mrk: '1cfc5a',
    },
  },
]

module.exports = customRoute
