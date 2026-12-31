/*
 * @Author: phil
 * @Date: 2025-07-11 17:03:39
 */
import { defHttp } from '@jd/http';

export const http = defHttp({
	requestOptions: {
		// 配置接口地址
		apiUrl: '/api',
		// 接口前缀
		urlPrefix: '',
		loginUrl: import.meta.env.VITE_APP_LOGIN
	}
});
