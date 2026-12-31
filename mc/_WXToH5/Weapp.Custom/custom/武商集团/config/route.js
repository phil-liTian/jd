const customRoute = [
  {
    //首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/custom/home/index/index',
    auth: false,
    isHome: true,
  },
  {
    //开绑卡成功页
    rule: "mallcoo.cn\\/a\\/user\\/\\d*\\/success",
    subpackage: 'views/user',
    path: "/obc/success_c/success",
  },
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/invite\\/index",
    subpackage: 'views/content',
    path: "/invitereward_c/index/index",
    auth: true
  }, //邀请记录
  {
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/invite\\/record",
    subpackage: 'views/content',
    path: "/invitereward_c/inviterecord/index",
    auth: true
  }, {//邀请奖励
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/invite\\/reward",
    subpackage: 'views/content',
    path: "/invitereward_c/rewardlist/index",
    auth: true
  }, {//邀请海报
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/invite\\/poster",
    subpackage: 'views/content',
    shortRule: "\\d*\\/ivt\\/pst",
    path: "/invitereward_c/poster/index"
  },  {
    //开卡——换绑
    "rule": "mallcoo.cn\\/a\\/user\\/\\d*\\/\\/changecard",
    "subpackage": 'custom',
    "path": "/choosecard/index",
    "isNew":true
  },
]
module.exports = customRoute
