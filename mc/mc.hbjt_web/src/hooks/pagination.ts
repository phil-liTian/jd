import { ref, computed, watch } from 'vue';

export function usePagination ( getList: () => void, initialPageSize = 10) {
  const pageIndex = ref(1);
  const pageSize = ref(initialPageSize);
  const total = ref(0);

  const offset = computed(() => (pageIndex.value - 1) * pageSize.value);

  const setTotal = (newTotal: number) => {
    total.value = newTotal;
  };

  const setPageIndex = (newPageIndex: number) => {
    pageIndex.value = newPageIndex;
  };

  const setPageSize = (newPageSize: number) => {
    pageSize.value = newPageSize;
    pageIndex.value = 1;
  };

  watch([pageIndex, pageSize], () => {
    getList();
  });

  return {
    pageIndex,
    pageSize,
    total,
    offset,
    setTotal,
    setPageIndex,
    setPageSize,
  };
}
