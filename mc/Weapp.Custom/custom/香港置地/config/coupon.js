module.exports = [
  {
    // 券包
    rule: '((mallcoo.cn\\/a\\/coupon\\/\\d*$)|(mallcoo.cn\\/a\\/coupon\\/\\d*\\?)|(mallcoo.cn\\/a\\/coupon\\/\\d*\\/mycoupon\\/index))',
    path: '/mycoupon_c/index',
    subpackage: 'views/coupon',
    auth: true,
  },
  {
    // 券详情
    rule: 'mallcoo.cn\\/a\\/coupon\\/\\d*\\/mycoupon\\/details',
    path: '/mycoupon_c/details',
    subpackage: 'views/coupon',
    auth: true,
  },
  {
    // 领券中心
    rule: 'mallcoo.cn\\/a\\/cougethub\\/\\d*\\/home',
    path: '/couponCenter/home_c/home',
    subpackage: 'views/mix',
  },
]
