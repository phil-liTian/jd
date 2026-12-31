const distributor = require('./distributor.js')
const privator = require('./privator.js')
module.exports = [
  {
    // 首页
    rule: 'mallcoo.cn/a/roles/\\d*/index/index',
    path: '/index/index',
    subpackage: 'views/roles',
    isNew: true,
    meta: {
      mrk: 'wsk_home/roles/index/index',
      businessSrc: 3,
    },
  },
  {
    // 报表
    rule: 'mallcoo.cn/a/roles/\\d*/report/index',
    path: '/report/index',
    subpackage: 'views/roles',
    isNew: true,
    meta: {
      mrk: 'wsk_home/roles/report/index',
      businessSrc: 3,
    },
  },

  {
    // 客户订单列表
    rule: 'mallcoo.cn/a/roles/\\d*/customerorders/index',
    path: '/customerorders/index',
    subpackage: 'views/roles',
    isNew: true,
    meta: {
      mrk: 'wsk_home/roles/customerorders/index',
      businessSrc: 3,
    },
  },
  {
    // 客户列表
    rule: 'mallcoo.cn/a/roles/\\d*/customerlist/index',
    path: '/customerlist/index',
    subpackage: 'views/roles',
    isNew: true,
    meta: {
      mrk: 'wsk_home/roles/customerlist/index',
      businessSrc: 3,
    },
  },
  {
    // 首页生成海报文章参数配置
    rule: 'mallcoo.cn/a/roles/\\d*/productdetail/index',
    path: '/productdetail/index',
    subpackage: 'views/roles',
    isNew: true,
    meta: {
      mrk: 'wsk_home/roles/productdetail/index',
      businessSrc: 3,
    },
  },
  {
    // 邀请用户
    rule: 'mallcoo.cn/a/roles/\\d*/invite/index',
    path: '/invite/index',
    subpackage: 'views/roles',
    isNew: true,
    meta: {
      mrk: 'wsk_home/roles/invite/index',
      businessSrc: 3,
    },
  },
  {
    // 我的钱包明细
    rule: 'mallcoo.cn/a/roles/\\d*/settled/index',
    path: '/settled/index',
    subpackage: 'views/roles',
    isNew: true,
    meta: {
      mrk: 'wsk_home/roles/roles/settled/index',
      businessSrc: 3,
    },
  },
  {
    // 员工分享官开单作业
    rule: 'mallcoo.cn/a/roles/\\d*/firstBillReward/index',
    path: '/firstBillReward/index',
    subpackage: 'views/roles',
    isNew: true,
    meta: {
      mrk: 'wsk_home/roles/roles/firstBillReward/index',
      businessSrc: 3,
    },
  },
  {
    // 员工分享官开单作业领取步骤
    rule: 'mallcoo.cn/a/roles/\\d*/firstBillReward/steps',
    path: '/firstBillReward/steps',
    subpackage: 'views/roles',
    isNew: true,
    meta: {
      mrk: 'wsk_home/roles/roles/firstBillReward/steps',
      businessSrc: 3,
    },
  },
  {
    // 员工分享官开单作业领取步骤
    rule: 'mallcoo.cn/a/roles/\\d*/firstBillReward/rewarded',
    path: '/firstBillReward/rewarded',
    subpackage: 'views/roles',
    isNew: true,
    meta: {
      mrk: 'wsk_home/roles/roles/firstBillReward/rewarded',
      businessSrc: 3,
    },
  },
  ...privator,
  ...distributor,
]
