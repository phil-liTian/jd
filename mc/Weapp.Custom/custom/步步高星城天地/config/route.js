const customRoute = [
  {
    //车位预约
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/BBG/bookParking',
    path: '/bookParking/index',
    subpackage: 'views/park',
    isNew: true
  },
  {
    //车位预约记录
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/BBG/parkingRecord',
    path: '/parkingRecord/index',
    subpackage: 'views/park',
    isNew: true
  },
]
module.exports = customRoute
