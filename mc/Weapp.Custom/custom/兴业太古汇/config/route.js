const customRoute = [
  {
    //用户中心
    rule: "(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)",
    path: '/home/index/index',
    auth: false,
    subpackage: 'custom',
    isNew: false,
    isHome: true,
  },
  {
    //活动列表
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/list.*(\\?|&)t=1',
    path: '/activity/list/index',
    isNew: true,
    subpackage: 'custom',
  },
  {
    //活动-报名记录
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/activity\\/SignUpRecord',
    path: '/activity/record/index/index',
    auth: true,
    subpackage: 'custom',
  },
  {
    //用户中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/user/center/center',
    auth: false,
    subpackage: 'custom',
  },
  {
    //活动-活动分类
    rule: 'mallcoo.cn\\/a\\/hui\\/\\d*\\/promotion\\/index.*(\\?|&)t=1',
    path: '/activity/list/index',
    isNew: true,
    subpackage: 'custom',
  },
  {
    //邀请海报
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xytgh\\/inviteEntrance',
    path: '/activity/invite/invite',
    isNew: true,
    subpackage: 'custom',
  },
  {
    //邀请记录
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xytgh\\/invitedrecord',
    path: '/activity/invite-record/index',
    isNew: true,
    auth: true,
    subpackage: 'custom',
  },
  {
    //奖励列表
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xytgh\\/invitereward',
    path: '/activity/reward-list/index',
    isNew: true,
    auth: true,
    subpackage: 'custom',
  },
  {
    //邀请有奖
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xytgh\\/invite',
    path: '/activity/invite-reward/index',
    isNew: true,
    auth: true,
    subpackage: 'custom',
  },
  {
    //全年优惠
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/xytgh\\/discount',
    path: '/annualDiscount/index/index',
    isNew: true,
    auth: true,
    subpackage: 'custom',
  },
  {
    //会员权益
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/Right\\/Privilege',
    path: '/user/memberRight/index',
    isNew: true,
    auth: true,
    subpackage: 'custom',
  },
  {
    //生日礼 升级礼
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/XYTGH\\/UpgradeGift',
    path: '/upgradeGift/index/index',
    isNew: true,
    auth: true,
    subpackage: 'custom',
  },
  {
    //自助积分
    rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral\\?))',
    path: '/user/selfpoint/index/index',
    auth: true,
    subpackage: 'custom',
  },
  {
    //自定义页面，后台配置组件
    rule: 'mallcoo.cn\\/a\\/view\\/\\d*\\/page\\/index',
    path: '/index_C/index',
    subpackage: 'custom',
    auth: false,
  },
  {
    //升级攻略
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/right\\/raiders',
    path: '/right/raiders_c/index',
    subpackage: 'views/user',
    auth: true,
  },
  // 积分明细
  {
    rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/point\\/list\\?))',
    path: '/point_c/list/index',
    auth: true,
    subpackage: 'views/user',
  },
]
module.exports = customRoute
