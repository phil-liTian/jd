<template>
  <el-dialog :title="'双签日期'" :visible="visible" width="30%" :before-close="dilagHide">
    <el-form ref="form" :model="form" :rules="rules">
      <el-form-item label="双签日期" label-width="150px" prop="contractTime">
        <el-date-picker
          v-model="form.contractTime"
          type="date"
          placeholder="选择日期"
          value-format="yyyy-MM-dd HH:mm:ss"
        >
        </el-date-picker>
      </el-form-item>
    </el-form>
    <div slot="footer" class="dialog-footer">
      <el-button style="margin-right: 50px" @click="dilagHide">取消</el-button>
      <el-button style="margin-right: 180px" type="primary" @click="save">保存</el-button>
    </div>
  </el-dialog>
</template>

<script>
import { updateContractTime } from "@/api/maintorder";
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
        maintOrderId: null,
        contractTime: null
      },
      rules: {
        contractTime: [{ required: true, message: "请选择双签日期", trigger: "blur" }]
      }
    };
  },
  methods: {
    onOpen(row) {
      this.form.maintOrderId = row.id;
    },
    async save() {
      this.$refs.form.validate(async val => {
        if (!val) return;
        var req = this.form;
        updateContractTime(req).then(res => {
          if (res.m == 1 && res.d.bizCode == 1 && res.d.data) {
            this.$message({
              message: "提交成功！",
              type: "success"
            });
            var that = this;
            setTimeout(function () {
              that.$parent.getList();
            }, 300);
            this.dilagHide();
          } else {
            this.$message.error("提交失败！");
            console.log(res);
          }
        });
      });
    },
    dilagHide() {
      this.form = {
        maintOrderId: null,
        contractTime: null
      };
      this.$emit("update:visible", false);
    }
  }
};
</script>
