<template>
  <el-form
    :class="getFormClass"
    :model="formModel"
    ref="formElRef"
  >
    <el-row v-bind="getRow">
      <template
        v-for="schema in getSchemas"
        :key="schema.field"
      >
        <FormItem
          :schema="schema"
          :formProps="props"
          :formModel="formModel"
          :setFormModel="setFormModel"
        />
      </template>

      <FormAction v-bind="getFormActionBindProps" />
    </el-row>
  </el-form>
</template>

<script setup lang="ts">
  import { useDesign } from '@/hooks/web/useDesign';
  import { createFormContext } from './hooks/useFormContext';
  import { computed, reactive, ref, unref, watch } from 'vue';
  import { basicProps } from './props';
  import FormItem from './components/FormItem.vue';
  import FormAction from './components/FormAction.vue';
  import { useFormEvents } from './hooks/useFormEvents';
  import { useFormValues } from './hooks/useFormValues';
  const props = defineProps(basicProps);
  const emit = defineEmits(['submit', 'reset', 'register']);
  const { prefixCls } = useDesign('form');
  const formModel = reactive({});
  const formElRef = ref(null);
  const getFormClass = computed(() => {
    return [
      prefixCls,
      {
        [`${prefixCls}--compact`]: props.compact,
      },
    ];
  });

  const getRow = computed(() => {
    const { baseRowStyle = {}, rowProps } = props;

    return {
      style: baseRowStyle,
      ...rowProps,
    };
  });

  const getSchemas = computed(() => {
    return props.schemas;
  });

  const getProps = computed(() => {
    return { ...props };
  });

  function setFormModel(key: string, value: any) {
    formModel[key] = value;
  }
  const { handleFormValues, initDefault } = useFormValues({ formElRef, formModel, getSchemas, setFormModel, formData: props.formData });

  const { resetFields, handleSubmit, handleSearch } = useFormEvents({
    emit,
    formElRef,
    handleFormValues,
  });

  createFormContext({
    resetAction: resetFields,
    submitAction: handleSubmit,
    searchAction: handleSearch,
  });

  watch(
    [() => props.formData, () => props.schemas],
    ([formData, schemas]) => {
      if (formData || schemas.length) {
        initDefault(formData || {});
      }
    },
    {
      immediate: true,
    }
  )

  // formActions
  const getFormActionBindProps = computed(() => {
    return { ...unref(getProps) };
  });

  const formAction = {
    resetFields,
    initDefault,
  };

  emit('register', formAction);

  defineExpose(formAction);
</script>

<style lang="less">
  @import '@/design/var/index.less';

  @prefix-cls: ~'@{namespace}-form';

  .@{prefix-cls}--compact {
    .el-form-item {
      margin-bottom: 8px !important;
    }
  }

  .@{prefix-cls} {
    .el-form-item__content {
      .el-input__wrapper {
        width: 100% !important;
      }
    }
  }
</style>
