module.exports = [
  {
    // 活动优惠列表
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/list.*(\\?|&)t=2',
    path: '/mycoupon/index',
    isNew: true,
    // 领取优惠券tab支持未登录访问
    auth: false,
    subpackage: 'views/coupon',
  },

  {
    // 活动往期回顾
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/pastReview.*(\\?|&)DataType=1',
    path: '/pastReview/index',
    isNew: true,
    auth: true,
    subpackage: 'views/activity',
  },
]