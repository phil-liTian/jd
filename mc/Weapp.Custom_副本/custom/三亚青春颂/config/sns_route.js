const sns_route = [
  {
    // 社群首页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/circle\\/index',
    path: '/circle/index/index',
    shortRule: '\\d*\\/circle\\/index',
    isNew: true,
    subpackage: 'views/sns',
  },
  {
    // 社群列表
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/circle\\/list',
    path: '/circle/list/index',
    isNew: true,
    subpackage: 'views/sns',
  },
  {
    // 社群详情
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/circle\\/detail',
    path: '/circle/detail/index',
    isNew: true,
    subpackage: 'views/sns',
  },
  {
    // 社群券列表
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/circle\\/coupon',
    path: '/circle/coupon/index',
    isNew: true,
    subpackage: 'views/sns',
  }, {
    // 话题首页
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/topic\\/index',
    path: '/topic/index/index',
    isNew: true,
    subpackage: 'views/sns',
  },
  {
    // UGC
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/topic\\/aha',
    path: '/topic/aha/index',
    shortRule: '\\d*\\/topic\\/aha',
    isNew: true,
    subpackage: 'views/sns',
  },
  {
    // Aha一下选择话题
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/topic\\/choosetopic',
    path: '/topic/choosetopic/index',
    isNew: true,
    subpackage: 'views/sns',
  },
  {
    // 发布话题选择关联页面
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/topic\\/relation',
    path: '/topic/relation/index',
    isNew: true,
    subpackage: 'views/sns',
  },
  {
    // 发布话题
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/topic\\/publish',
    path: '/topic/publish/index',
    isNew: true,
    subpackage: 'views/sns',
  },
  // {
  //   // 升级攻略定制H5路由
	// 	rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/nwhfsd\\/raiders',
	// 	path: '/right/raiders_c/index',
	// 	subpackage: 'views/user',
	// 	isNew: true,
  // },
]
module.exports = sns_route
