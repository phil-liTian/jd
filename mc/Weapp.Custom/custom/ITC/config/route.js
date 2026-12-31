const customRoute = [
  {
    //活动优惠列表
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/list.*(\\?|&)t=2',
    path: '/promotion/index/index',
    subpackage: 'custom',
    auth: false,
  },
  {
    //商户列表首页
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/shop\\/list',
    path: '/shop/index/index',
    subpackage: 'custom',
    auth: false,
  },
  {
    //礼品列表
    rule: "((mallcoo.cn\\/a\\/gift\\/\\d*(|\\/list)$)|(mallcoo.cn\\/a\\/gift\\/\\d*(|\\/list)\\?))",
    path: "/gift/index/index",
    subpackage: 'custom',
    auth: true,
  },
  {
    //个人中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/user/center/center',
    subpackage: 'custom',
    auth: true,
  },
  //扫码积分
  {
    rule: "((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral\\?))",
    path: "/selfintegral_c/index",
    subpackage: 'views/user',
    auth: true
  },
  //扫码积分提交页面
  {
    rule: "mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral\\/confirm",
    path: "/selfintegral_confirm/index",
    subpackage: 'views/user',
    auth: true,
    isNew: true
  }, 
  //更新会员信息
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/ITC\\/changeinfo",
    path: "/cardinfo_c/index",
    subpackage: 'views/user',
    auth: true,
    isNew: true
  },
  {
    //积分查询
    rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list\\?))',
    path: '/user/point/list/index',
    auth: true,
    subpackage: 'custom',
  },
]
module.exports = customRoute
