module.exports = [
  /* 绿能首页 */
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/greenEnergyIndex',
    path: '/index/index',
    subpackage: 'views/greenEnergy',
    isNew: true,
    meta: {
      businessSrc: 20048,
      mrk: 'a13ba5',
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/greenEnergyUser',
    path: '/user/index',
    subpackage: 'views/greenEnergy',
    isNew: true,
    meta: {
      businessSrc: 20048,
      mrk: 'ca57c8',
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/greenEnergyTask(\\?|$)',
    path: '/taskDetail/index',
    subpackage: 'views/greenEnergy',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20048,
      mrk: '67b6b8',
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/greenEnergyRank',
    path: '/rank/index',
    subpackage: 'views/greenEnergy',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20048,
      mrk: '75db47',
    },
  },
  /* 分享 */
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/greenEnergyShare',
    path: '/share/index',
    subpackage: 'views/greenEnergy',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20048,
      mrk: '501f46',
    },
  },
  /* 助力 */
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/greenEnergyAssist',
    path: '/assist/index',
    subpackage: 'views/greenEnergy',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20048,
      mrk: '3f4357',
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/greenEnergyTaskRecord',
    path: '/taskRecord/index',
    subpackage: 'views/greenEnergy',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20048,
      mrk: '71ba2c',
    },
  },
  /* 邀请记录 */
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/greenEnergyInviteRecord',
    path: '/inviteRecord/index',
    subpackage: 'views/greenEnergy',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20048,
      mrk: 'bf27ba',
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/greenEnergyExchangeRecord',
    path: '/exchangeRecord/index',
    subpackage: 'views/greenEnergy',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20048,
      mrk: 'da6242',
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/greenEnergyRecord(\\?|$)',
    path: '/energyRecord/index',
    subpackage: 'views/greenEnergy',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20048,
      mrk: 'd67727',
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/greenEnergyCarbonReductionRecord',
    path: '/carbonReductionRecord/index',
    subpackage: 'views/greenEnergy',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20048,
      mrk: '89384b',
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/greenEnergyGuide',
    path: '/guide/index',
    subpackage: 'views/greenEnergy',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20048,
      mrk: '751376',
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/greenEnergyMyCertificates',
    path: '/myCertificates/index',
    subpackage: 'views/greenEnergy',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20048,
      mrk: '751376',
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/greenEnergyRecordDetail',
    path: '/energyRecordDetail/index',
    subpackage: 'views/greenEnergy',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20048,
      mrk: '45d0b8',
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/greenEnergyLevelGuide',
    path: '/levelGuide/index',
    subpackage: 'views/greenEnergy',
    isNew: true,
    auth: true,
    meta: {
      businessSrc: 20048,
      mrk: 'b517b9',
    },
  },
]
