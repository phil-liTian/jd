const customParkRoute = [
  // {
  //   //首页
  //   rule: '((mallcoo.cn\\/a\\/parking\\/(10296|10764|10763)$)|(mallcoo.cn\\/a\\/parking\\/(10296|10764|10763)\\?))',
  //   subpackage: 'views/park',
  //   path: '/index/index',
  //   auth: true,
  //   isNew: true,
  //   replaceattr: true,
  //   "meta": {
  //     "businessSrc": 5
  //   }
  // },
  // {
  //   //首页
  //   rule: 'mallcoo.cn\\/a\\/parking\\/(10296|10764|10763)\\/home\\/index',
  //   subpackage: 'views/park',
  //   path: '/index/index',
  //   auth: true,
  //   isNew: true,
  //   replaceattr: true,
  //   "meta": {
  //     "businessSrc": 5
  //   }
  // },
  // {
  //   //首页
  //   rule: 'mallcoo.cn\\/a\\/park\\/(10296|10764|10763)\\/Park\\/Details',
  //   subpackage: 'views/park',
  //   path: '/index/index',
  //   auth: true,
  //   isNew: true,
  //   replaceattr: true,
  //   "meta": {
  //     "businessSrc": 5
  //   }
  // },
  // {
  //   //首页
  //   rule: 'mallcoo.cn\\/a\\/park\\/(10296|10764|10763)\\/park\\/list',
  //   subpackage: 'views/park',
  //   path: '/index/index',
  //   auth: true,
  //   isNew: true,
  //   replaceattr: true,
  //   "meta": {
  //     "businessSrc": 5
  //   }
  // },
  // {
  //   //首页
  //   rule: 'mallcoo.cn\\/a\\/parking\\/(10296|10764|10763)\\/ParkFee\\/PayByPlate',
  //   subpackage: 'views/park',
  //   path: '/index/index',
  //   auth: true,
  //   isNew: true,
  //   replaceattr: true,
  //   "meta": {
  //     "businessSrc": 5
  //   }
  // },
  // {
  //   //首页
  //   rule: 'mallcoo.cn\\/a\\/parking\\/(10296|10764|10763)\\/Home_Index',
  //   subpackage: 'views/park',
  //   path: '/index/index',
  //   auth: true,
  //   isNew: true,
  //   replaceattr: true,
  //   "meta": {
  //     "businessSrc": 5
  //   }
  // },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xtd\\/(bookingParking$)|(mallcoo.cn\\/a\\/custom\\/\\d*\\/xtd\\/bookingParking\\?)',
    path: '/bookingParking_c/index',
    isNew: true,
    subpackage: 'views/park',
    "meta": {
      "businessSrc": 5
    }
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xtd\\/bookingParkingReport',
    path: '/bookingParkingReport_c/index',
    isNew: true,
    subpackage: 'views/park',
    "meta": {
      "businessSrc": 5
    }
  },
]
module.exports = customParkRoute
