/*
 * @Author: phil
 * @Date: 2025-06-27 10:53:51
 */

import { getWxConfig } from './config/routePlan';
import { commHttp } from '.';

// 获取微信公众号配置
export const requestGetWxConfig = (params) => {
	return commHttp[getWxConfig.method]({
		url: getWxConfig.url,
		params
	});
};

export default {
	name: 'commRequest',
	requestGetWxConfig
};
