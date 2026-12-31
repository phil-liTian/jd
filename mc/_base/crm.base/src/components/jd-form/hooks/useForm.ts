/*
 * @Author: phil
 * @Date: 2025-12-24 14:46:49
 */

import { ref, unref } from 'vue';

export function useForm() {
  const formRef = ref();
  function register(instance) {
    formRef.value = instance;
  }

  const getForm = () => {
    const form = unref(formRef);
    if (!form) {
      console.error('form组件示例不存在, 请检查');
    }

    return form;
  };

  const methods = {
    reset: () => {
      return getForm().resetFields();
    },

    initDefault(data = {}) {
      return getForm().initDefault(data);
    },
  };

  return [register, methods];
}
