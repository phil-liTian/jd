<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box wd-1000">
          <el-form ref="form" :model="form" :rules="rules" label-width="230px" size="large">
            <el-form-item v-if="data.mallName" label="项目">
              <span>{{ data.mallName }}</span>
            </el-form-item>
            <el-form-item v-if="data.groupName" label="集团">
              <span>{{ data.groupName }}</span>
            </el-form-item>
            <el-form-item v-if="data.projectName" label="BI项目组">
              <span>{{ data.projectName }}</span>
            </el-form-item>
            <el-form-item v-if="id > 0" label="产品">
              <span>{{ data.prodName }}</span>
            </el-form-item>
            <el-form-item v-if="batchId > 0" label="产品列表">
              <el-table
                ref="dataList"
                :data="dataList"
                style="width: 100%"
                @selection-change="handleSelectionChange"
              >
                <el-table-column type="selection" :selectable="checkboxSelect" width="55">
                </el-table-column>
                <el-table-column prop="orderNo" label="子订单编号"></el-table-column>
                <el-table-column prop="prodId" label="产品ID"> </el-table-column>
                <el-table-column prop="prodName" label="产品名称"> </el-table-column>
              </el-table>
            </el-form-item>
            <el-form-item label="维保生效时段">
              <el-date-picker
                v-model="data.dateRange"
                type="daterange"
                range-separator="至"
                value-format="yyyy-MM-dd"
                disabled
              ></el-date-picker>
            </el-form-item>
            <el-form-item v-if="data.actionType == 4" label="使用周期">
              <span>{{ data.contractDays }}</span> 天
            </el-form-item>
            <el-form-item v-if="data.actionType == 4" label="付费金额">
              <span>{{ data.amount }}</span> 元
            </el-form-item>
            <el-form-item v-if="data.actionType == 4" label="合同编号">
              <span>{{ data.contractNo }}</span>
            </el-form-item>
            <el-form-item v-if="data.actionType == 4" label="备注">
              <span>{{ data.remark }}</span>
            </el-form-item>
            <el-form-item v-if="data.actionType == 5" label="申请延期天数">
              <span>{{ data.contractDays }}</span>
            </el-form-item>
            <el-form-item v-if="data.actionType == 4" label="原因">
              <span>{{ data.remark }}</span>
            </el-form-item>
            <el-form-item label="审核意见" prop="approveRemark">
              <el-input
                type="textarea"
                style="width: 48%"
                v-model="form.approveRemark"
                :rows="3"
                maxlength="200"
                show-word-limit
              >
              </el-input>
            </el-form-item>
            <el-form-item>
              <el-button type="primary" @click="approve(2)">通过</el-button>
              <el-button @click="approve(3)">驳回</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { getMaintOrder, getByBatchId, approve } from "@/api/maintorder";
export default {
  data() {
    return {
      data: {},
      dataList: [],
      form: {
        approveRemark: null
      },
      rules: {
        approveRemark: [{ required: true, message: "请输入审核意见", trigger: "blur" }]
      },
      batchId: null,
      id: null,
      approveCount: 0,
      isAll: false
    };
  },
  created() {
    this.batchId = this.$route.query.batchId;
    this.id = this.$route.query.id;
  },
  mounted() {
    this.getData();
  },
  methods: {
    getData() {
      if (this.id > 0) {
        getMaintOrder({ id: this.id }).then(res => {
          if (res.m == 1 && res.d.bizCode == 1 && res.d.data) {
            this.data = res.d.data;
            this.data.dateRange = [this.data.startTime, this.data.endTime];
          } else {
            console.log(res);
          }
        });
      }
      if (this.batchId > 0) {
        getByBatchId({ batchId: this.batchId }).then(res => {
          if (res.m == 1 && res.d.bizCode == 1 && res.d.data) {
            this.dataList = res.d.data;
            this.data = res.d.data[0];
            this.data.dateRange = [this.data.startTime, this.data.endTime];
            this.approveCount = res.d.data.filter(obj => {
              return obj.approveStatus == 1;
            }).length;
          } else {
            console.log(res);
          }
        });
      }
    },
    //选项禁用启用
    checkboxSelect(row) {
      return row.approveStatus == 1;
    },
    handleSelectionChange(select) {
      this.isAll = select.length == this.approveCount;
    },
    approve(approveStatus) {
      this.$refs.form.validate(async val => {
        if (!val) return;

        var maintOrderIdList = [];

        if (this.id > 0) {
          maintOrderIdList = [this.id];
        } else if (this.batchId > 0) {
          var selectRows = this.$refs.dataList.selection;
          if (selectRows == null || selectRows.length == 0) {
            this.$message.error("请选择需要审核的产品");
            return;
          }
          var maintOrderIdList = selectRows.map(function (x) {
            return x.id;
          });
        }

        if (maintOrderIdList == null || maintOrderIdList.length == 0) {
          this.$message.error("请选择需要审核的产品");
          return;
        }

        var request = {
          maintOrderId: maintOrderIdList,
          approveStatus: approveStatus,
          approveRemark: this.form.approveRemark,
          batchId: this.batchId,
          isAll: this.isAll
        };

        var option = approveStatus == 2 ? "通过" : "驳回";

        this.$confirm("确认" + option + "吗?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning",
          center: true
        })
          .then(async () => {
            var res = await approve(request);
            if (this.batchId > 0) {
              this.$router.push({ name: "maintBatchList" });
            } else {
              this.$router.push({ name: "maintOrderList" });
            }
          })
          .catch(e => {
            console.log(e);
          });
      });
    }
  }
};
</script>