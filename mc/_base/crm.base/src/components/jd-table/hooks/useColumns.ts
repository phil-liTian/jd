import { computed, type ComputedRef } from 'vue';
import type { BasicTableProps } from '../types/table';

export function useColumns(propsRef: ComputedRef<BasicTableProps>) {
  const { columns } = propsRef.value;
  console.log('columns', columns);

  const getViewsColumns = computed(() => {
    return columns;
  });

  return {
    getViewsColumns,
  };
}
