<template>
  <div>
    <el-dialog v-bind="$attrs" :close-on-click-modal="false" :lock-scroll="true" :align-center="true" :title=title>
      <el-scrollbar max-height="80vh">
        <slot />
      </el-scrollbar>
      <div class="lz-dialog-footer">
        <slot name="footer" />
      </div>
    </el-dialog>
  </div>
</template>
<style scoped>
:deep(.dialog-footer) {
  text-align: end;
}
</style>
<script>
export default {
  props: {
    title: {
      type: String,
      required: false,
      default: '   ',
    },
  },
};
</script>
