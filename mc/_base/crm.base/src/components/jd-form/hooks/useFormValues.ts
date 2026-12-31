/*
 * @Author: phil
 * @Date: 2025-10-16 13:58:56
 */
import { unref } from 'vue';

export function useFormValues({ formElRef, formModel, getSchemas, setFormModel, formData }) {
  function getValues() {
    const formEl = unref(formElRef);

    if (!formEl) return;

    return unref(formModel);
  }

  async function handleFormValues() {
    const values = getValues();

    if (!values) return;
    // TODO 处理form的值

    return values;
  }

  function initDefault(data = {}) {
    const schemas = unref(getSchemas);
    for (const schema of schemas) {
      const { defaultValue } = schema;
      setFormModel(schema.prop, data[schema.prop] || defaultValue || formData[schema.prop] || '');
    }
  }

  return {
    getValues,
    handleFormValues,
    initDefault,
  };
}
