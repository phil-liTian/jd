<!--
 * @Author: phil
 * @Date: 2025-12-01 15:43:57
-->
<template>
  <el-dialog
    ref="dialogRef"
    :class="getWrapperClass"
    v-bind="getBindValue"
    v-model="visible"
    @close="handleCancel"
  >
    <template #header>
      <div>{{ getBindValue.title }}</div>
    </template>

    <slot></slot>

    <template
      #footer
      v-if="showFooter"
    >
      <ModalFooter
        v-bind="getBindValue"
        @ok="emits('ok')"
        @cancel="handleCancel"
      />
    </template>
  </el-dialog>
</template>

<script setup>
  import { computed, getCurrentInstance, ref, useAttrs } from 'vue';
  import { useDesign } from '@hooks/web/useDesign';
  import ModalFooter from './components/ModalFooter.vue';
  import { basicProps } from './props';

  const emits = defineEmits(['cancel', 'ok', 'update:show', 'register']);
  const { prefixCls } = useDesign('modal');
  const dialogRef = ref(null);

  const props = defineProps(basicProps);
  const attrs = useAttrs();
  const visible = computed({
    get() {
      return props.show;
    },
    set(val) {
      emits('update:show', val);
    },
  });

  const getBindValue = computed(() => {
    return {
      ...attrs,
      ...props,
    };
  });

  const getWrapperClass = computed(() => {
    return [prefixCls];
  });

  const handleCancel = () => {
    visible.value = false;
    emits('cancel');
  };

  const modalMethods = {
    handleCancel,
  };
  const instance = getCurrentInstance();
  if (instance) {
    emits('register', modalMethods);
  }
</script>

<style scoped lang="less"></style>
