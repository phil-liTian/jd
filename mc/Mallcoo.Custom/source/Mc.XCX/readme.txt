上线配置流程
1.微信公众平台小程序后台申请开通小程序
	服务器域名配置
	业务域名，并下载对应的txt校验文件放置于对应域名网站的根目录
2.到对应商场的配置管理目录配置小程序的AppID信息
	http://custom.mp-t.mallcoo.cn/MallExtentionConfig/Edit
	选择对应商场
	名称 MiniProgram_AppInfo
	值   appid#appsecret
3.开放平台参数配置
	先至开放平台后台配置对应商场的 appid等信息
	http://open.mp-t.mallcoo.cn/App/Index
	至商场配置管理后台配置开放平台参数
	http://custom.mp-t.mallcoo.cn/MallExtentionConfig/Edit
	选择对应商场
	名称 MiniProgram_OpenAPI_OAuth
	值   appid#publicKey#privateKey
4.小程序首页轮播图及ICON研发配置，关键字配置
	a.轮播图组件，ICON管理组件，关键字组件 是否存在不存在则创建 http://custom.mp-t.mallcoo.cn/home/list
	b.对应商场添加轮播组件、ICON管理组件、关键字组件 http://custom.mp-t.mallcoo.cn/Home/Grant?mallID=10008
		配置组件的子功能点(编码区分大小写)
		轮播组件：静安大悦城首页 编码JADYCXCXSY
		ICON组件：静安大悦城首页图标 编码 jaxcxsytb
		关键字组件
			全部     	0
			商户 		1
			礼品 		2
			团购 		3
			官方发布 	4

5.商场轮播图及ICON配置
	可由以下链接打开配置
	http://custom.mp-t.mallcoo.cn/Home/CustomList?mallID=10008&groupid=6
6.支付配置
	微信公众平台小程序后台申请开通