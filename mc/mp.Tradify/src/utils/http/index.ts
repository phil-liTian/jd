import type { AxiosInstance, AxiosResponse, InternalAxiosRequestConfig } from 'axios';
import { JDAxios } from './Axios.ts';
import { useGo } from '@h/web/usePage.ts';
import { router } from '@r/index.ts';
import type { AxiosTransform, CreateAxiosOptions } from './axiosTransform.ts';
import type { RequestOptions, Result } from './axios.types.ts';
import { RequestEnum, ResultEnum } from './axios.types.ts';
import { formatRequestDate, isString, joinTimeStamp, setObjToUrlParams, deepMerge } from './utils.ts';
import { message } from 'ant-design-vue';

const { go } = useGo(router);

// @ts-ignore
function clearAllCookie() {
	// 获取所有cookie并分割成数组
	const cookies = document.cookie.split(';');

	// 遍历所有cookie并删除
	for (let i = 0; i < cookies.length; i++) {
		const cookie = cookies[i];
		const eqPos = cookie.indexOf('=');
		// 获取cookie名称（处理可能的空格）
		const name = eqPos > -1 ? cookie.substr(0, eqPos).trim() : cookie.trim();
		// 删除cookie
		document.cookie = name + '=; expires=Thu, 01 Jan 1970 00:00:00 UTC; path=/;';
	}
}

const transform: AxiosTransform = {
	/**
	 * 处理请求的配置信息
	 */
	beforeRequestHook(config, options) {
		const { joinPrefix, apiUrl, urlPrefix, joinTime, formatDate, joinParamsToUrl } = options;

		// 添加前缀
		if (joinPrefix) {
			config.url = `${urlPrefix}${config.url}`;
		}

		// 作用与axios里面的baseURL相同
		if (apiUrl && isString(apiUrl)) {
			config.url = `${apiUrl}${config.url}`;
		}

		const params = config.params || {};
		const data = config.data || false;
		data && formatDate && !isString(data) && formatRequestDate(data);
		if (config.method?.toUpperCase() === RequestEnum.GET) {
			if (isString(params)) {
				// 兼容restful
				config.url = `${config.url}${params}${joinTimeStamp(joinTime, true)}`;
				config.params = undefined;
			} else {
				// 是对象
				config.params = Object.assign({}, params, joinTimeStamp(joinTime, false));
			}
		} else {
			// 非GET
			if (isString(params)) {
				config.url = `${config.url}${params}`;
				config.params = undefined;
			} else {
				// data 有值 或者 是FormData的实例
				if (config.data && (Reflect.ownKeys(config.data)?.length || config.data instanceof FormData)) {
					config.data = data;
					config.params = params;
				} else {
					// 非get请求 如果没有传data 则将params视为data
					config.data = config.params;
					config.params = undefined;
				}

				if (joinParamsToUrl) {
					config.url = setObjToUrlParams(config.url!, config.data);
				}
			}
		}
		return config;
	},

	/**
	 * 处理响应数据 如果不是预期的格式 直接抛出异常
	 */
	transformResponseHook(res: AxiosResponse<Result<any>>, options: RequestOptions) {
		const { isReturnNativeResponse, isTransformResponse } = options;
		// 返回原生的数据类型
		if (isReturnNativeResponse) {
			return res;
		}

		// 不进行任何额外处理 直接返回data
		if (!isTransformResponse) {
			return res.data;
		}

		// 出错时返回
		const data = res.data as any;

		if (!data) {
			throw '网络请求出错';
		}
		// 这里 m，e，d为 后台统一的字段，需要在 types.ts内修改为项目自己的接口返回格式

		const { m, e, d } = data;

		const successFlag = m === ResultEnum.SUCCESS;
		// 请求成功
		if (successFlag) {
			if (d?.bizCode === 2) {
				throw new Error(d?.msg);
			}
			return d.data;
		}

		// 获取实名信息接口 查询返回一个error，没有code。特殊处理下
		if (!data.code && data?.error === 'NotLogin') {
			const lh = location.href;

			if (lh.indexOf('/login') == -1 && lh.indexOf('returnUrl') == -1) {
				// Cookies.remove('thor');
				// Cookies.remove('flash');

				go({ path: `/login`, query: { returnUrl: lh, noAuth: 1 } });
			}

			return;
		}

		// 401 登录过期
		if (data.code !== 200 && data.code !== '401') {
			message.error(data.msg);
			return Promise.reject();
		}

		return data.data;

		// 对请求失败的处理

		// 处理错误信息
		// if (options.errorMessageMode === 'modal') {
		// 	createErrorModal({ title: t('api.timeoutMessage'), content: timeoutMsg });
		// } else if (options.errorMessageMode === 'message') {
		// 	createMessage.error(timeoutMsg);
		// }

		throw new Error(e);
	},

	// 请求拦截器 处理token
	requestInterceptors(config: InternalAxiosRequestConfig, options: any) {
		const token = '';
		if (token && options.requestOptions.withToken) {
			config.headers.Authorization = options.authenticationScheme ? `${options.authenticationScheme}${token}` : token;
		}

		if (options?.injectData) {
			if (config.method === 'get') {
				config.params = Object.assign(config.params || {}, options.injectData);
			} else {
				config.data = Object.assign(config.data || {}, options.injectData);
			}
		}
		return config;
	},

	// 响应拦截器
	responseInterceptors(res: AxiosResponse) {
		const code = res?.data?.code;
		if (code === '401') {
			// Cookies.remove('thor');
			// Cookies.remove('flash');
			// clearAllCookie();
			go({ path: '/login', query: { noAuth: 1 } });
		}

		// 未实名 可以访问订单列表 展示实名中状态
		if (code === 5000 && res?.config?.url !== '/pmsOrder/queryOrderListByUserPin') {
			go({ path: '/auth', query: { noAuth: 1 } });
		}

		return res;
	},

	// 响应拦截器异常处理
	// 上报异常请求 可用于错误排查
	responseInterceptorsCatch: (instance: AxiosInstance, error: any) => {
		console.log('instance', instance);

		// const {
		// 	config: { requestOptions }
		// } = error;
		// const { response, code, message, config } = error || {};
		// const errorMessageMode = requestOptions?.errorMessageMode || 'none';
		// const msg: string = '';

		// 校验状态
		// checkStatus(response?.status, msg, errorMessageMode);

		// 针对GET请求 增加自动重试机制
		// const

		return Promise.reject(error);
	}
};

const createAxios = (opt?: Partial<CreateAxiosOptions>) => {
	return new JDAxios(
		deepMerge(
			{
				timeout: 60 * 1000,
				transform,
				authenticationScheme: 'Bearer',
				injectData: {
					// userPin: 'liuxin_user'
				},
				requestOptions: {
					joinTime: true,
					joinPrefix: true,
					isReturnNativeResponse: false,
					isTransformResponse: true,
					withToken: true,
					// 错误提示是否使用弹窗 用于处理一些比较重要的错误提示
					errorMessageMode: 'message',
					// 用于拼接地址
					urlPrefix: '',
					// 格式化参数提交时间
					formatDate: true,
					// post请求时是否将params添加到url中
					joinParamsToUrl: false,
					// 接口地址
					apiUrl: ''
				}
			},
			opt || {}
		)
	);
};

export const defHttp = createAxios({
	baseURL: import.meta.env.VITE_APP_BASE_URL
});
