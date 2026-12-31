<!--
 * @Author: phil
 * @Date: 2025-12-01 16:25:34
-->
<template>
  <jd-modal
    v-model:show="visible"
    ref="modalRef"
    :showFooter="false"
    width="400px"
    title="新增角色"
  >
    <jd-form
      @reset="handleCancel"
      :showSearchIcon="false"
      resetButtonTxt="取消"
      :schemas="formItems"
    ></jd-form>
  </jd-modal>
</template>

<script setup>
import JdModal from 'remoteApp/JDModal';
import JdForm from 'remoteApp/JDForm';
import { formItems } from './data.config';
import { computed } from 'vue';

const emits = defineEmits(['update:show']);
const props = defineProps({
  show: {
    type: Boolean,
    default: false,
  },
});

const visible = computed({
  get() {
    return props.show;
  },
  set(val) {
    emits('update:show', val);
  },
});

const handleCancel = () => {
  visible.value = false;
};
</script>

<style scoped lang="less"></style>
