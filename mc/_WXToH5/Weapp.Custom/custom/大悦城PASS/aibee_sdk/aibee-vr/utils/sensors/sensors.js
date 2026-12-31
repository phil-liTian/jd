import sensors from './sensorsdata.esm'
import H5Linker from './plugins/h5-linker/index.esm';
import config from '../config'

let inited = false;
const version = wx.getAccountInfoSync();
/**
 * 初始化埋点
 */
export const init = (gloablParams) => {
	sensors.setPara({
		name: 'sensors',
		server_url: config.sensor_domain,
		// 全埋点控制开关
		autoTrack: {},
		// 自定义渠道追踪参数，如source_channel: ["custom_param"]
		source_channel: [],
		// 是否允许控制台打印查看埋点数据(建议开启查看)
		show_log: true,
		// 是否允许修改 onShareAppMessage 里 return 的 path，用来增加(登录 ID，分享层级，当前的 path)，在 app onShow 中自动获取这些参数来查看具体分享来源、层级等
		allow_amend_share_path: true
	});
	sensors.registerApp(gloablParams || {
		product: 'GUIDE',
		platform_type: 'mobile-guide-wechat',
		env: version.miniProgram.envVersion !== 'production' ? 'test' : '',
		MOBILE_GUIDE_WECHAT__place_id: config.place_id
    });
    sensors.usePlugin(H5Linker);
	sensors.init();
	inited = true;
}
init()
/**
 * 埋点	
 * @param {string} key 
 * @param {object} args 
 */
export const track = (key, args) => {
	if (!inited) {
		init();
	}
	sensors.track(key, args)
}

export const sensorLogin = (userId) => sensors.login(userId)

export const addDistinctIdToUrl = (url, afterHash = true) => {
  console.log(url)
  const res = H5Linker.addDistinctIdToUrl(url, afterHash)
  console.log(res)
  return res
}