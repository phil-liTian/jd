const customRoute = [
  {
    // 个人中心
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/center',
    subpackage: 'views/user',
  },
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/newMemberGift',
    path: '/newMemberGift/index',
    subpackage: 'views/user',
    isNew: true,
  },
  {
    rule: '\\/a\\/custom\\/\\d*\\/tonew',
    path: '/pages/tonew/index',
  },
]
module.exports = customRoute
