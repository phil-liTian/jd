<!--
 * @Author: phil
 * @Date: 2025-10-15 20:40:01
-->
<template>
  <div :class="[prefixCls]">
    <jd-button
      v-bind="item"
      v-for="item in list"
      :key="item.key"
      text
      @click="handleClick(item)"
      >{{ item.label }}</jd-button
    >
  </div>
</template>

<script setup>
  import { useDesign } from '@hooks/web/useDesign';
  import jdButton from '@c/jd-button/BasicButton.vue';

  const props = defineProps({
    list: {
      type: Array,
      default: () => [],
    },
    row: {
      type: Object,
      default: () => {},
    },
  });

  const emit = defineEmits(['btnClick']);

  const handleClick = item => {
    emit('btnClick', { item, row: props.row });
  };

  const { prefixCls } = useDesign('table-action');
</script>

<style scoped lang="less"></style>
