const customRoute = [
  {
    //会员权益处理
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xtd\\/rights$',
    path: '/user/rights/index',
    isNew: true,
    subpackage: 'newPackage',
  },
  {
    //定制会员权益详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xtd\\/RightsDetail',
    path: '/user/rights/detail/index',
    auth: true,
    isNew: true,
    subpackage: 'newPackage',
  },
  {
    //会员权益暂时处理
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/right\\/privilege',
    path: '/user/rights/index',
    subpackage: 'newPackage',
  },
  {
    //扫码缴费
    rule: 'mallcoo.cn\\/a\\/parking\\/\\d*\\/ParkFee\\/PayByBarcode',
    path: '/ParkFee/PayByBarcode_c/PayByBarcode',
    subpackage: 'views/park',
  },
]
module.exports = customRoute