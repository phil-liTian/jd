/*
 * @Author: phil
 * @Date: 2025-08-15 15:33:52
 */
import { defHttp } from '@u/http/index.ts';

const requestGetRealPersonData = (data) => {
	return defHttp.get({
		method: 'get',
		url: '/pmsOrder/getRealNameByPin',
		params: data
	});
};

const requestPostLogout = () => {
	return defHttp.post({
		method: 'post',
		url: '/pmsOrder/logout'
	});
};

export default {
	name: 'authReq',
	requestGetRealPersonData,
	requestPostLogout
};
