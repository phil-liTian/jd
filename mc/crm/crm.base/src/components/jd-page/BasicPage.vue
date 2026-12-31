<!--
 * @Author: phil
 * @Date: 2025-12-10 16:28:01
-->

<template>
  <div :class="`${prefixCls}`">
    <div :class="`${prefixCls}-header`">{{ title }}</div>
    <slot></slot>
  </div>
</template>

<script setup>
  import { propTypes } from '@/utils/propTypes';
  import { useDesign } from '@hooks/web/useDesign';
  const { prefixCls } = useDesign('page');
  defineProps({
    title: propTypes.string.def('默认标题'),
  });
</script>

<style scoped lang="less">
  @import '@/design/var/index.less';

  @prefix-cls: ~'@{namespace}-page';

  .@{prefix-cls} {
    border-radius: 4px;
    min-height: calc(100vh - 90px);
    background-color: #fff;
    &-header {
      display: flex;
      align-items: center;
      height: 58px;
      padding-left: 22px;
      border-bottom: 1px solid #e4e7ed;
      color: #303133;
      font-weight: 500;
      font-size: 18px;
    }
  }
</style>
