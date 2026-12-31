<template>
  <el-dialog :title="'回款'" :visible="visible" width="40%" :before-close="dilagHide">
    <el-form ref="form" :model="form" :rules="rules">
      <el-form-item label="实缴费用" label-width="150px" prop="payAmount">
        <el-input
          v-model="form.payAmount"
          placeholder="请输入费用"
          maxlength="15 "
          clearable
          style="width: 50%"
        ></el-input>
      </el-form-item>
      <el-form-item label-width="150px" label="实缴时间" prop="payAmountTime">
        <el-date-picker
          style="width: 50%"
          type="date"
          v-model="form.payAmountTime"
          placeholder="选择日期"
          value-format="yyyy-MM-dd HH:mm:ss"
        />
      </el-form-item>
    </el-form>
    <div slot="footer" class="dialog-footer">
      <el-button style="margin-right: 50px" @click="dilagHide">取消</el-button>
      <el-button style="margin-right: 250px" type="primary" @click="save">保存</el-button>
    </div>
  </el-dialog>
</template>

<script>
import { payMaintPlan } from "@/api/maintplan";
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
        payAmountTime: null,
        payAmount: null
      },
      rules: {
        payAmountTime: [{ required: true, message: "请选择实缴时间", trigger: "blur" }],
        payAmount: [
          { required: true, message: "请输入费用", trigger: "blur" },
          {
            pattern: /(^[1-9]([0-9]+)?(\.[0-9]{1,2})?$)|(^(0){1}$)|(^[0-9]\.[0-9]([0-9])?$)/,
            message: "请输入正确的金额格式"
          }
        ]
      },
      gotoMaintListParam: {}
    };
  },
  methods: {
    onOpen(data) {
      this.form.maintPlanId = data.id;
      this.form.payAmount = data.planAmount;
      if (data.mallId) {
        this.gotoMaintListParam.mid = data.mallId;
      }
      if (data.groupId) {
        this.gotoMaintListParam.gid = data.groupId;
      }
      if (data.projectId) {
        this.gotoMaintListParam.pjId = data.projectId;
      }
      if (data.prodId) {
        this.gotoMaintListParam.pid = data.prodId;
      }
    },
    async save() {
      this.$refs.form.validate(async val => {
        if (val != true) return;

        this.$confirm("请确认该产品是否存在下一笔计划，否则产品将不可用", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning",
          center: true
        })
          .then(async () => {
            var req = this.form;
            var res = await payMaintPlan(req);
            var success = res.m == 1 && res.d.bizCode == 1;
            var message = res.m != 1 ? res.e : res.d.msg;
            var that = this;
            if (success) {
              var isLast = res.d.data.lastPlan;
              if (isLast) {
                this.$confirm("当前维保时段即将维护到期，是否录入新一年的维保计划？", "提示", {
                  confirmButtonText: "新增续保",
                  cancelButtonText: "取消",
                  type: "warning",
                  center: true
                }).then(async => {
                  debugger;
                  that.$router.push({ name: "maintList", query: that.gotoMaintListParam });
                });
              }
              that.$message({
                type: "success",
                message: "保存成功!"
              });
              setTimeout(function () {
                that.$parent.getList();
              }, 300);
              this.dilagHide();
            } else {
              if (res.m == 1 && res.d.bizCode == 603) {
                that.$message({
                  type: "error",
                  message:
                    "下一笔维保计划无可用时间,请先延期当前维保计划/调整改下一笔维保计划的时间"
                });
              } else {
                that.$message({
                  type: "error",
                  message: "保存失败!"
                });
                console.log(message);
              }
            }
          })
          .catch(e => {
            console.log(e);
          });
      });
    },
    dilagHide() {
      this.form = { payAmountTime: null, payAmount: null };
      this.$emit("update:visible", false);
    }
  }
};
</script>
