<template>
  <el-dialog
    :visible.sync="dialogVisible"
    title="使用情况"
    :width="'800px'"
    append-to-body
  >
    <div class="usage-modal">
      <el-table :data="dataSource" border stripe size="medium">
        <el-table-column prop="application" label="应用" />
        <el-table-column prop="function" label="功能" width="200" />
        <el-table-column prop="instanceCode" label="实例编码" width="150" />
        <el-table-column prop="usageTime" label="使用时间" width="180" />
      </el-table>
    </div>
  </el-dialog>
</template>

<script>
export default {
  name: 'DescriptionModal',
  props: {
    visible: { type: Boolean, default: false },
    modalData: { type: Object, default: () => ({}) },
  },
  data() {
    return {
      dataSource: [],
    }
  },
  computed: {
    dialogVisible: {
      get() { return this.visible },
      set(val) { this.$emit('update:visible', val) },
    },
  },
  watch: {
    modalData: {
      immediate: true,
      handler(newVal) {
        if (newVal && newVal.dataSource) {
          this.dataSource = newVal.dataSource
        } else {
          this.dataSource = []
        }
      },
    },
  },
}
</script>

<style scoped lang="scss">
.usage-modal {
  padding: 16px;
}
</style>
