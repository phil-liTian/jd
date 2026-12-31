<template>
  <div
    class="lz-tip-pane"
    :style="{ background: `var(--el-color-${type}-light-9)` }">
    <el-space v-bind="isWarning && attrs">
      <el-text v-if="isWarning">⚠️ 注意：</el-text>
      <div :class="isWarning && 'lz-tip-pane-text'">
        <slot />
      </div>
    </el-space>
  </div>
</template>
<script setup lang="ts">
interface Props {
  type?: string
}
const { type } = withDefaults(defineProps<Props>(), {
  type: 'primary',
});
const isWarning = type === 'warning';
const attrs = {
  alignment: 'flex-start',
  direction: 'vertical',
};
</script>
<style scoped lang="scss">
.lz-tip-pane {
  padding: calc($gap * 2);
  margin: $gap 0;

  &-text {
    &:deep(.el-space__item) {
      .el-text:before {
        content: '*';
        color: red;
        margin-right: 4px;
      }
    }
  }
}
</style>
