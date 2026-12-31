/*
 * @Author: phil
 * @Date: 2025-12-23 17:15:41
 */
import { computed, ref } from 'vue';

export function usePagination() {
  const configInfo = ref<any>({});

  // const handleCurrentChange = current => {
  //   setPagination({ current });
  // };

  // const handleSizeChange = pageSize => {
  //   setPagination({ pageSize });
  // };

  const getPaginationInfo = computed(() => {
    return {
      pageSize: 10,
      current: 1,
      background: true,
      layout: 'total, sizes, prev, pager, next, jumper',
      pageSizes: [10, 20, 30, 40],
      total: 0,
      // onCurrentChange: handleCurrentChange,
      // onSizeChange: handleSizeChange,
      ...configInfo.value,
    };
  });

  const setPagination = info => {
    configInfo.value = {
      ...configInfo.value,
      ...info,
    };
  };

  return { getPaginationInfo, setPagination };
}
