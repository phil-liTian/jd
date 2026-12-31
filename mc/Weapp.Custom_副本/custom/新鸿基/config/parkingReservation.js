module.exports = [
  {
    // 车场预约
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/parkingReservation',
    path: '/parkingReservation/index/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
    meta: {
      mrk: 'e59d6d',
    },
  },
  {
    // 车场状态
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/reservationStatus',
    path: '/parkingReservation/reservationStatus/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
    meta: {
      mrk: 'a89ba3',
    },
  },
  {
    // 预约记录
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/parkingRecord',
    path: '/parkingReservation/parkingRecord/index',
    subpackage: 'newPackage',
    isNew: true,
    auth: true,
    meta: {
      mrk: '958e6f',
    },
  },
]
