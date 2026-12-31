<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box wd-1000">
          <el-form ref="form" :model="form" :rules="rules" label-width="230px" size="large">
            <el-form-item label="维保产品类型">
              <span v-if="order.prodLabel == 1">应用产品</span>
              <span v-if="order.prodLabel == 2">集团产品</span>
              <span v-if="order.prodLabel == 3">数据产品</span>
            </el-form-item>
            <el-form-item label="所属项目">
              <span v-if="order.prodLabel == 1">{{
                "(" + order.mallId + ")" + order.mallName
              }}</span>
              <span v-if="order.prodLabel == 2">{{
                "(" + order.groupId + ")" + order.groupName
              }}</span>
              <span v-if="order.prodLabel == 3">{{
                "(" + order.projectId + ")" + order.projectName
              }}</span>
            </el-form-item>
            <el-form-item label="产品名称">
              <span>{{ order.prodName }}</span>
            </el-form-item>
            <el-form-item label="维保时段">
              <span>{{ order.startTime }} ~ {{ order.endTime }}</span>
            </el-form-item>
            <el-form-item label="已有维保计划">
              <el-table :data="planList">
                <el-table-column label="维保计划编号" width="200">
                  <template slot-scope="scope">
                    {{ scope.row.planNo }}
                  </template>
                </el-table-column>
                <el-table-column label="计划开始时间" width="160">
                  <template slot-scope="scope">
                    {{ scope.row.startTime }}
                  </template>
                </el-table-column>
                <el-table-column label="计划结束时间" width="160">
                  <template slot-scope="scope">
                    {{ scope.row.endTime }}
                  </template>
                </el-table-column>
                <el-table-column label="应缴时间" width="160">
                  <template slot-scope="scope">
                    {{ scope.row.planAmountTime }}
                  </template>
                </el-table-column>
                <el-table-column label="应缴费用" width="120">
                  <template slot-scope="scope"> {{ scope.row.planAmount }}元 </template>
                </el-table-column>
                <el-table-column label="状态">
                  <template slot-scope="scope">
                    <span v-if="scope.row.planStatus == 0">待生效</span>
                    <span v-if="scope.row.planStatus == 1">已生效</span>
                    <span v-if="scope.row.planStatus == 2">已过期</span>
                    <span v-if="scope.row.planStatus == 3">已延期</span>
                    <span v-if="scope.row.planStatus == 4">已回款</span>
                  </template>
                </el-table-column>
                <el-table-column label="操作" fixed="right" width="160">
                  <template slot-scope="scope">
                    <el-button
                      type="text"
                      size="small"
                      @click="showUpdate(scope.row, 1)"
                      v-if="scope.row.planStatus != 4"
                      >编辑</el-button
                    >
                    <el-button
                      type="text"
                      size="small"
                      @click="showUpdate(scope.row, 2)"
                      v-if="scope.row.planStatus != 4"
                      >调整费用</el-button
                    >
                  </template>
                </el-table-column>
              </el-table>
            </el-form-item>
            <el-form-item prop="planTime" label="计划时段">
              <el-date-picker
                v-model="form.planTime"
                type="daterange"
                range-separator="至"
                style="width: 50%"
                value-format="yyyy-MM-dd HH:mm:ss"
                :picker-options="pickerOptions1"
              ></el-date-picker>
            </el-form-item>
            <el-form-item label="应缴时间" prop="planAmountTime">
              <el-date-picker
                type="date"
                v-model="form.planAmountTime"
                placeholder="选择日期"
                value-format="yyyy-MM-dd HH:mm:ss"
              />
            </el-form-item>
            <el-form-item label="应缴费用" prop="planAmount">
              <el-input
                class="wd-200"
                v-model="form.planAmount"
                placeholder="请输入费用"
                maxlength="15"
                clearable
              ></el-input>
              元
            </el-form-item>
            <el-form-item>
              <el-button @click="$router.go(-1)">取消</el-button>
              <el-button type="primary" @click.prevent="sava">保存</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
    <el-dialog :title="dilagTitle" :visible.sync="dialogVisible" @close="dialogVisible = false">
      <el-form
        ref="dilagForm"
        :model="dilagForm"
        :rules="dilagRules"
        label-width="130px"
        size="large"
      >
        <el-form-item v-if="dilagForm.type == 1" prop="planTime" label="计划时段">
          <el-date-picker
            v-model="dilagForm.planTime"
            type="daterange"
            range-separator="至"
            value-format="yyyy-MM-dd HH:mm:ss"
            :picker-options="pickerOptions2"
          ></el-date-picker>
        </el-form-item>
        <el-form-item v-if="dilagForm.type == 2" label="应缴时间" prop="planAmountTime">
          <el-date-picker
            type="date"
            v-model="dilagForm.planAmountTime"
            placeholder="选择日期"
            value-format="yyyy-MM-dd HH:mm:ss"
          />
        </el-form-item>
        <el-form-item v-if="dilagForm.type == 2" label="应缴费用" prop="planAmount">
          <el-input
            class="wd-200"
            v-model="dilagForm.planAmount"
            placeholder="请输入费用"
            maxlength="15"
            clearable
          ></el-input>
          元
        </el-form-item>
        <el-form-item>
          <el-button @click="dialogVisible = false">取消</el-button>
          <el-button type="primary" @click="update">保存</el-button>
        </el-form-item>
      </el-form>
    </el-dialog>
  </div>
</template>

<script>
import { getMaintOrder } from "@/api/maintorder";
import { getProduct } from "@/api/product";
import { addMaintPlan, updateMaintPlan } from "@/api/maintplan";

import { getMaintPlanListByOrder } from "@/api/maintplan";
export default {
  components: { System },
  data() {
    return {
      form: {
        maintOrderId: null,
        startTime: null,
        endTime: null,
        planAmountTime: null,
        planAmount: null
      },
      rules: {
        planTime: [{ required: true, message: "请选择计划时段", trigger: "blur" }],
        planAmountTime: [{ required: true, message: "请选择应缴时间", trigger: "blur" }],
        planAmount: [
          { required: true, message: "请输入应缴费用", trigger: "blur" },
          {
            pattern: /(^[1-9]([0-9]+)?(\.[0-9]{1,2})?$)|(^(0){1}$)|(^[0-9]\.[0-9]([0-9])?$)/,
            message: "请输入正确的金额格式"
          }
        ]
      },
      order: {},
      planList: [],
      pickerOptions1: {},
      pickerOptions2: {},

      dialogVisible: false,
      dilagTitle: "编辑",
      dilagForm: {
        planTime: [],
        startTime: null,
        endTime: null,
        planAmountTime: null,
        planAmount: null
      },
      dilagRules: {
        planTime: [{ required: true, message: "请选择计划时段", trigger: "blur" }],
        planAmountTime: [{ required: true, message: "请选择应缴时间", trigger: "blur" }],
        planAmount: [
          { required: true, message: "请输入应缴费用", trigger: "blur" },
          {
            pattern: /(^[1-9]([0-9]+)?(\.[0-9]{1,2})?$)|(^(0){1}$)|(^[0-9]\.[0-9]([0-9])?$)/,
            message: "请输入正确的金额格式"
          }
        ]
      }
    };
  },
  created() {},
  async mounted() {
    this.order.id = this.$route.query.orderId;
    await this.getOrder(this.order.id);
    await this.getPlanList(this.order.id);
  },
  methods: {
    async getOrder(orderId) {
      var orderRes = await getMaintOrder({ id: orderId });
      if (orderRes.m == 1 && orderRes.d.bizCode == 1) {
        this.order = orderRes.d.data;
        this.pickerOptions1 = this.pickerOptions2 = {
          disabledDate(time) {
            return (
              time.getTime() < new Date(orderRes.d.data.startTime) ||
              time.getTime() > new Date(orderRes.d.data.endTime)
            );
          }
        };
        if (this.order.prodId) {
          var productRes = await getProduct({ id: this.order.prodId });
          if (productRes.m == 1 && productRes.d.bizCode == 1) {
            this.order.prodLabel = productRes.d.data.prodLabel;
            this.order.prodName = productRes.d.data.prodName;
          }
        }
      }
    },
    async getPlanList(orderId) {
      var res = await getMaintPlanListByOrder({ orderId: orderId });
      if (res.m == 1 && res.d.bizCode == 1) {
        this.planList = res.d.data;
        if (res.d.data.length > 0) {
          var that = this;
          this.pickerOptions1 = {
            disabledDate(time) {
              var b =
                time.getTime() < new Date(that.order.startTime) ||
                time.getTime() > new Date(that.order.endTime);
              res.d.data.forEach(plan => {
                b =
                  b ||
                  (time.getTime() >= new Date(plan.startTime) &&
                    time.getTime() <= new Date(plan.endTime));
              });
              return b;
            }
          };
        }
      }
    },
    async sava() {
      this.$refs.form.validate(async val => {
        if (val != true) return;
        var title = "确认提交吗?";
        var planAmountTime = this.form.planAmountTime;
        var now = new Date();
        if (new Date(planAmountTime) < new Date(now.getFullYear(), now.getMonth(), now.getDate())) {
          title = "应缴时间早于当前时间可能导致产品过期无法使用,是否继续";
        }
        this.$confirm(title, "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning",
          center: true
        })
          .then(async () => {
            var req = this.form;
            req.maintOrderId = this.order.id;
            req.startTime = req.planTime[0];
            req.endTime = req.planTime[1];
            var res = await addMaintPlan(req);
            var success = res.m == 1 && res.d.bizCode == 1;
            var message = res.m != 1 ? res.e : res.d.msg;
            var that = this;
            if (success) {
              that.$message({
                type: "success",
                message: "保存成功!"
              });
              await this.getPlanList(this.order.id);
              this.form.planTime = null;
              this.form.startTime = null;
              this.form.endTime = null;
              this.form.planAmountTime = null;
              this.form.planAmount = null;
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
          })
          .catch(e => {
            console.log(e);
          });
      });
    },
    showUpdate(data, type) {
      this.dialogVisible = true;
      this.dilagForm.type = type;
      if (type == 2) {
        this.dilagTitle = "调整应缴时间";
      } else {
        this.dilagTitle = "编辑";
      }
      this.dilagForm.maintPlanId = data.id;
      this.dilagForm.planTime = [data.startTime, data.endTime];
      this.dilagForm.planAmountTime = data.planAmountTime;
      this.dilagForm.planAmount = data.planAmount;

      var planList = this.planList.filter(obj => {
        return obj.id != data.id;
      });
      if (planList && planList.length) {
        var that = this;
        this.pickerOptions2 = {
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
      }
    },
    async update() {
      this.$refs.dilagForm.validate(async val => {
        if (val != true) return;

        var req = this.dilagForm;
        req.maintOrderId = this.order.id;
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
            this.dialogVisible = false;
            await this.getPlanList(this.order.id);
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
    }
  }
};
</script>
<style>
.avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}
.avatar-uploader .el-upload:hover {
  border-color: #409eff;
}
.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 120px;
  height: 120px;
  line-height: 120px;
  text-align: center;
}
.avatar {
  width: 120px;
  height: 120px;
  display: block;
}
</style>