const customRoute = [
  {
    //印章首页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/lyh\\/sealList',
    path: '/seal/index/rx_yzindex',
    isNew: true,
    auth: true,
    subpackage: 'custom',
    meta: {
      businessSrc: 20000
    },
  },
  {
    //印章盖章页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/lyh\\/sealSignUp',
    path: '/seal/signup/stest',
    isNew: true,
    auth: true,
    subpackage: 'custom',
    meta: {
      businessSrc: 20000
    },
  },
  {
    //现金券活动 旅悦荟
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/lyh\\/cashActivity',
    path: '/cash_activity/index/index',
    isNew: true,
    auth: true,
    subpackage: 'custom',
    meta: {
      businessSrc: 20000
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/lyh\\/CouponActivity',
    path: '/coupon_activity/index/index',
    isNew: true,
    auth: true,
    subpackage: 'custom',
    meta: {
      businessSrc: 20000
    },
  },
  // {
  //   //注册
  //   rule: "mallcoo.cn\\/a\\/user\\/\\d*\\/Register",
  //   path: "/pages/identity_c/identity",
  // },
  // {
  //   //登录
  //   rule: "mallcoo.cn\\/a\\/user\\/\\d*\\/Login",
  //   path: "/pages/identity_c/identity",
  // },
]
module.exports = customRoute
