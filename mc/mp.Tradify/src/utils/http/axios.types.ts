/*
 * @Author: phil
 * @Date: 2025-06-06 16:59:24
 */
export interface Result<T = any> {
	// result: T;
	// code: number;
	// type: 'warning' | 'success' | 'error';
	// message: string;
	m: number;
	d: T;
	e: string;
	data: any;
}

export interface RequestOptions {
	formatDate?: boolean;
	joinTime: boolean;
	isReturnNativeResponse?: boolean; // 是否是要返回原生的响应数据
	isTransformResponse?: boolean;
	withToken?: boolean; // 请求头是否携带token
	errorMessageMode?: 'modal' | 'message';
	joinPrefix?: boolean;
	urlPrefix?: string;
	apiUrl?: string;
	joinParamsToUrl: boolean;
	injectData?: any;
}

export interface UploadFileParams {
	name?: string;
	file: File | Blob;
	fileName?: string;
	data?: any;
	[key: string]: any;
}

export enum RequestEnum {
	GET = 'GET',
	POST = 'POST',
	DELETE = 'DELETE',
	PUT = 'PUT'
}

export enum ResultEnum {
	SUCCESS = 1,
	ERROR = 0,
	TIMEOUT = 401,
	TYPE = 'success'
}
