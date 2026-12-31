<template>
  <el-dialog :visible.sync="visible" title="试用延期" width="25%" :before-close="dilagHide">
    <el-form ref="form" :model="form" :rules="rules">
      <el-form-item label="到期后续订" label-width="150px" prop="renewDays">
        <el-input
          v-model="form.renewDays"
          placeholder="请输入续订天数"
          style="width: 80%"
          maxlength="5"
        ></el-input>
        天
      </el-form-item>
    </el-form>
    <div slot="footer" class="dialog-footer">
      <el-button @click="dilagHide">取消</el-button>
      <el-button type="primary" @click="save">保存</el-button>
    </div>
  </el-dialog>
</template>

<script>
import { renewFree } from "@/api/maint";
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
        renewDays: null
      },
      saveDisabled: 0,
      rules: {
        renewDays: [
          { required: true, message: "请输入续订天数", trigger: "blur" },
          {
            pattern: /^([1-9]|[1-9][0-9]|[1-2][0-9][0-9]|[3][0-5][0-9]|(360|361|363|362|364|365))$/,
            message: "请输入1-365的数字"
          }
        ]
      }
    };
  },
  methods: {
    onOpen(row) {
      this.form.maintId = row.id;
    },
    save() {
    
      this.saveDisabled = 1;
      this.$refs.form.validate(async val => {
        if (!val) {
            this.saveDisabled = 0;
            return;
        };
        renewFree(this.form).then(res => {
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
      });
      var that = this;
      setTimeout(function () {
        that.$parent.getList();
      }, 300);
        this.saveDisabled = 0;
    },
    dilagHide() {
      this.form = {
        maintId: 0,
        renewDays: null
      };
      this.$emit("update:visible", false);
    }
  }
};
</script>
