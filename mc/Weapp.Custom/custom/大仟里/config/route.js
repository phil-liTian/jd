const customRoute = [
  {
    // 首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/views/home/index_c/index',
    auth: false,
    isHome: true,
    meta: {
      businessSrc: 15,
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/bookingParking/index',
    path: '/bookingParking/index',
    isNew: true,
    subpackage: 'views/park',
    meta: {
      businessSrc: 20000,
      mrk: '2d3728',
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/bookingParking/report',
    path: '/bookingParkingReport/index',
    isNew: true,
    subpackage: 'views/park',
    meta: {
      businessSrc: 20000,
      mrk: '449961',
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/bookingParking/detail',
    path: '/bookingParkingDetail/index',
    isNew: true,
    subpackage: 'views/park',
    meta: {
      businessSrc: 20000,
      mrk: 'eca69a',
    },
  }, {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/bookingParking/result',
    path: '/bookingParkingResult/index',
    isNew: true,
    subpackage: 'views/park',
    meta: {
      businessSrc: 20000,
      mrk: '54899f',
    },
  },
]
module.exports = customRoute
