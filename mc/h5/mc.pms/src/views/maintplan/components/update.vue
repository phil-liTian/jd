<template>
  <el-dialog
    :visible.sync="visible"
    :title="updateType == 1 ? '编辑' : '调整应缴时间'"
    width="40%"
    :before-close="dilagHide"
  >
    <el-form ref="form" :model="form" :rules="rules">
      <el-form-item v-if="updateType == 1" label-width="150px" prop="planTime" label="计划时段">
        <el-date-picker
          v-model="form.planTime"
          type="daterange"
          range-separator="至"
          value-format="yyyy-MM-dd HH:mm:ss"
          :picker-options="pickerOptions"
        ></el-date-picker>
      </el-form-item>
      <el-form-item
        v-if="updateType == 2"
        label-width="150px"
        label="应缴时间"
        prop="planAmountTime"
      >
        <el-date-picker
          type="date"
          v-model="form.planAmountTime"
          placeholder="选择日期"
          value-format="yyyy-MM-dd HH:mm:ss"
        />
      </el-form-item>
      <el-form-item v-if="updateType == 2" label-width="150px" label="应缴费用" prop="planAmount">
        <el-input
          class="wd-200"
          v-model="form.planAmount"
          placeholder="请输入费用"
          maxlength="15"
          clearable
        ></el-input>
        元
      </el-form-item>
    </el-form>
    <div slot="footer" class="dialog-footer">
      <el-button style="margin-right: 50px" @click="dilagHide">取消</el-button>
      <el-button style="margin-right: 250px" type="primary" @click="save">保存</el-button>
    </div>
  </el-dialog>
</template>

<script>
import { updateMaintPlan, getMaintPlanListByOrder } from "@/api/maintplan";
import { getMaintOrder } from "@/api/maintorder";
export default {
  props: {
    visible: {
      type: Boolean,
      default: true
    }
  },
  data() {
    return {
      updateType: 1,
      title: "编辑",
      form: {
        planTime: null,
        startTime: null,
        endTime: null,
        planAmountTime: null,
        planAmount: null
      },
      rules: {
        planTime: [{ required: true, message: "请选择计划时段", trigger: "blur" }],
        planAmountTime: [{ required: true, message: "请选择应缴时间", trigger: "blur" }],
        planAmount: [
          { required: true, message: "请输入费用", trigger: "blur" },
          {
            pattern: /(^[1-9]([0-9]+)?(\.[0-9]{1,2})?$)|(^(0){1}$)|(^[0-9]\.[0-9]([0-9])?$)/,
            message: "请输入正确的金额格式"
          }
        ]
      },
      pickerOptions: {},
      order: null,
      planList: null
    };
  },
  methods: {
    async onOpen(data, type) {
      this.updateType = type;
      this.form.maintPlanId = data.id;
      this.form.planTime = [data.startTime, data.endTime];
      this.form.planAmountTime = data.planAmountTime;
      this.form.planAmount = data.planAmount;
      var that = this;
      await getMaintOrder({ id: data.maintOrderId }).then(res => {
        that.order = res.d.data;
      });
      await getMaintPlanListByOrder({ orderId: data.maintOrderId }).then(res => {
        that.planList = res.d.data;
      });
      await this.setPickerOptions();
    },
    async save() {
      this.$refs.form.validate(async val => {
        if (val != true) return;
        var req = this.form;
        req.startTime = req.planTime[0];
        req.endTime = req.planTime[1];
        this.$confirm("确认保存吗", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning",
          center: true
        }).then(async () => {
          var res = await updateMaintPlan(req);
          var success = res.m == 1 && res.d.bizCode == 1;
          var message = res.m != 1 ? res.e : res.d.msg;
          var that = this;
          if (success) {
            that.$message({
              type: "success",
              message: "保存成功!"
            });
            setTimeout(function () {
              that.$parent.getList();
            }, 300);
            this.dilagHide();
          } else {
            if (res.m == 1 && res.d.bizCode == 602) {
              that.$message({
                type: "error",
                message: res.d.msg
              });
            } else {
              that.$message({
                type: "error",
                message: "保存失败!"
              });
              console.log(message);
            }
          }
        });
      });
    },
    async setPickerOptions() {
      var that = this;
      if (that.order && that.planList) {
        var planList = this.planList.filter(obj => {
          return obj.id != that.form.maintPlanId;
        });
        if (planList && planList.length) {
          that.pickerOptions = {
            disabledDate(time) {
              var b =
                time.getTime() < new Date(that.order.startTime) ||
                time.getTime() > new Date(that.order.endTime);
              planList.forEach(plan => {
                b =
                  b ||
                  (time.getTime() >= new Date(plan.startTime) &&
                    time.getTime() <= new Date(plan.endTime));
              });
              return b;
            }
          };
        } else {
          that.pickerOptions = {
            disabledDate(time) {
              return (
                time.getTime() < new Date(that.order.startTime) ||
                time.getTime() > new Date(that.order.endTime)
              );
            }
          };
        }
      }
    },
    dilagHide() {
      this.form = {
        planTime: null,
        startTime: null,
        endTime: null,
        planAmountTime: null,
        planAmount: null
      };
      this.$emit("update:visible", false);
    }
  }
};
</script>
