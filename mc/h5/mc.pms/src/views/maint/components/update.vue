<template>
  <el-dialog :visible.sync="visible" title="调整预警" width="25%" :before-close="dilagHide">
    <el-form ref="form" :model="form" :rules="rules">
      <el-form-item label="维保到期预警" label-width="150px" prop="alertDays">
        <el-input
          v-model="form.alertDays"
          placeholder="请输入预警天数"
          style="width: 80%"
          maxlength="5"
        ></el-input>
        天
      </el-form-item>
    </el-form>
    <div slot="footer" class="dialog-footer">
      <el-button @click="dilagHide">取消</el-button>
      <el-button type="primary" @click="update">保存</el-button>
    </div>
  </el-dialog>
</template>

<script>
import { update } from "@/api/maint";
export default {
  props: {
    visible: {
      type: Boolean,
      default: true
    }
  },
  data() {
    return {
      form: {
        maintId: 0,
        alertDays: null
      },
      rules: {
        alertDays: [
          { required: true, message: "请输入续订天数", trigger: "blur" }
        ]
      }
    };
  },
  methods: {
    onOpen(row) {
      debugger
      this.form.maintId = row.id;
      this.form.alertDays = 30;
    },
    update() {
      update(this.form).then(res => {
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
      var that = this;
      setTimeout(function () {
        that.$parent.getList();
      }, 300);
    },
    dilagHide() {
      this.form = {
        maintId: 0,
        alertDays: null
      };
      this.$emit("update:visible", false);
    }
  }
};
</script>
