const customRoute = [
	// {
	//   //首页 当前版本基于dev 3.3
	//   rule: 'mallcoo.cn\\/a\\/custom\\/\\/home\\/\\d*$',
	//   path: '/home/index/index',
	//   subpackage: 'custom',
	//   isHome: true,
	// },
	{
		//首页
		rule: '(mallcoo.cn/a/home/\\d*/?$)|(mallcoo.cn/a/home/\\d*/?\\?)',
		path: '/views/home/index_c/index',
		auth: false,
		isHome: true,
	},
	{
		//积分抵现动态二维码
		rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/bfc\\/pointcredit',
		path: '/pointcredit/index',
		subpackage: 'custom',
		isNew: true,
		auth: true,
	},
	{
		//享道出行
		rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/bfc\\/enjoyroad',
		path: '/enjoyroad/index',
		subpackage: 'custom',
		isNew: true,
		auth: true,
	},
	{
		//任务升级
		rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/MemberQuest\\/GetQuestList',
		path: '/taskupgrade/index',
		subpackage: 'custom',
		isNew: true,
		auth: true,
	},
	{
		//任务奖励
		rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/bfc\\/GetRewardlist',
		path: '/taskreward/index',
		subpackage: 'custom',
		isNew: true,
		auth: true,
	},
	{
		//我的奖励
		rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/bfc\\/myReward',
		path: '/myReward/index',
		subpackage: 'custom',
		isNew: true,
		auth: true,
	},
	// {
	//   //积分领取
	//   rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/point\\/index',
	//   path: '/point/index',
	//   subpackage: 'custom',
	//   isNew: true,
	//   auth: true,
	// },
	{
		//更多权益
		rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/bfc\\/fyhRights',
		path: '/equity/index',
		subpackage: 'custom',
		isNew: true,
		auth: true,
	},
	{
		//复游会
		rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/bfc\\/fyhIndex',
		path: '/fyh/index',
		subpackage: 'custom',
		isNew: true,
		auth: true,
	},
	{
		//会员权益
		rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/bfc\\/rights',
		path: '/centerEquity/index',
		subpackage: 'custom',
		isNew: true,
		auth: true,
	},
	{
		//权益详情
		rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/bfc\\/equilty',
		path: '/equiltyDetail/index',
		subpackage: 'custom',
		isNew: true,
		auth: true,
	},
	{
		//自助积分
		rule: '((mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral$)|(mallcoo.cn\\/a\\/user\\/\\d*\\/selfintegral\\?))',
		path: '/selfpoint_c/index',
		subpackage: 'views/user',
		auth: true,
	},
	{
		//升级攻略
		rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/right\\/raiders',
		path: '/right/raiders_c/index',
		subpackage: 'views/user',
		auth: false,
	},
	{
		//升级攻略定制H5路由
		rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/bfc\\/raiders',
		path: '/right/raiders_c/index',
		subpackage: 'views/user',
		isNew: true,
	},
	{
		//个人中心
		rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
		path: '/center_c/center',
		subpackage: 'views/user',
		auth: false,
	},
	{
		//付费会员首页
		rule: '((mallcoo.cn\\/a\\/vip\\/\\d*$)|(mallcoo.cn\\/a\\/vip\\/\\d*\\?))',
		path: '/index_c/index',
		subpackage: 'views/payvip',
		auth: true,
	},
	{
		//付费会员权益页面
		rule: 'mallcoo.cn\\/a\\/vip\\/\\d*\\/privilege\\/detail',
		path: '/privilegedetail_c/index',
		subpackage: 'views/payvip',
		auth: true,
	},
	{
		//付费会员支付页面
		rule: 'mallcoo.cn\\/a\\/vip\\/\\d*\\/order\\/confirm',
		path: '/order_c/index',
		subpackage: 'views/payvip',
		auth: true,
	},
	{
		//宠物列表页面
		rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/bfcpet\\/list',
		path: '/list/index',
		subpackage: 'newPackage/pet',
		auth: true,
		isNew: true,
	},
	{
		//宠物详情页面
		rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/bfcpet\\/detail',
		path: '/detail/index',
		subpackage: 'newPackage/pet',
		auth: true,
		isNew: true,
	},
	 // 地锁
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/carportlock\\/index',
    path: '/index/index',
    subpackage: 'newPackage/carportlock',
    isNew: true,
    meta:{
      businessSrc: 20000,
			mrk: '5a2e3e',
    },
  },
  // 地锁记录
  {
    rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/carportlock\\/recordlist',
    path: '/recordlist/index',
    subpackage: 'newPackage/carportlock',
    isNew: true,
    meta:{
      businessSrc: 20000,
			mrk: 'af2fdc',
    },
  },
	{
		//我的卡包
		rule: '((/a\\/coupon\\/\\d*$)|(/a\\/coupon\\/\\d*\\?)|(/a\\/coupon\\/\\d*\\/mycoupon\\/index))',
      path: '/mycoupon/index_c',
      auth: true,
      meta: {
        businessSrc: 31,
      },
		subpackage: 'views/coupon',
	},
]

module.exports = customRoute