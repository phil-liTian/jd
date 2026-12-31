<template>
  <el-dialog
    title="使用情况"
    :visible.sync="dialogVisible"
    width="800px"
    @close="handleClose"
  >
    <el-table :data="data" border style="width: 100%" v-loading="loading">
      <el-table-column prop="application" label="应用" min-width="120"></el-table-column>
      <el-table-column prop="function" label="功能" min-width="200"></el-table-column>
      <el-table-column prop="code" label="编码" width="150"></el-table-column>
      <el-table-column prop="usageTime" label="使用时间" width="180"></el-table-column>
    </el-table>
    <EmptyArea v-show="!loading && !data.length" />
    <div slot="footer" class="dialog-footer">
      <el-button @click="handleClose">关闭</el-button>
    </div>
  </el-dialog>
</template>

<script>
import EmptyArea from "@/components/MP/empty";

export default {
  name: "UsageModal",
  components: { EmptyArea },
  props: {
    visible: {
      type: Boolean,
      default: false,
    },
    data: {
      type: Array,
      default: () => [],
    },
  },
  data() {
    return {
      loading: false,
    };
  },
  computed: {
    dialogVisible: {
      get() {
        return this.visible;
      },
      set(val) {
        this.$emit("update:visible", val);
      },
    },
  },
  methods: {
    handleClose() {
      this.dialogVisible = false;
    },
  },
};
</script>
