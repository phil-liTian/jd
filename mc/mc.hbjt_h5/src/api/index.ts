/*
 * @Author: phil
 * @Date: 2025-05-08 13:42:50
 */
import { MALLID } from '@/utils/const';
import { defHttp } from '@hbjt/http';

const search = location.search?.slice(1);
let mallId: string = '';
if (search) {
	search.split('&').forEach((item) => {
		const [key, value] = item.split('=');
		if (key === 'mallId') {
			mallId = value;
		}
	});
}

export const http = defHttp({
	requestOptions: {
		apiUrl: import.meta.env.VITE_APP_API_URL
	},
	injectData: {
		mallId: mallId || MALLID
	}
});

export const tlbsHttp = defHttp({
	requestOptions: {
		// https://apis.map.qq.com
		apiUrl: '/tlbs/',
		isReturnNativeResponse: true
	}
});

export const commHttp = defHttp({
	requestOptions: {
		apiUrl: '/',
		isReturnNativeResponse: true
	},
	injectData: {
		// MallId: mallId || MALLID
	}
});
