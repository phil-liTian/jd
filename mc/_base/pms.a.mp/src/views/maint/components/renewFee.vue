<template>
  <el-dialog :title="'申请续保'" :visible="visible" width="30%" :before-close="dilagHide">
    <el-form ref="form" :model="form" :rules="rules">
      <el-form-item label="维保生效时段" label-width="150px" prop="effectTime">
        <el-date-picker
          style="width: 80%"
          v-model="form.effectTime"
          type="daterange"
          range-separator="至"
          value-format="yyyy-MM-dd"
          @change="onEffectTimeChange"
        ></el-date-picker>
      </el-form-item>
      <el-form-item label="使用周期" label-width="150px" prop="contractDays">
        <el-input v-model="form.contractDays" disabled style="width: 80%"></el-input>
        <span class="mg-l-10">天</span>
      </el-form-item>
      <!-- <el-form-item label="付费金额" label-width="150px" prop="amount">
        <el-input
          v-model="form.amount"
          placeholder="请输入维保金额"
          clearable
          style="width: 80%"
          maxlength="10"
        ></el-input>
        <span class="mg-l-10">元</span>
      </el-form-item> -->
      <el-form-item label="维保合同编号" label-width="150px" prop="contractNo">
        <el-input
          v-model="form.contractNo"
          placeholder="请输入维保合同编号"
          clearable
          style="width: 80%"
          maxlength="32"
        ></el-input>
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
import { renewFee } from "@/api/maint";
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
        effectTime: null,
        contractDays: null,
        amount: null,
        contractNo: null,
        remark: null
      },
      rules: {
        effectTime: [{ required: true, message: "请选择维保生效时段", trigger: "blur" }],
        contractDays: [
          { required: true, message: "请输入维保周期", trigger: "blur" },
          { pattern: /^[1-9]\d*$/, message: "请输入数字格式" }
        ],
        amount: [
          { required: true, message: "请输入维保金额", trigger: "blur" },
          {
            pattern: /(^[1-9]([0-9]+)?(\.[0-9]{1,2})?$)|(^(0){1}$)|(^[0-9]\.[0-9]([0-9])?$)/,
            message: "请输入正确的金额格式"
          }
        ],
        contractNo: [{ required: true, message: "请输入合同编号", trigger: "blur" }],
        remark: [{ required: true, message: "请输入备注", trigger: "blur" }]
      }
    };
  },
  methods: {
    onOpen(row) {
      this.form.maintId = row.id;
    },
    onEffectTimeChange(effectTime) {
      if (effectTime == null || effectTime.length == 0) return;
      var start = new Date(effectTime[0]);
      var end = new Date(effectTime[1]);
      var days = end.getTime() - start.getTime();
      var day = parseInt(days / (1000 * 60 * 60 * 24));
      this.form.contractDays = day + 1;
    },
    save() {
      this.$refs.form.validate(async val => {
        if (!val) return;
        var req = this.form;
        req.startTime = req.effectTime[0] + " 00:00:00";
        req.endTime = req.effectTime[1] + " 00:00:00";
        req.maintIdList = [req.maintId];
        req.amountList = [req.amount];
        renewFee(req).then(res => {
          if (res.m == 1 && res.d.bizCode == 1 && res.d.data) {
            this.$message({
              message: "保存成功！",
              type: "success"
            });
            this.dilagHide();
          } else {
            this.$message.error("保存失败！");
            console.log(res);
          }
        });
      });
      var that = this;
      setTimeout(function () {
        that.$parent.getList();
      }, 300);
    },
    dilagHide() {
      this.form = {
        maintId: 0,
        effectTime: null,
        contractDays: null,
        amount: null,
        contractNo: null,
        remark: null
      };
      this.$emit("update:visible", false);
    }
  }
};
</script>
