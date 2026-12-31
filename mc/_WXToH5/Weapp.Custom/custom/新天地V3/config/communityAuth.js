module.exports = [
  /* 认证表单页（填写认证信息）— 必须在主页之前，避免被主页规则抢先匹配 */
  {
    rule: 'mallcoo\\.cn\\/a\\/custom\\/\\d*\\/communityAuth\\/form',
    path: '/form/index',
    shortRule: '\\d*\\/communityAuth\\/form',
    isNew: true,
    auth: true,
    subpackage: 'views/communityAuth',
    meta: {
      businessSrc: 21001,
      mrk: '5d84bd',
    },
  },
  /* 楼宇选择页 */
  {
    rule: 'mallcoo\\.cn\\/a\\/custom\\/\\d*\\/communityAuth\\/building',
    path: '/building/index',
    shortRule: '\\d*\\/communityAuth\\/building',
    isNew: true,
    auth: true,
    subpackage: 'views/communityAuth',
    meta: {
      businessSrc: 21002,
      mrk: '6b3121',
    },
  },
  /* 认证历史页 */
  {
    rule: 'mallcoo\\.cn\\/a\\/custom\\/\\d*\\/communityAuth\\/history',
    path: '/history/index',
    shortRule: '\\d*\\/communityAuth\\/history',
    isNew: true,
    auth: true,
    subpackage: 'views/communityAuth',
    meta: {
      businessSrc: 21003,
      mrk: 'f1a4ca',
    },
  },
  /* 社区身份认证（主页，选择认证类型）— 放最后，规则用 (?:\?|$) 锚定结尾防止误匹配子页面 */
  {
    rule: 'mallcoo\\.cn\\/a\\/custom\\/\\d*\\/communityAuth(?:\\?|$)',
    path: '/index/index',
    shortRule: '\\d*\\/communityAuth(?:\\?|$)',
    isNew: true,
    auth: true,
    subpackage: 'views/communityAuth',
    meta: {
      businessSrc: 21000,
      mrk: '3712e5',
    },
  },
]
