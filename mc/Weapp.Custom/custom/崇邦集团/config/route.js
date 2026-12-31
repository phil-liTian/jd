const readBooking = require('./readBooking')
const customRoute = [
  ...readBooking,
  {
    // 邀请奖励
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/SBSHGC\\/index',
    path: '/inviteReward/index/index',
    auth: true,
    isNew: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 20000,
    },
  },
  {
    // 邀请海报
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/SBSHGC\\/poster',
    path: '/inviteReward/poster/index',
    isNew: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 20000,
    },
  },
  {
    // 邀请奖励
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/SBSHGC\\/rewardlist',
    path: '/inviteReward/rewardlist/index',
    auth: true,
    isNew: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 20000,
    },
  },
  {
    // 受邀奖励
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/SBSHGC\\/rewardscore',
    path: '/inviteReward/rewardscore/index',
    auth: true,
    isNew: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 20000,
    },
  },
  {
    // 邀请记录
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/SBSHGC\\/inviterecord',
    path: '/inviteReward/inviterecord/index',
    auth: true,
    isNew: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 20000,
    },
  },
  {
    // 完善用户资料
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/cardinfo',
    path: '/cardinfo_c/index',
    auth: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 16,
    },
  },
  {
    // 定制 优惠信息 广告页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/SBSHGC\\/DiscountAD',
    path: '/discountAD/index/index',
    auth: true,
    isNew: true,
    subpackage: 'newPackage',
    'meta': {
      'businessSrc': 20000,
    },
  },
  {
    // 个人中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
    'meta': {
      'showPopJifen': true,
      businessSrc: 16,
    },
  },
  {
    // 数衍小程序
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/CBJT\\/SyBillList',
    path: '/billList/index',
    subpackage: 'views/sy_bill_plugin_c',
    isNew: true,
    auth: true,
    'meta': {
      'businessSrc': 20000,
    },
  },
  {
    // 账号设置
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/accountSetting',
    path: '/accountSetting/index',
    subpackage: 'views/user',
    isNew: true,
    auth: true,
  },
  {
    // 小程序跳转
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/navigateToMiniProgram',
    path: '/redirect/redirect',
    isNew: true,
    subpackage: 'newPackage',
    meta: {
      'businessSrc': 20000,
    },
  },
]

module.exports = customRoute
