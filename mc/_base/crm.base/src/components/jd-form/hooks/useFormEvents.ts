/*
 * @Author: phil
 * @Date: 2025-10-16 13:35:46
 */
import { fastDeepClone } from '@/utils';
import { unref } from 'vue';

export function useFormEvents({ emit, formElRef, handleFormValues }) {
  async function validate() {
    const formEl = unref(formElRef);
    if (!formEl) return;
    await formEl.validate();

    return handleFormValues();
  }

  // 重置
  async function resetFields() {
    const formEl = unref(formElRef);
    if (!formEl) return;
    await formEl.resetFields();
    emit('reset');
  }

  // 提交
  async function handleSubmit(e) {
    e && e.preventDefault();
    const formEl = unref(formElRef);
    if (!formEl) return;
    try {
      const values = await validate();

      // 去掉value是ALL的值, select 解决当value是空时 label无法回显的问题
      const data = fastDeepClone(values);
      for (const key in data) {
        if (data[key] === 'ALL') {
          data[key] = '';
        }
      }
      emit('submit', data);
    } catch (error) {}
  }

  return {
    resetFields,
    handleSubmit,
    handleSearch: handleSubmit,
  };
}
