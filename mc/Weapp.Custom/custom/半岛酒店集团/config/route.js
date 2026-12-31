const customRoute = [
  {
    /* vsa中转页 */
    rule: '/a\\/custom\\/\\d*\\/vsaRedirect',
    path: '/vsaRedirect/index' ,
    auth: true,
    subpackage: 'views/user',
    isNew: true,
    meta: {
      mrk: '316bc6',
    },
  },
  {
    /* 功能定制详情 */
    rule: '/a\\/custom\\/\\d*\\/customDetail',
    path: '/detail/index',
    subpackage: 'newPackage',
    isNew: true,
    meta: {
      mrk: 'b18e00',
      hasRef: true,
      businessSrcKey: 'id',
    },
  },
  {
    // 登录
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/Login',
    path: '/pages/identity_c/identity',
    meta: {
      businessSrc: 99999,
      mrk: 'wsk_user/login',
    },
  },
  {
    // 开卡——index
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/obc',
    path: '/obc/index_c/index',
    subpackage: 'views/user',
    meta: {
      businessSrc: 99999,
    },
  },
  {
    // 完善用户资料
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/cardinfo',
    path: '/cardinfo_c/index',
    subpackage: 'views/user',
    auth: true,
    meta: {
      businessSrc: 16,
    },
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/bdjd\\/consume\\/list',
    path: '/consume/list/index',
    isNew: true,
    auth: true,
    subpackage: 'newPackage',
  },
  {
    /* 消费列表 */
    rule: '/a\\/custom\\/\\d*\\/consumeList',
    path: '/consumeList/index',
    auth: true,
    subpackage: 'views/user',
    isNew: true,
    meta: {
      mrk: 'cd7f8d',
    },
  },
  {
    /* 消费详情 */
    rule: '/a\\/custom\\/\\d*\\/consumeDetail',
    path: '/consumeDetail/index',
    auth: true,
    subpackage: 'views/user',
    isNew: true,
    meta: {
      mrk: '991c91',
      hasRef: true,
      businessSrcKey: 'id',
    },
  },
  {
    rule: '((/a\\/user\\/\\d*\\/selfintegral$)|(/a\\/user\\/\\d*\\/selfintegral\\?))',
    path: '/selfintegral_c/index',
    subpackage: 'views/user',
    auth: true,
    meta: {
      businessSrc: 19,
    },
  },
]
module.exports = customRoute
