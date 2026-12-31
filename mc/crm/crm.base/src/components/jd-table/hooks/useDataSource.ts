/*
 * @Author: phil
 * @Date: 2025-10-15 19:59:49
 */
import { ref, unref, type ComputedRef } from 'vue';
import type { BasicTableProps, FetchParams } from '../types/table';
import { isFunction } from '@utils/is';

export function useDataSource(propsRef: ComputedRef<BasicTableProps>, { getPaginationInfo, setPagination }) {
  const { api, beforeFetch, afterFetch, showPagination, immediate } = propsRef.value;
  const dataSourceRef = ref<any>([]);

  async function fetch(opt: FetchParams = {}) {
    if (!api || !isFunction(api)) return;

    const { pageSize, current } = unref(getPaginationInfo) || {};

    let pageParams: Recordable = {
      pageSize,
      pageIndex: current,
    };

    let params = Object.assign({}, showPagination ? pageParams : {}, {
      ...(opt.searchInfo ?? {}),
      ...(showPagination ? { pageIndex: opt.page || current } : {}),
    });

    if (beforeFetch && isFunction(beforeFetch)) {
      params = await beforeFetch(params);
    }
    

    let res = await api(params);

    setPagination({ total: res?.totalCount || 0 });


    if (res?.data?.totalCount) {
      setPagination({ total: res?.data?.totalCount });
    }

    if (afterFetch && isFunction(afterFetch)) {
      res = await afterFetch(res);
    }
    
    if ( res.data.data ) {
      dataSourceRef.value = res.data.data;
    } else {
      dataSourceRef.value = res.data;
    }
  }

  // 分页改变
  const handlePageChange = obj => {
    setPagination(obj);
    fetch();
  };

  const reload = opt => {
    return fetch(opt);
  };

  // 初始加载数据
  if (immediate) {
    fetch();
  }

  return {
    dataSourceRef,
    handlePageChange,
    fetch,
    reload,
  };
}
