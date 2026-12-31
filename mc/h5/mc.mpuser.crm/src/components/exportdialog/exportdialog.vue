<template>
  <el-dialog :title="title" :visible.sync="dialogFormVisible">
    <el-form :model="form">
      <el-form-item v-if="totalNum >= 0" label="导出总条数：">{{ totalNum }}条</el-form-item>
      <el-form-item label="单个表格文件：">
        <el-radio-group v-model="form.type">
          <el-radio :label="200000">20万条</el-radio>
          <el-radio :label="500000">50万条</el-radio>
          <el-radio :label="1000000">100万条</el-radio>
        </el-radio-group>
      </el-form-item>
    </el-form>
    <div slot="footer" class="dialog-footer">
      <el-button @click="cancelHandle">{{ cancelBtnText }}</el-button>
      <el-button type="primary" @click="confirmHandle">{{ confirmBtnText }}</el-button>
    </div>
  </el-dialog>
</template>
<script>
export default {
  props: {
    title: {
      type: String,
      default: "列表导出"
    },
    cancelBtnText: {
      type: String,
      default: "取消"
    },
    confirmBtnText: {
      type: String,
      default: "确定"
    },
    totalNum: {
      type: Number,
      default: 0
    }
  },
  data() {
    return {
      dialogFormVisible: false,
      form: { type: 200000 },
      promise: null,
      resolve: "",
      reject: ""
    };
  },
  methods: {
    cancelHandle() {
      this.dialogFormVisible = false;
      this.reject("cancel");
      this.remove();
    },
    confirmHandle() {
      this.dialogFormVisible = false;
      if (this.form.type) {
        this.resolve(this.form);
      } else {
        this.resolve("confirm");
      }
      this.remove();
    },
    remove() {
      this.$destroy();
      document.body.removeChild(this.$el);
    },
    showExportDialog() {
      this.dialogFormVisible = true;
      this.promise = new Promise((resolve, reject) => {
        this.resolve = resolve;
        this.reject = reject;
      });
      return this.promise;
    }
  }
};
</script>
