/*
 * @Author: phil
 * @Date: 2025-11-05 14:12:41
 */
export const sensors = window['sensorsDataAnalytic201505'];

sensors.use('PageLeave', {
	custom_props: {
		prop1: 'value1'
	},
	heartbeat_interval_time: 5,
	max_duration: 5 * 24 * 60 * 60,
	isCollectUrl: function () {
		// url 为要采集页面浏览时长的页面地址。
		return true; // 采集
	}
});

sensors.init({
	server_url:
		import.meta.env.VITE_APP_BASE_URL + 'api/track/third/party/sensorsdata',
	is_track_single_page: true, // 单页面配置，默认开启，若页面中有锚点设计，需要将该配置删除，否则触发锚点会多触发 $pageview 事件
	use_client_time: true,
	send_type: 'beacon',
	heatmap: {
		// 是否开启点击图，default 表示开启，自动采集 $WebClick 事件，可以设置 'not_collect' 表示关闭。
		clickmap: 'default',
		// 是否开启触达图，not_collect 表示关闭，不会自动采集 $WebStay 事件，可以设置 'default' 表示开启。
		scroll_notice_map: 'not_collect',
		collect_tags: {
			li: true,
			div: true,
			span: true
		}
	},
	// 是否开启调试模式，显示日志
	show_log: true
});
// 注册公共属性，设置项目ID，应用名称
const mall_id = location?.search?.match(/mallId=(\d+)/)?.[1];
let uid = location?.search?.match(/uid=(\d+)/)?.[1];
if (uid) {
	localStorage.setItem('uid', uid);
}
console.log('location', location);

const reg = /anonymousId=([^&]+)/;
const matchResult = reg.exec(location?.search);

const anonymousId = matchResult ? matchResult[1] : '';
console.log('anonymousId', anonymousId);
if ( anonymousId ) {
	sensors.identify(anonymousId)
}

setTimeout(() => {
	sensors.registerPage({
		mall_id: mall_id || '50004',
		app_name: 'HBJT_H5'
	});
	sensors.quick('autoTrack');
	// 添加用户的唯一标识
	if (!uid) {
		uid = localStorage.getItem('uid') || '';
	}
	sensors.login(uid);
}, 0);
