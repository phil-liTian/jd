import { computed, unref } from 'vue';

export function useTableForm(propsRef, fetch) {
  const getFormProps = computed(() => {
    const { formConfig } = unref(propsRef);

    return {
      compact: true,
      ...formConfig,
    };
  });

  const handleSearchInfoChange = (info: Recordable) => {
    fetch({ searchInfo: info, page: 1 });
  };

  return {
    getFormProps,
    handleSearchInfoChange,
  };
}
