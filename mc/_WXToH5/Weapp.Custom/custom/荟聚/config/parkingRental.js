const parkRoute = [
  /* 月租车 */
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/parkingRentalIndex',
    subpackage: 'views/parkingRental',
    path: '/index/index',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20000,
      mrk: '55dd19',
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/parkingRentalResult',
    subpackage: 'views/parkingRental',
    path: '/result/index',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20000,
      mrk: '47d54d',
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/parkingRentalOrderList',
    subpackage: 'views/parkingRental',
    path: '/orderList/index',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20000,
      mrk: '32f158',
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/parkingRentalOrderDetail',
    subpackage: 'views/parkingRental',
    path: '/orderDetail/index',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20000,
      mrk: '187dad',
    },
  },
]

module.exports = parkRoute
