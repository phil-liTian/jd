module.exports = [
  {
    // 券包
    rule: '((mallcoo.cn\\/a\\/coupon\\/\\d*$)|(mallcoo.cn\\/a\\/coupon\\/\\d*\\?)|(mallcoo.cn\\/a\\/coupon\\/\\d*\\/mycoupon\\/index))',
    path: '/mycoupon_c/index',
    subpackage: 'views/coupon',
    auth: true,
  },
]
