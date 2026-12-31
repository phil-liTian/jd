<template>
  <el-dialog :visible.sync="visible" :title="title" width="25%" :before-close="dilagHide">
    <el-form ref="form" :model="form" :rules="rules">
      <el-form-item label="备注" label-width="120px" prop="remark">
        <el-input v-model="form.remark" placeholder="请输入备注" style="width: 80%" maxlength="200"></el-input>
      </el-form-item>
    </el-form>
    <div slot="footer" class="dialog-footer">
      <el-button @click="dilagHide">取消</el-button>
      <el-button type="primary" @click="updateEnable">保存</el-button>
    </div>
  </el-dialog>
</template>

<script>
import { disable, enable } from "@/api/maint";
export default {
  props: {
    visible: {
      type: Boolean,
      default: true
    }
  },
  data() {
    return {
      title: "",
      form: {
        maintId: 0,
        remark: null
      },
      rules: {
        remark: [{ required: true, message: "请输入备注", trigger: "blur" }]
      },
      data: null
    };
  },

  methods: {
    onOpen(row) {
      this.form.maintId = row.id;
      this.data = row;
      if (row.maintStatus == 5) {
        this.title = "强制启用";
      } else {
        this.title = "强制停用";
      }
    },
    updateEnable() {
      this.$refs.form.validate(async val => {
        if (!val) return;
        if (this.data.maintStatus == 5) {
          enable(this.form).then(res => {
            if (res.m == 1 && res.d.bizCode == 1 && res.d.data) {
              this.$message({
                message: "提交成功！",
                type: "success"
              });
              this.dilagHide();
            } else {
              this.$message.error("提交失败！");
              console.log(res);
            }
          });
        } else {
          disable(this.form).then(res => {
            if (res.m == 1 && res.d.bizCode == 1 && res.d.data) {
              this.$message({
                message: "提交成功！",
                type: "success"
              });
              this.dilagHide();
            } else {
              this.$message.error("提交失败！");
              console.log(res);
            }
          });
        }
      });
      var that = this;
      setTimeout(function () {
        that.$parent.getList();
      }, 300);
    },
    dilagHide() {
      this.form = {
        maintId: 0,
        remark: null
      };
      this.$emit("update:visible", false);
    }
  }
};
</script>
