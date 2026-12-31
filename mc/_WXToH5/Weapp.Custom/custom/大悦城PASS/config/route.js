const customRoute = [
  {
    rule:
      '(/a\\/custom\\/\\d*\\/CYDYC\\/realname)|(/a\\/user\\/\\d*\\/realName)',
    path: '/realName/index',
    isNew: true,
    auth: true,
    subpackage: 'views/user',
    meta: {
      mrk: '68e331',
    },
  },
  {
    // 场次选择
    rule: '/a\\/hui\\/\\d*\\/activity\\/mtlDateChoice',
    path: '/joinMtl/join',
    subpackage: 'views/activity',
    auth: true,
    isNew: true,
    meta: {
      businessSrc: 7,
    },
  },
  {
    // 活动详情
    rule: '/a\\/hui\\/\\d*\\/activity\\/detailV2',
    path: '/detail_c/detail',
    subpackage: 'views/activity',
    isNew: true,
    meta: {
      hasRef: true,
      businessSrc: 7,
      businessSrcKey: 'id',
    },
  },
  {
    rule: '/a\\/student\\/\\d*\\/auth',
    path: '/auth/index',
    subpackage: 'views/student',
    isNew: true,
    auth: true,
    meta: {},
  },
  {
    // 退货补偿订单列表
    rule: '/a\\/custom\\/\\d*\\/pos\\/orderlist',
    path: '/orderlist/index',
    subpackage: 'views/pos',
    isNew: true,
    auth: true,
    meta: {},
  },
  {
    // 退货补偿订单详情
    rule: '/a\\/custom\\/\\d*\\/pos\\/orderdetail',
    path: '/orderdetail/index',
    subpackage: 'views/pos',
    isNew: true,
    auth: true,
    meta: {},
  },
  {
    rule: '/a\\/custom\\/\\d*\\/remainCount/index',
    path: '/remainCount/index',
    isNew: true,
    subpackage: 'views/park',
    meta: {
      businessSrc: 20000,
      mrk: '323542',
    },
  },
  {
    // 统一开票入口
    rule: '/a\\/parking\\/\\d*\\/invoice\\/invoiceEntry',
    path: '/Invoice/invoiceEntry',
    isNew: true,
    auth: true,
    subpackage: 'views/park',
    meta: {},
  }, {
    // 统一开票入口
    rule: '/v\\/park\\/\\d*\\/invoice\\/invoiceEntry',
    path: '/Invoice/invoiceEntry',
    isNew: true,
    auth: true,
    subpackage: 'views/park',
    meta: {},
  },
  {
    // 学生邀请首页
    rule: '/a\\/student\\/\\d*\\/invite\\/index',
    path: '/inviter/index/index',
    subpackage: 'views/student',
    isNew: true,
    auth: true,
    meta: {},
  },
  {
    // 邀请记录
    rule: '/a\\/student\\/\\d*\\/invite\\/record',
    path: '/inviter/inviterecord/index',
    subpackage: 'views/student',
    isNew: true,
    auth: true,
    meta: {},
  },
  {
    // 邀请奖励
    rule: '/a\\/student\\/\\d*\\/invite\\/reward',
    path: '/inviter/rewardlist/index',
    subpackage: 'views/student',
    isNew: true,
    auth: true,
    meta: {},
  },
  {
    // 邀请海报
    rule: '/a\\/student\\/\\d*\\/invite\\/poster',
    shortRule: '\\d*\\/sivt\\/pst',
    path: '/inviter/poster/index',
    subpackage: 'views/student',
    isNew: true,
    meta: {},
  },
  {
    // 会员中心
    rule: '(/a\\/custom\\/\\d*\\/CYDYC\\/Rights)',
    path: '/index/index',
    subpackage: 'views/customrights',
    isNew: true,
    auth: true,
    meta: {},
  },
  {
    // 会员中心详情页
    rule: '(/a\\/custom\\/\\d*\\/CYDYC\\/RightDetail)',
    path: '/detail/detail',
    subpackage: 'views/customrights',
    isNew: true,
    auth: true,
    meta: {},
  },
  {
    // 集团分类
    rule: '/a\\/shopping\\/\\d*\\/custom\\/group\\/list',
    path: '/group/list/list',
    meta: {
      businessSrc: 3,
    },
    isNew: true,
    subpackage: 'views/shopping',
  },
  {
    // 集团订单列表
    rule: '/a\\/shopping\\/\\d*\\/custom\\/group\\/orderList',
    path: '/group/orderList/index',
    meta: {
      businessSrc: 3,
    },
    isNew: true,
    auth: true,
    subpackage: 'views/shopping',
  },
  {
    // 会员优惠
    rule: '/a\\/custom\\/\\d*\\/xadyc/memberDiscount',
    path: '/memberDiscount/index',
    auth: true,
    isNew: true,
    subpackage: 'newPackage',
  },
  {
    // 车场中转页面
    rule: '/a\\/custom\\/\\d*\\/xadyc/parkInterface',
    path: '/parkInterface/index',
    auth: true,
    isNew: true,
    subpackage: 'newPackage',
  },
  {
    //订单列表
    rule: '/a\\/shopping\\/\\d*\\/order\\/list',
    path: '/order/list_c/index',
    auth: true,
    meta: {
      businessSrc: 3,
    },
    subpackage: 'views/shopping',
  },
  {
    //订单详情
    rule: '/a\\/shopping\\/\\d*\\/order\\/detail',
    path: '/order/detail_c/index',
    auth: true,
    meta: {
      businessSrc: 3,
    },
    subpackage: 'views/shopping',
  },
  {
    //申请售后退款
    rule: '/a\\/shopping\\/\\d*\\/order\\/applyrefund\\?',
    path: '/order/applyrefund_c/index',
    auth: true,
    meta: {
      businessSrc: 3,
    },
    subpackage: 'views/shopping',
  },
  {
    //商品详情页
    rule: '/a\\/shopping\\/\\d*\\/product\\/detail',
    path: '/product/detail_c/detail',
    meta: {
      hasRef: true,
      businessSrc: 3,
      businessSrcKey: 'id',
    },
    subpackage: 'views/shopping',
  },
  {
    // 体验卡定制
    rule: '/a\\/custom\\/\\d*\\/xadyc/memberExperienceCard',
    path: '/memberExperienceCard/index',
    auth: true,
    isNew: true,
    subpackage: 'newPackage',
  },
  {
    //小程序跳转
    rule: '/a\\/custom\\/\\d*\\/redirect/mb',
    path: '/mb/index',
    isNew: true,
    subpackage: 'views/redirect',
  },
]

module.exports = customRoute
