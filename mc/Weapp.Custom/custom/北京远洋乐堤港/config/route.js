const customRoute = [
  {
    //定制会员权益详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/bjyyltg\\/rights$',
    path: '/rights/index',
    auth: true,
    isNew: true,
    subpackage: 'views/user',
  },
  {
    //定制会员权益详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/bjyyltg\\/rightsDetail',
    path: '/rights/detail_c/index',
    auth: true,
    isNew: true,
    subpackage: 'views/user',
  },
]
module.exports = customRoute
