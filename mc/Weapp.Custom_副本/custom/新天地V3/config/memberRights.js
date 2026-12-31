module.exports = [
  /* 权益中心（会员中心主页，当前卡级） */
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/memberRights\\/center',
    path: '/center/index',
    shortRule: '\\d*\\/memberRights\\/center',
    isNew: true,
    auth: true,
    subpackage: 'views/memberRights',
    meta: {
      businessSrc: 20000,
      mrk: '10362a',
    },
  },
  /* 我的权益（切换卡级查看全部） */
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/memberRights\\/index',
    path: '/index/index',
    shortRule: '\\d*\\/memberRights\\/index',
    isNew: true,
    auth: true,
    subpackage: 'views/memberRights',
    meta: {
      businessSrc: 20001,
      mrk: 'f2f5cd',
    },
  },
  {
    //升降级攻略
    rule: '/a\\/user\\/\\d*\\/right\\/raiders',
    path: '/right/raiders_c/index',
    auth: true,
    subpackage: 'views/user',
    meta: {
      businessSrc: 16,
      mrk: '924dff',
    },
  },
  
]
