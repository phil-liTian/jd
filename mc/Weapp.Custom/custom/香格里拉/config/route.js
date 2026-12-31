const customRoute = [
  {
    // 登录
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/Login',
    path: '/pages/identity_c/identity',
    meta: {
      businessSrc: 99999,
    },
    auth: false,
  }, {
    // 登录
    path: '/pages/identity_c/identity',
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/Register',
    meta: {
      businessSrc: 99999,
    },
    auth: false,
  },
  {
    // 用户中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
    meta: {
      businessSrc: 16,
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
    // 开卡——index
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/pointExchange',
    path: '/pointExchange/index',
    subpackage: 'views/user',
    isNew: true,
    meta: {
      businessSrc: 20000,
      mrk: '748ba2',
    },
  },{
    // 开卡——index
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/bindMember',
    path: '/bindMember/index',
    subpackage: 'views/user',
    isNew: true,
    meta: {
      businessSrc: 20000,
      mrk: '72c346',
    },
  },
  {
    // m-t.mallcoo.cn/a/user/11692/Right/Privilege
    // 会员权益
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/Right\\/Privilege',
    path: '/right/privilege/index_c/index',
    subpackage: 'views/user',
    isNew: false,
    auth: true,
  },
]
module.exports = customRoute
