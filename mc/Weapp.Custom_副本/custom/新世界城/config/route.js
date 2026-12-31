const customRoute = [
  {
    /* 密码修改 */
    rule: '/a\\/custom\\/\\d*\\/changePassword',
    path: '/changePassword/index',
    auth: true,
    subpackage: 'views/user',
    isNew: true,
    meta: {
      mrk: '627faa',
    },
  },
  {
    /* 消费卡查询余额 */
    rule: '/a\\/custom\\/\\d*\\/consumerCard',
    path: '/consumerCard/index',
    auth: true,
    subpackage: 'views/user',
    isNew: true,
    meta: {
      mrk: 'a82211',
    },
  },
  {
    /* 升降级攻略 */
    rule: '/a\\/custom\\/\\d*\\/pointGuide',
    path: '/pointGuide/index',
    auth: true,
    subpackage: 'views/user',
    isNew: true,
    meta: {
      mrk: 'f82b15',
    },
  },
  {
    rule: '((/a\\/gift\\/\\d*(|\\/list)$)|(/a\\/gift\\/\\d*(|\\/list)\\?)|(/a\\/custom\\/\\d*\\/xsj\\/gift\\/index))',
    path: '/gift/index/index',
    isNew: true,
    auth: true,
    subpackage: 'newPackage',
    meta: {
      mrk: 'a705af',
    },
  },
  {
    rule: '/a\\/user\\/\\d*\\/Register\\?.*#p=agreement',
    path: '/views/identity/agreement_c/agreement',
    subpackage: '',
    isNew: true,
    meta: {
      businessSrc: 99999,
    },
  },
  {
    // 商户列表
    rule: 'mallcoo.cn\\/a\\/home\\/\\d*\\/shop\\/list',
    path: '/index_c/index',
    isNew: true,
    subpackage: 'views/shop',
    meta: {
      mrk: 'wsk_home/shop/list',
      businessSrc: 34,
    },
  },
]
module.exports = customRoute
