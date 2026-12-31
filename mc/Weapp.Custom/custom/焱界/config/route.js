const customRoute = [
  //登录
  {
    rule: "mallcoo.cn\\/a\\/user\\/\\d*\\/Login",
    path: "/pages/identity_c/identity",
    "meta": {
      "businessSrc": 99999
    }
  },
  {
    //认证页
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/YJ\\/authpg",
    path: '/authpg/index',
    subpackage: 'views/mix',
    isNew: true,
  },
]

module.exports = customRoute
