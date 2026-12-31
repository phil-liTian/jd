module.exports = [
  {
    // 首页
    rule: '((mallcoo.cn\\/a\\/parking\\/\\d*$)|(mallcoo.cn\\/a\\/parking\\/\\d*\\?))',
    path: '/index_c/index',
    subpackage: 'views/park',
    meta: {
      showPopJifen: 3,
      businessSrc: 5,
    },
  },
  {
    // 首页
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/Home_Index',
    path: '/index_c/index',
    subpackage: 'views/park',
    meta: {
      showPopJifen: 3,
      businessSrc: 5,
    },
  },
  {
    // 首页
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/home\\/index',
    path: '/index_c/index',
    subpackage: 'views/park',
    meta: {
      showPopJifen: 3,
      businessSrc: 5,
    },
  },
  {
    // 首页
    rule: 'mallcoo.cn\\/a\\/park\\/\\d*\\/Park\\/Details',
    path: '/index_c/index',
    subpackage: 'views/park',
    meta: {
      showPopJifen: 3,
      businessSrc: 5,
    },
  },
  {
    // 首页
    rule: 'mallcoo.cn\\/a\\/park\\/\\d*\\/park\\/list',
    path: '/index_c/index',
    subpackage: 'views/park',
    meta: {
      showPopJifen: 3,
      businessSrc: 5,
    },
  },
  {
    // 首页
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/ParkFee\\/PayByPlate',
    path: '/index_c/index',
    subpackage: 'views/park',
    meta: {
      showPopJifen: 3,
      businessSrc: 5,
    },
  },
  {
    // 结果页
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/Order\\/PayResult',
    path: '/Order_c/PayResult',
    subpackage: 'views/park',
    meta: {
      businessSrc: 5,
    },
  },
  {
    // 缴费记录页
    rule: 'mallcoo.cn\\/a\\/park(ing)?\\/\\d*\\/Order\\/List',
    path: '/Order_c/List',
    subpackage: 'views/park',
    meta: {
      businessSrc: 5,
    },
  },
  {
    // 车辆绑定页
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/BindCar\\/BindCarManage',
    path: '/BindCar_c/BindCarManageV2',
    subpackage: 'views/park',
    auth: true,
    meta: {
      businessSrc: 5,
    },
  },
  {
    // 停车信息
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/ParkFee\\/FeeDetails',
    path: '/ParkFee/FeeDetails_c/FeeDetails',
    subpackage: 'views/park',
    meta: {
      businessSrc: 5,
    },
  },
]
