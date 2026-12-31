const customRoute = [
  
  {
    //小电充电宝
    rule: "mallcoo.cn\\/a\\/custom\\/\\d*\\/yuyuan\\/Xiaodian",
    path: '/xiaodian/index',
    isNew:true,
    subpackage: 'custom'
  },
  {
		//会员权益
		rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/yuyuan\\/rights',
		path: '/centerEquity/index',
		subpackage: 'custom',
		isNew: true,
		auth: true,
	},
  {
		//个人中心
		rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
		path: '/center_c/center',
		subpackage: 'views/user',
		auth: false,
	},
  {
		//首页
		rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
		path: '/views/home/index_c/index',
		auth: false,
		isHome: true,
	}
]

module.exports = customRoute
