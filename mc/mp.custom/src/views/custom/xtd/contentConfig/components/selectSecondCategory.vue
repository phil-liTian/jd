<template>
  <el-dialog
    title="选择二级分类"
    :visible.sync="dialogVisible"
    width="700px"
    :close-on-click-modal="false"
    @close="handleClose"
  >
    <el-table
      ref="categoryTable"
      v-loading="loading"
      :data="tableData"
      style="width: 100%"
      max-height="400"
      @selection-change="handleSelectionChange"
    >
      <el-table-column type="selection" width="55" :selectable="selectable"></el-table-column>
      <el-table-column prop="ID" label="ID"></el-table-column>
      <el-table-column prop="Name" label="二级分类名称"></el-table-column>
    </el-table>
    <span slot="footer" class="dialog-footer">
      <el-button @click="handleClose">取 消</el-button>
      <el-button type="primary" @click="handleConfirm">确 定</el-button>
    </span>
  </el-dialog>
</template>

<script>
import { getSubCategoryList } from "@/api/xtd-api";

export default {
  name: "SelectSecondCategory",
  props: {
    value: {
      type: Array,
      default: () => []
    },
    visible: {
      type: Boolean,
      default: false
    }
  },
  data() {
    return {
      loading: false,
      tableData: [],
      selected: []
    };
  },
  computed: {
    dialogVisible: {
      get() {
        return this.visible;
      },
      set(val) {
        this.$emit("update:visible", val);
      }
    }
  },
  watch: {
    visible(val) {
      if (val) {
        this.getList();
      }
    }
  },
  methods: {
    getList() {
      this.loading = true;
      getSubCategoryList({ OnlyNotHide: true })
        .then(res => {
          if (res.m === 1 && res.d && res.d.bizCode === 1) {
            this.tableData = res.d.data || [];
            this.$nextTick(() => this.toggleSelectedRows());
          } else {
            this.$message.error((res.d && res.d.msg) || res.e || "获取二级分类失败");
          }
        })
        .catch(() => {
          this.$message.error("网络异常，请稍后重试");
        })
        .finally(() => {
          this.loading = false;
        });
    },
    toggleSelectedRows() {
      const selectedIds = (this.value || []).map(x => x.id ?? x.Id);
      this.tableData.forEach(row => {
        if (selectedIds.includes(row.ID)) {
          this.$refs.categoryTable.toggleRowSelection(row, true);
        }
      });
    },
    selectable(row) {
      // 已在父组件 Modules 列表里的，禁止再次勾选
      const exists = (this.value || []).some(x => (x.id ?? x.Id) === row.ID);
      return !exists;
    },
    handleSelectionChange(val) {
      this.selected = val;
    },
    handleConfirm() {
      this.$emit(
        "OK",
        this.selected.map(x => ({ id: x.ID, name: x.Name }))
      );
      this.dialogVisible = false;
    },
    handleClose() {
      this.dialogVisible = false;
    }
  }
};
</script>
