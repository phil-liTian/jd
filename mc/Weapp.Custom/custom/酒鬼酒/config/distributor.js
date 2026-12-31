module.exports = [
  {
    // 普通分享管以及员工分享管申请合并入口
    rule: 'mallcoo.cn/a/distributor/\\d*/applymain/index',
    path: '/distributor/applymain/index',
    subpackage: 'views/roles',
    isNew: true,
    meta: {
      mrk: 'wsk_home/roles/distributor/applymain/index',
      businessSrc: 3,
    },
  },
  {
    // 申请
    rule: 'mallcoo.cn/a/distributor/\\d*/apply/index',
    path: '/distributor/apply/index',
    subpackage: 'views/roles',
    isNew: true,
    meta: {
      mrk: 'wsk_home/roles/distributor/apply/index',
      businessSrc: 3,
    },
  },
  {
    // 员工申请
    rule: 'mallcoo.cn/a/distributor/\\d*/staffapply/index',
    path: '/distributor/staffapply/index',
    subpackage: 'views/roles',
    isNew: true,
    meta: {
      mrk: 'wsk_home/roles/distributor/staffapply/index',
      businessSrc: 3,
    },
  },
  {
    // 实名认证
    rule: 'mallcoo.cn/a/distributor/\\d*/outhreal/index',
    path: '/distributor/outhReal/index',
    subpackage: 'views/roles',
    isNew: true,
    meta: {
      mrk: 'wsk_home/roles/distributor/outhReal/index',
      businessSrc: 3,
    },
  },

  {
    // 钱包
    rule: 'mallcoo.cn/a/distributor/\\d*/mywallet/index',
    path: '/distributor/mywallet/index',
    subpackage: 'views/roles',
    isNew: true,
    meta: {
      mrk: 'wsk_home/roles/distributor/mywallet/index',
      businessSrc: 3,
    },
  },
  {
    // 我的下级
    rule: 'mallcoo.cn/a/distributor/\\d*/mycustomers/index',
    path: '/distributor/mycustomers/index',
    subpackage: 'views/roles',
    isNew: true,
    meta: {
      mrk: 'wsk_home/roles/distributor/mycustomers/index',
      businessSrc: 3,
    },
  },
  {
    // 我的下级
    rule: 'mallcoo.cn/a/distributor/\\d*/sindex/index',
    path: '/distributor/sindex/index',
    subpackage: 'views/roles',
    isNew: true,
    meta: {
      mrk: 'wsk_home/roles/distributor/sindex/index',
      businessSrc: 3,
    },
  },
  {
    // 我的分享官列表
    rule: 'mallcoo.cn/a/distributor/\\d*/fxlist/index',
    path: '/distributor/fxlist/index',
    subpackage: 'views/roles',
    isNew: true,
    meta: {
      mrk: 'wsk_home/roles/distributor/fxlist/index',
      businessSrc: 3,
    },
  },
]
