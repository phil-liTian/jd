let snsRoute = require('./sns_route.js')
const customRoute = [
  ...snsRoute,
  {
    // 第三方支付收银台（H5拉起小程序支付中间页）
    rule: '/a\\/custom\\/\\d*\\/thirdpay/index',
    path: '/pages/thirdPay/index',
    isNew: true,
    isHome: false,
  },
]
module.exports = customRoute
