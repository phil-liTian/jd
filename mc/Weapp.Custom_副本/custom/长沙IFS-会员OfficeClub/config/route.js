const customRoute = [
  // 首页
  {
    //首页
    rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
    path: '/views/home/index_c/index',
    auth: false,
    isHome: true,
  },
  {
    // 个人资料页面
    rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
    path: '/center_c/index',
    subpackage: 'views/user',
    auth: true,
    isNew: false,
  },
  // 精美礼券
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/ifs-officeClub/gift/list_c',
    path: '/list_c/index',
    subpackage: 'views/gift',
    auth: false,
    isNew: true,
  },
  // 专属服务
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/ifs-officeClub/service/exclusive_c',
    path: '/exclusive_c/index',
    subpackage: 'views/service',
    auth: false,
    isNew: true,
  },
  // 消息中心
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/ifs-officeClub/service/notice_c',
    path: '/notice_c/index',
    subpackage: 'views/service',
    auth: false,
    isNew: true,
  },
  // 个人信息
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/ifs-officeClub/user/info_c',
    path: '/info_c/index',
    subpackage: 'views/user',
    auth: false,
    isNew: true,
  },
  // 活动详情
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/ifs-officeClub/active/detail_c',
    path: '/detail_c/index',
    subpackage: 'views/active',
    auth: false,
    isNew: true,
  },
  // 更多活动
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/ifs-officeClub/active/moreActive_c',
    path: '/moreActive_c/index',
    subpackage: 'views/active',
    auth: false,
    isNew: true,
  },
]

module.exports = customRoute
