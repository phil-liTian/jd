/**
 * 基于fetch的请求封装
 * 支持请求/响应拦截器和流式返回
 */

// 请求配置接口
export interface RequestConfig extends RequestInit {
	url: string;
	params?: Record<string, any>;
	data?: any;
	timeout?: number;
}

// 拦截器接口
export interface Interceptor {
	request: {
		use: (
			onFulfilled: (
				config: RequestConfig
			) => RequestConfig | Promise<RequestConfig>,
			onRejected?: (error: any) => any
		) => number;
		eject: (id: number) => void;
	};
	response: {
		use: (
			onFulfilled: (response: Response) => Response | Promise<Response>,
			onRejected?: (error: any) => any
		) => number;
		eject: (id: number) => void;
	};
}

// 流式处理回调接口
export interface StreamHandler<T = any> {
	onMessage?: (data: T | any) => void;
	onError?: (error: any) => void;
	onComplete?: () => void;
	decoder?: (chunk: Uint8Array) => T | T[] | string;
}

class HttpClient {
	private baseURL: string = '';
	private defaultConfig: Partial<RequestConfig> = {
		headers: {
			'Content-Type': 'application/json'
		},
		credentials: 'same-origin',
		mode: 'cors'
	};

	// 拦截器实现
	public interceptors: Interceptor;
	private requestInterceptors: Array<{
		fulfilled: (
			config: RequestConfig
		) => RequestConfig | Promise<RequestConfig>;
		rejected?: (error: any) => any;
	}> = [];
	private responseInterceptors: Array<{
		fulfilled: (response: Response) => Response | Promise<Response>;
		rejected?: (error: any) => any;
	}> = [];

	constructor(baseURL: string = '', config: Partial<RequestConfig> = {}) {
		this.baseURL = baseURL;
		this.defaultConfig = { ...this.defaultConfig, ...config };

		// 初始化拦截器
		this.interceptors = {
			request: {
				use: (onFulfilled, onRejected) => {
					const id = this.requestInterceptors.length;
					this.requestInterceptors.push({
						fulfilled: onFulfilled,
						rejected: onRejected
					});
					return id;
				},
				eject: (id) => {
					if (id >= 0 && id < this.requestInterceptors.length) {
						this.requestInterceptors[id] = { fulfilled: (config) => config };
					}
				}
			},
			response: {
				use: (onFulfilled, onRejected) => {
					const id = this.responseInterceptors.length;
					this.responseInterceptors.push({
						fulfilled: onFulfilled,
						rejected: onRejected
					});
					return id;
				},
				eject: (id) => {
					if (id >= 0 && id < this.responseInterceptors.length) {
						this.responseInterceptors[id] = {
							fulfilled: (response) => response
						};
					}
				}
			}
		};
	}

	/**
	 * 处理请求URL和参数
	 */
	private processURL(config: RequestConfig): string {
		const { url, params } = config;
		let fullURL = this.baseURL ? `${this.baseURL}${url}` : url;

		// 处理URL参数
		if (params) {
			const queryString = Object.entries(params)
				.filter(([, value]) => value !== undefined && value !== null)
				.map(
					([key, value]) =>
						`${encodeURIComponent(key)}=${encodeURIComponent(value)}`
				)
				.join('&');

			if (queryString) {
				fullURL += (fullURL.includes('?') ? '&' : '?') + queryString;
			}
		}

		return fullURL;
	}

	/**
	 * 处理请求体
	 */
	private processBody(config: RequestConfig): RequestConfig {
		const { data, headers = {} } = config;
		const contentType =
			(headers as Record<string, string>)['Content-Type'] || '';

		if (data === undefined || data === null) {
			return config;
		}

		// 如果是FormData、Blob或URLSearchParams，直接使用
		if (
			data instanceof FormData ||
			data instanceof Blob ||
			data instanceof URLSearchParams ||
			typeof data === 'string'
		) {
			return config;
		}

		// 处理JSON数据
		if (contentType.includes('application/json') || !contentType) {
			return {
				...config,
				body: JSON.stringify(data),
				headers: {
					...headers,
					'Content-Type': 'application/json'
				}
			};
		}

		// 处理表单数据
		if (contentType.includes('application/x-www-form-urlencoded')) {
			const formData = new URLSearchParams();
			Object.entries(data).forEach(([key, value]) => {
				formData.append(key, String(value));
			});
			return { ...config, body: formData };
		}

		return { ...config, body: data };
	}

	/**
	 * 应用请求拦截器
	 */
	private async applyRequestInterceptors(
		config: RequestConfig
	): Promise<RequestConfig> {
		// let currentConfig = { ...config };
		const mallId = new URLSearchParams(window.location?.search)?.get('mallId');
		config.data = config.data
			? { mallId: mallId, appCode: 0, ...config.data }
			: { mallId: mallId, appCode: 0 };
		let currentConfig = { ...config };

		for (const interceptor of this.requestInterceptors) {
			try {
				currentConfig = await interceptor.fulfilled(currentConfig);
			} catch (error) {
				if (interceptor.rejected) {
					currentConfig = await interceptor.rejected(error);
				} else {
					throw error;
				}
			}
		}

		return currentConfig;
	}

	/**
	 * 应用响应拦截器
	 */
	private async applyResponseInterceptors(
		response: Response
	): Promise<Response> {
		let currentResponse = response;

		for (const interceptor of this.responseInterceptors) {
			try {
				currentResponse = await interceptor.fulfilled(currentResponse);
			} catch (error) {
				if (interceptor.rejected) {
					currentResponse = await interceptor.rejected(error);
				} else {
					throw error;
				}
			}
		}

		return currentResponse;
	}

	/**
	 * 处理超时
	 */
	private applyTimeout(
		promise: Promise<Response>,
		timeout?: number
	): Promise<Response> {
		if (!timeout) return promise;

		return Promise.race([
			promise,
			new Promise<Response>((_, reject) => {
				setTimeout(
					() => reject(new Error(`Request timeout after ${timeout}ms`)),
					timeout
				);
			})
		]);
	}

	/**
	 * 发送请求
	 */
	public async request<T = any>(config: RequestConfig): Promise<T> {
		try {
			// 合并默认配置
			const mergedConfig = { ...this.defaultConfig, ...config };

			// 应用请求拦截器
			const processedConfig = await this.applyRequestInterceptors(mergedConfig);

			// 处理URL和请求体
			const url = this.processURL(processedConfig);
			const finalConfig = this.processBody(processedConfig);

			// 移除自定义属性，保留fetch原生属性
			const { timeout, ...fetchConfig } = finalConfig;

			// 发送请求并处理超时
			let response = await this.applyTimeout(fetch(url, fetchConfig), timeout);

			// 应用响应拦截器
			response = await this.applyResponseInterceptors(response);

			// 检查响应状态
			if (!response.ok) {
				throw new Error(`Request failed with status ${response.status}`);
			}

			// 解析响应数据
			const contentType = response.headers.get('Content-Type') || '';
			if (contentType.includes('application/json')) {
				return await response.json();
			} else {
				// 直接将文本响应断言为 T 类型
				return (await response.text()) as any as T;
			}
		} catch (error) {
			console.log('err', error);
			return error as any;
			// throw error;
		}
	}

	/**
	 * 处理流式响应
	 */
	public async stream<T = any>(
		config: RequestConfig,
		handler: StreamHandler<T>
	): Promise<void> {
		try {
			// 合并默认配置
			const mergedConfig = { ...this.defaultConfig, ...config };

			// 应用请求拦截器
			const processedConfig = await this.applyRequestInterceptors(mergedConfig);

			// 处理URL和请求体
			const url = this.processURL(processedConfig);
			const finalConfig = this.processBody(processedConfig);

			// 移除自定义属性，保留fetch原生属性
			const { ...fetchConfig } = finalConfig;

			// 发送请求
			const response = await fetch(url, fetchConfig);

			// 应用响应拦截器
			const interceptedResponse = await this.applyResponseInterceptors(
				response
			);

			// 检查响应状态
			if (!interceptedResponse.ok) {
				throw new Error(
					`Stream request failed with status ${interceptedResponse.status}`
				);
			}

			// 获取响应体的可读流
			const reader = interceptedResponse.body?.getReader();
			if (!reader) {
				throw new Error('ReadableStream not supported');
			}

			// 处理流式数据
			const decoder = handler.decoder || this.defaultDecoder;

			try {
				while (true) {
					const { done, value } = await reader.read();

					if (done) {
						handler.onComplete?.();
						break;
					}

					if (value) {
						try {
							const decodedData = decoder(value);

							// 处理解码器返回的单个数据或数组
							if (Array.isArray(decodedData)) {
								decodedData.forEach((item) => handler.onMessage?.(item));
							} else {
								handler.onMessage?.(decodedData);
							}
						} catch (error) {
							handler.onError?.(error);
						}
					}
				}
			} catch (error) {
				handler.onError?.(error);
				reader.cancel();
			}
		} catch (error) {
			handler.onError?.(error);
		}
	}

	/**
	 * 默认解码器 - 将Uint8Array转换为字符串
	 */
	private defaultDecoder<T>(chunk: Uint8Array): T {
		const decoder = new TextDecoder();
		return decoder.decode(chunk) as unknown as T;
	}

	/**
	 * HTTP方法简写
	 */
	public get<T = any>(
		url: string,
		config: Omit<RequestConfig, 'url' | 'method'> = {}
	): Promise<T> {
		return this.request<T>({ ...config, url, method: 'GET' });
	}

	public post<T = any>(
		url: string,
		data?: any,
		config: Omit<RequestConfig, 'url' | 'method' | 'data'> = {}
	): Promise<T> {
		return this.request<T>({ ...config, url, method: 'POST', data });
	}

	public put<T = any>(
		url: string,
		data?: any,
		config: Omit<RequestConfig, 'url' | 'method' | 'data'> = {}
	): Promise<T> {
		return this.request<T>({ ...config, url, method: 'PUT', data });
	}

	public delete<T = any>(
		url: string,
		config: Omit<RequestConfig, 'url' | 'method'> = {}
	): Promise<T> {
		return this.request<T>({ ...config, url, method: 'DELETE' });
	}

	/**
	 * 流式请求简写
	 */
	public getStream<T = any>(
		url: string,
		handler: StreamHandler<T>,
		config: Omit<RequestConfig, 'url' | 'method'> = {}
	): Promise<void> {
		return this.stream<T>({ ...config, url, method: 'GET' }, handler);
	}

	public postStream<T = any>(
		url: string,
		data: any,
		handler: StreamHandler<T>,
		config: Omit<RequestConfig, 'url' | 'method' | 'data'> = {}
	): Promise<void> {
		return this.stream<T>({ ...config, url, method: 'POST', data }, handler);
	}
}

// 创建默认实例
const http = new HttpClient();

// 导出默认实例和类，允许创建多个实例
export { HttpClient };
export default http;
