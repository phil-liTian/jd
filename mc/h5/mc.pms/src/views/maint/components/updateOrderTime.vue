<template>
  <el-dialog :title="'调整维保时段'" :visible="visible" width="30%" :before-close="dilagHide">
    <el-form ref="form" :model="form" :rules="rules">
      <el-form-item label="维保合同编号" label-width="150px" prop="contractNo">
        <el-input
          v-model="form.contractNo"
          placeholder="请输入维保合同编号"
          clearable
          style="width: 80%"
          maxlength="200"
        ></el-input>
      </el-form-item>
      <el-form-item label="维保生效时段" label-width="150px" prop="dateRange">
        <el-date-picker
          style="width: 80%"
          v-model="form.dateRange"
          type="daterange"
          range-separator="至"
          value-format="yyyy-MM-dd HH:mm:ss"
        ></el-date-picker>
        <el-popover
            placement="top-start"
            width="200"
            trigger="hover"
            content="调整时间不可小于已创建的维保计划，若想要调整到设想的时间，请确认维保计划是否影响调整"
        >
        <i slot="reference" class="el-icon-question mg-l-10"></i>
        </el-popover>
      </el-form-item>
      <el-form-item label="备注" label-width="150px" prop="remark">
        <el-input
          v-model="form.remark"
          placeholder="请输入备注"
          clearable
          style="width: 80%"
          maxlength="200"
        ></el-input>
      </el-form-item>
    </el-form>
    <div slot="footer" class="dialog-footer">
      <el-button style="margin-right: 50px" @click="dilagHide">取消</el-button>
      <el-button style="margin-right: 180px" type="primary" @click="save">保存</el-button>
    </div>
  </el-dialog>
</template>

<script>
import { updateTime } from "@/api/maintorder";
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
        contractNo: null,
        dateRange: [],
        remark: null
      },
      rules: {
        contractNo: [{ required: true, message: "请输入维保合同编号", trigger: "blur" }],
        dateRange: [{ required: true, message: "请选择维保生效时段", trigger: "blur" }],
        remark: [{ required: true, message: "请输入备注", trigger: "blur" }]
      }
    };
  },
  methods: {
    onOpen(row) {
      this.form.maintOrderId = row.id;
      this.form.contractNo = row.contractNo;
      this.form.dateRange = [row.startTime, row.endTime];
    },
    async save() {
      this.$refs.form.validate(async val => {
        if (!val) return;
        var req = this.form;
        req.startTime = req.dateRange[0];
        req.endTime = req.dateRange[1];
        await updateTime(req).then(res => {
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
          } else if (res.m == 1 && res.d.bizCode == 610) {
            this.$message.error("调整时间不可以小于已建的维保计划");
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
        contractNo: null,
        dateRange: [],
        remark: null
      };
      this.$emit("update:visible", false);
    }
  }
};
</script>
