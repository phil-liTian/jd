const parkRoute = [
  {
    // 车场查询
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/parking\\/parkfee',
    path: '/index_c/index',
    subpackage: 'views/park',
    isNew: true,
    'meta': {
      'businessSrc': 5,
    },
  },
  {
    // 首页
    rule: '((mallcoo.cn\\/a\\/parking\\/\\d*$)|(mallcoo.cn\\/a\\/parking\\/\\d*\\?))',
    path: '/index_c/index',
    subpackage: 'views/park',
  },
  {
    // 首页仅带参数
    rule: 'mallcoo.cn\\/a\\/parking\\/\\[0-9]*?',
    path: '/index_c/index',
    subpackage: 'views/park',
  },
  {
    // 首页带参数
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\?',
    path: '/index_c/index',
    subpackage: 'views/park',
  },
  {
    // 首页
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/Home_Index',
    path: '/index_c/index',
    subpackage: 'views/park',
  },
  {
    // 首页
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/home\\/index',
    path: '/index_c/index',
    subpackage: 'views/park',
  },
  {
    // 首页
    rule: 'mallcoo.cn\\/a\\/park\\/\\d*\\/Park\\/Details',
    path: '/index_c/index',
    subpackage: 'views/park',
  },
  {
    // 首页
    rule: 'mallcoo.cn\\/a\\/park\\/\\d*\\/park\\/list',
    path: '/index_c/index',
    subpackage: 'views/park',
  },
  {
    // 首页
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/ParkFee\\/PayByPlate',
    path: '/index_c/index',
    subpackage: 'views/park',
  },
  {
    // 缴费记录
    rule: 'mallcoo.cn\\/a\\/park(ing)?\\/\\d*\\/Order\\/List',
    path: '/Order_c/List',
    subpackage: 'views/park',
  },
  {
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/BindCar\\/BindCarManageEdit',
    path: '/BindCar_c/BindCarManageEdit',
    subpackage: 'views/park',
    auth: true,
  },
  {
    // 车辆管理
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/BindCar\\/BindCarManage',
    path: '/BindCar_c/BindCarManageV2',
    subpackage: 'views/park',
    auth: true,
  },
  {
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/BindCar\\/UserDeductionTypes',
    path: '/BindCar_c/UserDeductionTypes',
    subpackage: 'views/park',
    auth: true,
  },
  {
    // 添加车辆
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/BindCar\\/AddBindCar',
    path: '/BindCar_c/AddBindCar',
    subpackage: 'views/park',
    auth: true,
  },
  {
    // 支付订单详情
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/ParkFee\\/FeeDetails',
    path: '/ParkFee/FeeDetails_c/FeeDetails',
    subpackage: 'views/park',
  },
  {
    // 支付结果
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/Order\\/PayResult\\?parkType=[^1]',
    path: '/Order_c/PayResult',
    subpackage: 'views/park',
    isNew: true,
    'meta': {
      'businessSrc': 5,
    },
  },
  {
    // 订单详情
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/Order\\/Details',
    path: '/Order_c/Details',
    subpackage: 'views/park',
  },
  {
    // 订单详情
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/ParkFee\\/FeeSnapShot',
    path: '/ParkFee/FeeSnapShot_c/FeeSnapShot',
    subpackage: 'views/park',
  },
  {
    // 错误页面
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/Error\\/Error',
    path: '/Error_c/Error',
    subpackage: 'views/park',
  },
  {
    // 申请开票
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/Invoice\\/ApplyInvoice',
    path: '/Invoice_c/ApplyInvoice',
    subpackage: 'views/park',
  },
  {
    // 智慧停车
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/parking\\/SmartPark',
    path: '/SmartPark_c/index',
    subpackage: 'views/park',
    isNew: true,
    'meta': {
      'businessSrc': 5,
    },
  },
  {
    // 智慧停车
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/qttgl\\/noPwdPayDiscountInfo',
    path: '/noPwdPayDiscountInfo/index',
    subpackage: 'views/park',
    isNew: true,
    'meta': {
      'businessSrc': 5,
    },
  },
  {
    // 无牌车
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/qttgl\\/unlicensedCar',
    path: '/unlicensedCar/index',
    subpackage: 'views/park',
    isNew: true,
    'meta': {
      'businessSrc': 5,
    },
  },
]

module.exports = parkRoute
