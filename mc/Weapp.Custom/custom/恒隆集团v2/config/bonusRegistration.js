module.exports = [
  {
    // 小票详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/bonusRegistrationRecordDetail',
    path: '/recordDetail/index',
    subpackage: 'views/bonusRegistration',
    auth: true,
    isNew: true,
    meta:{
      mrk: '3f5875',
      businessSrc: 20000,
    },
  },
  {
    // 积分登记记录
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/PointWaitReview',
    path: '/points-toberecord/points-toberecord',
    subpackage: 'views/bonusRegistration',
    auth: true,
    isNew: true,
    meta:{
      mrk: 'wsk_custom/HL/PointWaitReview',
      businessSrc: 20000,
    },
  },
  {
    // 扫码上传 smartpos 积分
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/HL\\/WXQR',
    path: '/upfail/upfail',
    subpackage: 'views/bonusRegistration',
    auth: true,
    isNew: true,
    meta:{
      businessSrc: 20000,
    },
  },
]

