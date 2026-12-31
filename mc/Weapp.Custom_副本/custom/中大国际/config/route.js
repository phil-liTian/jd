const customRoute = [
   {
    //
    rule: '((mallcoo.cn\\/a\\/coupon\\/\\d*$)|(mallcoo.cn\\/a\\/coupon\\/\\d*\\?)|(mallcoo.cn\\/a\\/coupon\\/\\d*\\/mycoupon\\/index))',
    subpackage: 'views/coupon',
    path: '/mycoupon_c/index',
    auth: true,
    meta: {
      businessSrc: 31
    },
   },
   {
    //
    rule: 'mallcoo.cn\\/a\\/coupon\\/\\d*\\/mycoupon\\/exchange',
    subpackage: 'views/coupon',
    path: '/mycoupon_c/exchange',
    isNew: true,
    auth: true,
    "meta": {
      "businessSrc": 20000
    }
   },
   {
   //
   rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/qrcode\\/index',
   subpackage: 'views/user',
   path: '/qrcode/index',
   isNew: true,
   auth: true,
   "meta": {
      "businessSrc": 20000
    }
   },
]
module.exports = customRoute
