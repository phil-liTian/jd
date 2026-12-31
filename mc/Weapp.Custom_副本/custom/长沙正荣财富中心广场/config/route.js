const customRoute = [
  {
    //邀请奖励
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/ZRCFZX\\/index',
    path: '/inviteReward/index/index',
    auth: true,
    isNew: true,
    subpackage: 'custom',
  },
  {
    //邀请海报
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/ZRCFZX\\/poster',
    path: '/inviteReward/poster/index',
    isNew: true,
    subpackage: 'custom',
  },
  {
    //邀请奖励
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/ZRCFZX\\/rewardlist',
    path: '/inviteReward/rewardlist/index',
    auth: true,
    isNew: true,
    subpackage: 'custom',
  },
  {
    //邀请记录
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/ZRCFZX\\/inviterecord',
    path: '/inviteReward/inviterecord/index',
    auth: true,
    isNew: true,
    subpackage: 'custom',
  },
]

module.exports = customRoute
