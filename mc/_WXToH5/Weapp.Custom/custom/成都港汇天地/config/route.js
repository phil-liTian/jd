const customRoute = [
  {
    // 访客系统首页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/visitor\\/index',
    path: '/home/index',
    isNew: true,
    subpackage: 'custom/visitor'
  },
  {
    // 访客系统历史记录
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/visitor\\/history',
    path: '/history/index',
    isNew: true,
    subpackage: 'custom/visitor'
  },
  {
    // 访客系统内容登记
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/visitor\\/registerInfo',
    path: '/register/index',
    isNew: true,
    subpackage: 'custom/visitor'
  },
  {
    // 访客系统信息展示
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/visitor\\/infoDisplay',
    path: '/display/index',
    isNew: true,
    subpackage: 'custom/visitor'
  },
  {
    // 访客系统须知页面
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/visitor\\/notice',
    path: '/notice/index',
    isNew: true,
    subpackage: 'custom/visitor'
  },
  {
    // 音乐喷泉
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/musicFountain\\/index',
    path: '/home/index',
    isNew: true,
    subpackage: 'custom/musicFountain'
  }
]

module.exports = customRoute
