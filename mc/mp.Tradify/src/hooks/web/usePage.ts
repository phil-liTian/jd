/*
 * @Date: 2024-02-22 14:54:18
 * @LastEditors: Please set LastEditors
 */
import { type Router, useRouter } from 'vue-router';

export enum GoType {
	'replace',
	'after'
}

export interface IRouter {
	fullPath: string;
	href: string;
	name: string;
	meta: object;
	params: object;
	query: object;
}

export const useGo = (_router?: Router) => {
	const { push, replace } = _router || useRouter();
	function go(opt?: any): void;
	function go(opt: any, isReplace: boolean): void;
	function go(opt: any, isReplace: boolean, goType: GoType): void;
	function go(opt: any = '/login', isReplace = false) {
		isReplace ? replace(opt) : push(opt);
	}

	return { go };
};

// 刷新
export const useRedo = (_router?: Router) => {
	const { replace, currentRoute } = _router || useRouter();
	const { params, fullPath } = currentRoute.value;

	function redo() {
		return new Promise((resolve) => {
			params['_redirect_type'] = 'path';
			params.path = fullPath;

			replace({ params }).then(() => resolve(true));
		});
	}

	return redo;
};

// 获取route的参数
export const useRoute = (_router?: Router) => {
	const getRoute = () => {
		const { currentRoute } = _router || useRouter();

		return { ...currentRoute?.value } as unknown as IRouter;
	};

	return { getRoute };
};
