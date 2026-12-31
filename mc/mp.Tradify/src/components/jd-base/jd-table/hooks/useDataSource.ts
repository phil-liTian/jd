import { extend, isFunction } from '@vue/shared';
import { onMounted, unref } from 'vue';

/*
 * @Author: phil
 * @Date: 2025-08-22 16:38:36
 */
export function useDataSource(propsRef) {
	const { api, transformDataSource, dataSourceRef, formElRef, paginationRef, beforeFetch } = propsRef.value;

	async function fetch(params: any = {}) {
		if (!api && !isFunction(api)) return;

		let data = extend({}, unref(formElRef).handleFormValue());
		// TODO: 支持用户主动注入data参数

		if (beforeFetch && isFunction(beforeFetch)) {
			data = beforeFetch(data);
		}

		if (params?.current) {
			paginationRef.value.current = params.current;
			paginationRef.value.pageSize = params.pageSize;
		}

		if (unref(paginationRef).current) {
			data.currentPage = unref(paginationRef).current;
			data.pageSize = unref(paginationRef).pageSize;
		}

		const res = (await api(data)) || {};
		if (res?.totalCount || res.totalCount === 0) {
			paginationRef.value.total = res.totalCount;
		}

		if (transformDataSource && isFunction(transformDataSource)) {
			res.result = transformDataSource(res?.result);
		}

		dataSourceRef.value = res.result || [];
	}

	onMounted(() => {
		fetch();
	});

	return {
		fetch
	};
}
