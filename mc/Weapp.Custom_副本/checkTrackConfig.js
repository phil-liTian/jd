/**
 * 校验埋点配置工具
 * 当前阶段是对项目中的route.js文件中业务来源规则进行校验
 * 未来可以扩展：页面埋点、动作埋点校验
 */

const fs = require('fs-extra')
const path = require('path')
const evn_local = fs.readJsonSync('.env.local')
const customRoot = evn_local.MALL
const routeConfig = require(path.join(__dirname, './custom', customRoot, 'config/route.js'))

// 模板字符串标签函数(固定前缀)
function tplPrefix (strings, ...values) {
	return `埋点异常重要提示(必须处理)：${strings[0]}` + values.map((item, index) => {
		return `${item}${strings[index + 1]}`
	}).join('')
}

// 校验函数
function check () {
	if (!Array.isArray(routeConfig)) {
		throw Error(tplPrefix`请导出JSON数组格式的路由配置信息！`)
	}

	routeConfig.forEach((route, rIndex) => {
		if (Object.prototype.toString.call(route) !== '[object Object]') {
			throw Error(tplPrefix`路由配置信息中第${rIndex + 1}个配置项应该为一个JSON格式数据！`)
		}
		if (typeof (route.meta && route.meta.businessSrc) !== 'number') {
			throw Error(tplPrefix`路由配置信息中第${rIndex + 1}个配置项下缺少业务来源属性配置，格式如下：
				meta: {
					businessSrc: 3（number格式数据，具体值请参考https://joyspace.jd.com/sheets/s7G9lRtXXy2el0GGxOtW，或者咨询BI产品(@李石红)、前端开发(@赵长永)）
				}`)
		}
	})

	console.log('恭喜：埋点配置校验通过~~')
}

// 这里开始执行
check()