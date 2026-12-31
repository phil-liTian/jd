import { getCurrentInstance, ref } from 'vue';

export function useModal() {
  const modal = ref<any>(null);
  function register(methods) {
    if (!getCurrentInstance()) {
      throw new Error('当前Modal组件不存在');
    }

    modal.value = methods;
  }

  const methods = {
    handleCancel() {
      modal.value.handleCancel();
    },
  };

  return [register, methods];
}
