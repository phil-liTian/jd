module.exports = [
  {
    // 申请
    rule: 'mallcoo.cn/a/privator/\\d*/apply/index',
    path: '/privator/apply/index',
    subpackage: 'views/roles',
    isNew: true,
    meta: {
      mrk: 'wsk_home/roles/privator/apply/index',
      businessSrc: 3,
    },
  },
  {
    // 实名认证
    rule: 'mallcoo.cn/a/privator/\\d*/outhreal/index',
    path: '/privator/outhReal/index',
    subpackage: 'views/roles',
    isNew: true,
    meta: {
      mrk: 'wsk_home/roles/privator/outhReal/index',
      businessSrc: 3,
    },
  },

  {
    // 钱包
    rule: 'mallcoo.cn/a/privator/\\d*/mywallet/index',
    path: '/privator/mywallet/index',
    subpackage: 'views/roles',
    isNew: true,
    meta: {
      mrk: 'wsk_home/roles/privator/mywallet/index',
      businessSrc: 3,
    },
  },

  {
    // 我的下级
    rule: 'mallcoo.cn/a/privator/\\d*/sindex/index',
    path: '/privator/sindex/index',
    subpackage: 'views/roles',
    isNew: true,
    meta: {
      mrk: 'wsk_home/roles/privator/sindex/index',
      businessSrc: 3,
    },
  },
]
