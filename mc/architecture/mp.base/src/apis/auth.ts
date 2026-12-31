/*
 * @Author: phil
 * @Date: 2025-07-11 16:59:53
 */
import { http } from './index';
// import { formatRoles } from '@u/permission';

const requestGetMenu = (data) => {
	return http.post({
		url: '/pmsn/frame/get/menu2',
		data
	});
};

const requestGetUserInfo = (data) => {
	// 调用统一封装的 http.post 方法，向后端发送 POST 请求
	return http.post({
		url: '/pmsn/account/get/curr', // 指定获取当前用户信息的接口地址
		data // 将外部传入的 data 作为请求体一并提交
	});
};

const requestGetTodoList = (data) => {
	return http.post({
		url: '/pms/basic/getToDoList',
		data
	});
};

const requestGetPermission = async () => {
	const permissions = await http.post({
		url: '/pmsn/frame/user/get/permission',
		data: {}
	});

	// formatRoles(permissions);

	return permissions;
};

const requestGetBasic = (data) => {
	return http.post({
		url: '/auth/Frame/Basic/GetBasic',
		data
	});
};

export default {
	name: 'AuthReq',
	requestGetMenu,
	requestGetUserInfo,
	requestGetTodoList,
	requestGetPermission,
	requestGetBasic
};
