<!--
 * @Author: phil
 * @Date: 2025-12-01 15:55:23
-->
<template>
  <div :class="prefixCls">
    <jd-button
      v-bind="cancelButtonOptions"
      v-if="showCancelButton"
      @click="emits('cancel')"
      >{{ cancelButtonTxt }}</jd-button
    >

    <jd-button
      v-bind="confirmButtonOptions"
      v-if="showConfirmButton"
      @click="handleOk"
      >{{ confirmButtonTxt }}</jd-button
    >
  </div>
</template>

<script setup>
  import { basicFooterProps } from '../props';
  import { useDesign } from '@hooks/web/useDesign';
  import JdButton from '@c/jd-button/BasicButton.vue';
  import { useDebounce } from '@/utils/debounceRef';
  const emits = defineEmits(['ok', 'cancel']);
  defineOptions({
    inheritAttrs: false,
  });

  const { prefixCls } = useDesign('modal-footer');
  const props = defineProps(basicFooterProps);

  // 创建防抖函数，只创建一次
  const debouncedOk = useDebounce(() => {
    emits('ok');
  }, 300);

  const handleOk = () => {
    debouncedOk();
  };
</script>

<style scoped lang="less"></style>
