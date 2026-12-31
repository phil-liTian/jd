const customRoute = [
  {
    // 首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/home/index/index',
    subpackage: 'custom',
    auth: false,
    isHome: true,
    'meta': {
      'businessSrc': 15,
    },
  },
  {
    // 登录
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/Login',
    path: '/identity/identity',
    subpackage: 'custom',
    'meta': {
      'businessSrc': 99999,
    },
  },
  {
    // 注册
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/Register',
    path: '/identity/identity',
    subpackage: 'custom',
    'meta': {
      'businessSrc': 99999,
    },
  },
  {
    // 个人中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
    auth: true,
    'meta': {
      'businessSrc': 16,
    },
  },
  // {
  //   //定制扫码活动开卡页面 //2020.11.4 - 该方案，废弃（2021-10-19 删除对应文件）
  //   rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/opencard',
  //   path: '/user/cOpenCard/cOpenCard',
  //   subpackage: 'newPackage',
  //   isNew: true,
  // },
  {
    // 定制扫码活动页面
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/QRActivity',
    path: '/user/openSuccess/success',
    subpackage: 'newPackage',
    isNew: true,
    meta:{
      businessSrc: 20000,
    },
  },
  {
    // 登记
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/register',
    path: '/register/register',
    subpackage: 'custom/user',
    auth: true,
    isNew: true,
    meta:{
      businessSrc: 20000,
    },
  },
  // {
  //   //定制开卡页面 （2021-10-19）已全部覆盖所有商场，不用mallid 特殊处理
  //   rule: "mallcoo.cn\\/a\\/user\\/(10296|10232|10008|10126|10127|10208|10209|10086|10132|10243|10205|10207|10211|11053|10131|10087|11092|10206|10210|10202|10204|11408|11407)\\/obc",
  //   path: '/opencard/opencard',
  //   subpackage: 'custom/user',
  //   isNew: true,
  // },
  {
    // 定制开卡页面
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/obc',
    path: '/opencard/opencard',
    subpackage: 'custom/user',
    isNew: true,
    meta:{
      businessSrc: 99999,
    },
  },
  {
    // 上传小票
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/upload',
    path: '/upload/upload',
    subpackage: 'custom/user',
    auth: false,
    isNew: true,
    meta:{
      businessSrc: 20000,
    },
  },
  {
    // 提交信息
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/Submit',
    path: '/info/info',
    subpackage: 'custom/user',
    auth: true,
    isNew: true,
    meta:{
      businessSrc: 20000,
    },
  },
  {
    // 上传成功
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/success',
    path: '/upsuccess/upsuccess',
    subpackage: 'custom/user',
    auth: false,
    isNew: true,
    meta:{
      businessSrc: 20000,
    },
  },
  {
    // 扫码上传 smartpos 积分
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/WXQR',
    path: '/upfail/upfail',
    subpackage: 'custom/user',
    auth: true,
    isNew: true,
    meta:{
      businessSrc: 20000,
    },
  },
  {
    // smartpos
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/membership',
    path: '/membership/index',
    subpackage: 'custom/user',
    auth: true,
    isNew: true,
    meta:{
      businessSrc: 20000,
    },
  },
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
  // {
  //   //首页
  //   rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/Home_Index',
  //   path: '/index_c/index',
  //   subpackage: 'views/park',
  //   meta:{
  //     businessSrc: 20000
  //   }
  // },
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
    // 开卡成功页
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/registerSuccess',
    path: '/register/success',
    subpackage: 'newPackage',
    isNew: true,
    meta:{
      businessSrc: 20000,
    },
  },
  {
    // 开卡成功页
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/changecard',
    path: '/choosecard_c/choosecard',
    subpackage: 'views/user',
    meta:{
      businessSrc: 99999,
    },
    // isNew: true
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
    // 完善用户资料
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/cardinfo',
    path: '/cardinfo_c/index',
    subpackage: 'views/user',
    auth: true,
    'meta': {
      'businessSrc': 16,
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
  {
    // 团购订单列表
    rule: 'mallcoo.cn\\/a\\/tuan\\/\\d*\\/order\\/index',
    path: '/order_c/index/index',
    subpackage: 'views/tuan',
    auth: true,
    meta: {
      businessSrc: 4,
    },
  },
  {
    // 停车缴费记录页
    rule: 'mallcoo.cn\\/a\\/park(ing)?\\/\\d*\\/Order\\/List',
    path: '/Order_c/List',
    subpackage: 'views/park',
    meta: {
      businessSrc: 5,
    },
  },
  {
    // 报名记录
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/activity\\/SignUpRecord',
    path: '/record_c/index',
    subpackage: 'views/activity',
    auth: true,
    meta: {
      businessSrc: 7,
    },
  },
]
module.exports = customRoute
