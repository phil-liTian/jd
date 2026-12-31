module.exports = [
  {
    // 积分换礼
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/pointshop.*(\\?|&)t=1',
    subpackage: 'newPackage',
    path: '/exchange/exchange',
    auth: true,
    isNew: true,
    meta:{
      businessSrc: 20000,
    },
  },
  {
    // 会员课堂
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/pointshop.*(\\?|&)t=2',
    path: '/classroom/classroom/classroom',
    subpackage: 'newPackage',
    auth: true,
    isNew: true,
    meta:{
      businessSrc: 20000,
    },
  },
  {
    // 会员详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/PointGoodsDetail',
    path: '/classroom/details/details',
    subpackage: 'newPackage',
    auth: true,
    isNew: true,
    meta:{
      businessSrc: 20000,
    },
  },
  {
    // 个人数据收集声明
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/Protocol',
    path: '/agreement/agreement',
    subpackage: 'custom/user',
    auth: false,
    isNew: true,
    meta:{
      businessSrc: 20000,
    },
  },
  {
    // 确认兑换
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/PointRewardOrderConfim',
    path: '/classroom/confirm-exchange/confirm-exchange',
    subpackage: 'newPackage',
    auth: true,
    isNew: true,
    meta:{
      businessSrc: 20000,
    },
  },
  {
    // 兑换成功
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/PointRewardSuccess',
    path: '/classroom/success-exchange/success-exchange',
    subpackage: 'newPackage',
    auth: true,
    isNew: true,
    meta:{
      businessSrc: 20000,
    },
  },
  {
    // 我的订单
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/PointRewardOrderList',
    path: '/classroom/list-exchange/list-exchange',
    subpackage: 'newPackage',
    auth: true,
    isNew: true,
    meta:{
      businessSrc: 20000,
    },
  },
  {
    // 兑换礼品详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/PointRewardDetail',
    path: '/classroom/details-exchange/details-exchange',
    subpackage: 'newPackage',
    auth: true,
    isNew: true,
    meta:{
      businessSrc: 20000,
    },
  },
  {
    // 取消兑换成功页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/PointRewardOrderCancel',
    path: '/classroom/cancel-exchange/cancel-exchange',
    subpackage: 'newPackage',
    auth: true,
    isNew: true,
    meta:{
      businessSrc: 20000,
    },
  },
  {
    // 积分查询
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/PointQuery',
    path: '/points/points-query/points-query',
    subpackage: 'newPackage',
    auth: true,
    isNew: true,
    meta:{
      businessSrc: 20000,
    },
  },
  {
    // 积分记录
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/PointRecord',
    path: '/points/points-record/points-record',
    subpackage: 'newPackage',
    auth: true,
    isNew: true,
    meta:{
      businessSrc: 20000,
    },
  },
  {
    // 积分待审批记录
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/PointWaitReview',
    path: '/points/points-toberecord/points-toberecord',
    subpackage: 'newPackage',
    auth: true,
    isNew: true,
    meta:{
      businessSrc: 20000,
    },
  },
  {
    // 车场查询
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/parking\\/parkfee',
    path: '/index_c/index',
    subpackage: 'views/park',
    isNew: true,
    meta:{
      businessSrc: 20000,
    },
  },
  {
    // 首页
    rule: '((mallcoo.cn\\/a\\/parking\\/\\d*$)|(mallcoo.cn\\/a\\/parking\\/\\d*\\?))',
    path: '/index_c/index',
    subpackage: 'views/park',
    meta:{
      businessSrc: 20000,
    },
  },
  {
    // 首页仅带参数
    rule: 'mallcoo.cn\\/a\\/parking\\/\\[0-9]*?',
    path: '/index_c/index',
    subpackage: 'views/park',
    meta:{
      businessSrc: 20000,
    },
  },
  {
    // 首页带参数
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\?',
    path: '/index_c/index',
    subpackage: 'views/park',
    meta:{
      businessSrc: 20000,
    },
  },

  {
    // 首页
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/Home_Index',
    path: '/index_c/index',
    subpackage: 'views/park',
    'meta': {
      'businessSrc': 5,
    },
  },
  {
    // 首页
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/home\\/index',
    path: '/index_c/index',
    subpackage: 'views/park',
    meta:{
      businessSrc: 5,
    },
  },
  {
    // 首页
    rule: 'mallcoo.cn\\/a\\/park\\/\\d*\\/Park\\/Details',
    path: '/index_c/index',
    subpackage: 'views/park',
    meta:{
      businessSrc: 5,
    },
  },
  {
    // 首页
    rule: 'mallcoo.cn\\/a\\/park\\/\\d*\\/park\\/list',
    path: '/index_c/index',
    subpackage: 'views/park',
    meta:{
      businessSrc: 5,
    },
  },
  {
    // 首页
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/ParkFee\\/PayByPlate',
    path: '/index_c/index',
    subpackage: 'views/park',
    meta:{
      businessSrc: 5,
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HZ\\/carportlock',
    path: '/carportlock/hz_index/index',
    subpackage: 'newPackage',
    isNew: true,
    meta:{
      businessSrc: 20000,
    },
  },
  // 绿宝会员车位降锁权益
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/carportlock',
    path: '/carportlock/index/index',
    subpackage: 'newPackage',
    isNew: true,
    meta:{
      businessSrc: 20000,
    },
  },
  // 港汇恒隆 绿宝会员车位降锁权益
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/GHHL\\/carportlock',
    path: '/carportlock/gh_index/index',
    subpackage: 'newPackage',
    isNew: true,
    meta:{
      businessSrc: 20000,
    },
  },
  // 绿宝会员车位降锁记录
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/recordlist',
    path: '/carportlock/recordlist/index',
    subpackage: 'newPackage',
    isNew: true,
    meta:{
      businessSrc: 20000,
    },
  },
  {
    // 机械车位扫码页面
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/getGarageCode',
    path: '/ParkGarage/getGarageCode/getGarageCode',
    subpackage: 'views/park',
    isNew: true,
    meta:{
      businessSrc: 20000,
    },
  },
  {
    // 机械车位等待操作员页面
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/garageOrderState',
    path: '/ParkGarage/garageOrderState/garageOrderState',
    subpackage: 'views/park',
    isNew: true,
    meta:{
      businessSrc: 20000,
    },
  },
  {
    // 机械车位在线聊天
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/contactOnline',
    path: '/ParkGarage/contactOnline/contactOnline',
    subpackage: 'views/park',
    isNew: true,
    auth: true,
    meta:{
      businessSrc: 20000,
    },
  },
  {
    // 机械车位用户评价
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/parkFeedback',
    path: '/ParkGarage/feedback/feedback',
    subpackage: 'views/park',
    isNew: true,
    auth: true,
    meta:{
      businessSrc: 20000,
    },
  },
  {
    // 跳转悠泊
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/toyoubo',
    path: '/toyoubo/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
    meta:{
      businessSrc: 20000,
    },
  },
  {
    // 跳转hands free 页面
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/tohandsfree',
    path: '/handsfree/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
    meta:{
      businessSrc: 20000,
    },
  },
  {
    // 跳转第三方h5
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/Common\\/ToThirdParty',
    path: '/ToThirdParty/index',
    subpackage: 'newPackage',
    auth: true,
    isNew: true,
    meta:{
      businessSrc: 20000,
    },
  },
  // nft
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/nftOnline',
    path: '/nftOnline/index',
    subpackage: 'newPackage',
    auth: true,
    isNew: true,
    meta:{
      businessSrc: 20000,
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/nftUnderline',
    path: '/nftUnderline/index',
    subpackage: 'newPackage',
    auth: true,
    isNew: true,
    meta:{
      businessSrc: 20000,
    },
  },
]
