const customRoute = [
  {
    // 车辆管理
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/BindCar\\/BindCarManage',
    path: '/bindCar_c/bindCar',
    subpackage: 'views/park',
    isNew:true,
    auth: true,
    "meta": {
      "showPopJifen": true,
      "businessSrc": 5
    }
  },
  {
    // 添加车辆
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/BindCar\\/AddBindCar',
    path: '/bindCar_c/addBindCar',
    subpackage: 'views/park',
    auth: true,
    isNew:true,
    "meta": {
      "showPopJifen": true,
      "businessSrc": 5
    }
  },
  {
    // 车场首页
    rule: '((mallcoo.cn\\/a\\/parking\\/\\d*$)|(mallcoo.cn\\/a\\/parking\\/\\d*\\?))',
    path: '/index_c/index',
    subpackage: 'views/park',
    auth: true,
    isNew:true,
    "meta": {
      "showPopJifen": true,
      "businessSrc": 5
    }
  },
  {
    // 车场首页
    rule: 'mallcoo.cn\\/a\\/parking\\/\\[0-9]*?',
    path: '/index_c/index',
    subpackage: 'views/park',
    auth: true,
    isNew: true,
    "meta": {
      "showPopJifen": true,
      "businessSrc": 5
    },
  },
  {
    // 车场首页
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\?',
    path: '/index_c/index',
    subpackage: 'views/park',
    auth: true,
    isNew: true,
    "meta": {
      "showPopJifen": true,
      "businessSrc": 5
    },
  },
  {
    // 车场首页
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/Home_Index',
    path: '/index_c/index',
    subpackage: 'views/park',
    auth: true,
    isNew:true,
    "meta": {
      "showPopJifen": true,
      "businessSrc": 5
    }
  },
  {
    // 车场首页
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/home\\/index',
    path: '/index_c/index',
    subpackage: 'views/park',
    auth: true,
    isNew:true,
    "meta": {
      "showPopJifen": true,
      "businessSrc": 5
    }
  },
  {
    // 车场首页
    rule: 'mallcoo.cn\\/a\\/park\\/\\d*\\/Park\\/Details',
    path: '/index_c/index',
    subpackage: 'views/park',
    auth: true,
    isNew:true,
    "meta": {
      "showPopJifen": true,
      "businessSrc": 5
    }
  },
  {
    // 车场首页
    rule: 'mallcoo.cn\\/a\\/park\\/\\d*\\/park\\/list',
    path: '/index_c/index',
    subpackage: 'views/park',
    auth: true,
    isNew:true,
    "meta": {
      "showPopJifen": true,
      "businessSrc": 5
    }
  },
  {
    // 车场首页
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/ParkFee\\/PayByPlate',
    path: '/index_c/index',
    subpackage: 'views/park',
    auth: true,
    isNew:true,
    "meta": {
      "showPopJifen": true,
      "businessSrc": 5
    }
  }
]

module.exports = customRoute
