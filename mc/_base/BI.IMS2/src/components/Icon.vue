<template>
  <span :class="'iconfont ' + props.id" :style="props.size ? 'font-size:' + props.size + 'px' : ''"></span>
</template>

<script setup lang="ts">
const props = defineProps(['id', 'size'])
</script>

<style lang="scss" scoped>
.iconfont {
  line-height: 1;
  vertical-align: middle;
}
.icon-info {
  color: var(--el-color-info-light-5);
}
</style>
