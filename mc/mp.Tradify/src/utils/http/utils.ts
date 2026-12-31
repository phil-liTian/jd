import { mergeWith, unionWith, intersectionWith, isEqual } from 'lodash-es';
import { isObject, isArray } from '@vue/shared';

const toString = Object.prototype.toString;
const DATE_TIME_FORMAT = 'YYYY-MM-DD HH:mm:ss';

export const isFunction = (value: any): value is Function => typeof value === 'function';

export const isString = (value: any): value is string => typeof value === 'string';

export const joinTimeStamp = (join: boolean, restful: boolean): string | object => {
	// 兼容参数设置不需要时间戳
	if (!join) {
		return restful ? '' : {};
	}

	const now = new Date().getTime();
	if (restful) {
		return `?_t=${now}`;
	}

	// join && !restful
	return { _t: now };
};

export const formatRequestDate = (params) => {
	if (toString.call(params) !== '[object Object]') {
		return;
	}

	for (const key in params) {
		const format = params[key]?.format ?? null;
		if (format && typeof format === 'function') {
			params[key] = params[key].format(DATE_TIME_FORMAT);
		}

		if (isString(key)) {
			const value = params[key];
			if (value) {
				try {
					params[key] = isString(value) ? value.trim() : value;
				} catch (err) {
					throw new Error(err as any);
				}
			}
		}
	}
};

/**
 *
 * @param baseUrl
 * @param obj
 * @returns
 * eg:
 *   setObjToUrlParams('www.baidu.com', { a: 1, b: 2 })
 *   www.baidu.com?a=1&b=2
 */
export const setObjToUrlParams = (baseUrl: string, obj: any): string => {
	let parameters = '';
	// 处理参数
	for (const key in obj) {
		parameters += `${key}=${obj[key]}&`;
	}
	parameters = parameters.replace(/&$/, '');

	return /\?$/.test(baseUrl) ? `${baseUrl}${parameters}` : baseUrl.replace(/\/?$/, '?') + parameters;
};

export function deepMerge<T extends object | null | undefined, U extends object | null | undefined>(
	source: T,
	target: U,
	mergeArrays: 'union' | 'intersection' | 'concat' | 'replace' = 'replace'
): T & U {
	if (!target) {
		return source as T & U;
	}
	if (!source) {
		return target as T & U;
	}
	return mergeWith({}, source, target, (sourceValue, targetValue) => {
		if (isArray(targetValue) && isArray(sourceValue)) {
			switch (mergeArrays) {
				case 'union':
					return unionWith(sourceValue, targetValue, isEqual);
				case 'intersection':
					return intersectionWith(sourceValue, targetValue, isEqual);
				case 'concat':
					return sourceValue.concat(targetValue);
				case 'replace':
					return targetValue;
				default:
					throw new Error(`Unknown merge array strategy: ${mergeArrays as string}`);
			}
		}
		if (isObject(targetValue) && isObject(sourceValue)) {
			return deepMerge(sourceValue, targetValue, mergeArrays);
		}
		return undefined;
	});
}
