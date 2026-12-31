/*
 * @Author: phil
 * @Date: 2025-07-11 20:15:10
 */
import type { IMallInfo, IMallToDoItem, IUserInfo } from '@/types';
import { http } from './index';
import type { Result } from '@jd/http';

const requestGetBasic = (data: { MallID: number | string }) => {
	return http.post<
		Result<{
			CustomerServiceUrl: string;
			MallInfo: IMallInfo;
			MallToDoList: IMallToDoItem[];
			UserInfo: IUserInfo;
		}>
	>({
		url: '/pmsn/frame/get/basic',
		data
	});
};

export default {
	name: 'baseReq',
	requestGetBasic
};
