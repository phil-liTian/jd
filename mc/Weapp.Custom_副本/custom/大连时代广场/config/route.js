const customRoute = [
  {
    //首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/views/home/index_c/index',
    auth: false,
    isHome: true,
  },
  {
    //个人中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
    auth: false,
  },
  {
    //个人中心
    rule: '((mallcoo.cn\\/a\\/coupon\\/\\d*$)|(mallcoo.cn\\/a\\/coupon\\/\\d*\\?)|(mallcoo.cn\\/a\\/coupon\\/\\d*\\/mycoupon\\/index))',
    path: '/mycoupon_c/index',
    subpackage: 'views/coupon',
    auth: true,
  },
  {
    /* 无牌车缴费 */
    rule: '/a\\/custom\\/\\d*\\/noPlatePay',
    path: '/noPlatePay/index',
    auth: false,
    subpackage: 'views/park',
    isNew: true,
    meta: {
      businessSrc: 6,
      mrk: 'noPlatePay',
    },
  },
]
module.exports = customRoute
