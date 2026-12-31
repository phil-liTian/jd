/*
 * @Author: phil
 * @Date: 2025-05-16 10:43:27
 */
import { type Router, useRouter } from 'vue-router';

export enum GoType {
	'replace' = 'replace',
	'after' = 'after'
}

export const useGo = (_router?: Router) => {
	const { push, replace } = _router || useRouter();
	function go(opt?: any): void;
	function go(opt: any, isReplace: boolean): void;
	function go(opt: any, goType: GoType): void;
	function go(opt: any, isReplaceOrGoType: boolean | GoType = false) {
		if (isReplaceOrGoType === GoType.replace) {
			replace(opt);
		} else {
			push(opt);
		}
	}

	return { go };
};

export const useRoute = () => {
	const router = useRouter();
	const { currentRoute } = router;

	function getRouteName() {
		return currentRoute.value.name;
	}

	function getRouteQuery() {
		return currentRoute.value.query;
	}

	function getRouteParams() {
		return currentRoute.value.params;
	}

	return { getRouteName, getRouteQuery, getRouteParams };
};
