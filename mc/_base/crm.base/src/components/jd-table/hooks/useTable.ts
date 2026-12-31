/*
 * @Author: phil
 * @Date: 2025-12-24 11:52:53
 */
import { ref, unref } from 'vue';

export function useTable() {
  const tableRef = ref();
  function register(instance) {
    tableRef.value = instance;
  }

  function getTableInstance() {
    const table = unref(tableRef);
    if (!table) {
      console.error('table组件示例不存在, 请检查');
    }

    return table;
  }

  const methods = {
    reload: async (opt = {}) => {
      return await getTableInstance().reload(opt);
    },

    getDataSource: async () => {
      return await getTableInstance().dataSourceRef;
    },
  };

  return [register, methods];
}
