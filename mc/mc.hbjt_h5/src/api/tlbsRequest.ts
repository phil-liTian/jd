/*
 * @Author: phil
 * @Date: 2025-05-12 17:33:09
 */
// 处理腾讯相关接口
import { tlbsHttp } from './index';
import { tlbsKey } from '@u/const';

// 获取腾讯地图提供的天气
const requestGetTlbsWeather = () => {
	return tlbsHttp.get({
		url: 'ws/weather/v1/',
		params: {
			key: tlbsKey,
			adcode: '130681',
			sig: 'lXkHH3GypZxdnXcafCgDiKfykzP6iQhY'
		}
	});
};

// 获取腾讯地图提供的路线规划信息
const requestGetTlbsRoute = () => {
	return tlbsHttp.get({
		url: 'ws/direction/v1/driving/',
		params: {
			key: tlbsKey,
			from: '39.915285,116.403857',
			to: '39.915285,116.803857',
			waypoints: '39.111,116.112;39.112,116.113',
			output: 'json',
			callback: 'cb'
		}
	});
};

const suggestion = (keyword) => {
	return tlbsHttp.get({
		url: 'ws/place/v1/suggestion/',
		params: {
			key: tlbsKey,
			keyword
		}
	});
};
export default {
	name: 'tlbsRequest',
	requestGetTlbsRoute,
	requestGetTlbsWeather,
	suggestion
};
