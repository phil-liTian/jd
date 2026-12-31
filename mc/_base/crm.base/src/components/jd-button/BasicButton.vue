<!--
 * @Author: phil
 * @Date: 2025-10-15 20:45:54
-->
<template>
  <el-button
    v-bind="getBindValue"
    :class="getButtonClass"
  >
    <slot></slot>
  </el-button>
</template>

<script setup>
  import { computed } from 'vue';
  import { useDesign } from '@hooks/web/useDesign';
  const { prefixCls } = useDesign('button');

  const getButtonClass = computed(() => {
    return [prefixCls];
  });

  const getBindValue = computed(() => {
    return {
      size: 'default',
    };
  });
</script>

<style scoped lang="less"></style>
