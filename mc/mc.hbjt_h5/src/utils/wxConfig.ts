/*
 * @Author: phil
 * @Date: 2025-06-27 10:41:26
 */
import commHttp from '@a/commRequest';

// @ts-ignore
const wx = window.wx;
export const setWxConfig = async () => {
	console.log('location', location);
	const { href } = location;
	const wxConfig = {
		MallId: '10008',
		SigUrl: href
	};
	// 'https://m-t.mallcoo.cn/a/hbci/routerPlanner'
	// 'https://m-t.mallcoo.cn/a/hbci/routerPlanner'

	// 这里可以添加微信配置的逻辑
	const res = await commHttp.requestGetWxConfig(wxConfig);
	console.log('res', res);
	if (res?.data?.d && res?.data?.m === 1) {
		const { appid, signature, noncestr: nonceStr, timestamp } = res.data.d;

		wx.config({
			debug: false, // 开启调试模式,调用的所有api的返回值会在客户端alert出来，若要查看传入的参数，可以在pc端打开，参数信息会通过log打出，仅在pc端时才会打印
			appId: appid, // 必填，公众号的唯一标识
			timestamp, // 必填，生成签名的时间戳
			nonceStr, // 必填，生成签名的随机串
			signature, // 必填，签名
			jsApiList: [], // 必填，需要使用的JS接口列表
			openTagList: ['wx-open-launch-app'] // 可选，需要使用的开放标签列表，例如['wx-open-launch-app']
		});
	}
};
