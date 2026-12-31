<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>
          {{ this.$route.meta.title }}
        </h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="getMonthIntegralDeductionRecordList"
        :ResetFun="resetFun">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="商户名称：">
                  <el-input placeholder="商户名称" v-model="searchData.shopName" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="年份：">
                  <el-date-picker v-model="searchData.year" type="year" placeholder="选择年份" value-format="yyyy">
                  </el-date-picker>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="月份：">
                  <el-select v-model="searchData.month" placeholder="选择月份">
                    <el-option v-for="month in 12" :key="month" :label="monthLabel(month)" :value="month">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="Export()" type="primary">导出</el-button>
          <el-button plain size="small" v-if="!isGroup" @click="reloadMonth()" type="primary">重新生成上月报表</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="mallName" label="项目名称" v-if="isGroup"></el-table-column>
          <el-table-column prop="shopName" label="商户名称"></el-table-column>
          <el-table-column prop="amount" label="交易金额"></el-table-column>
          <el-table-column prop="payAmount" label="支付金额"></el-table-column>
          <el-table-column prop="useBonus" label="积分抵扣值"></el-table-column>
          <el-table-column prop="deductionAmount" label="积分抵扣金额"></el-table-column>
          <el-table-column prop="year" label="年份"></el-table-column>
          <el-table-column prop="month" label="月份"></el-table-column>
          <el-table-column prop="remark" label="备注"></el-table-column>

          <el-table-column prop="operation" width="160" label="操作" v-if="!isGroup">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="editRemark(row.id, row.remark)">编辑备注 </el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>

    <el-dialog :visible.sync="dialogFormVisible" title="编辑备注">
      <el-form :model="dialogForm" label-position="right" label-width="190px" ref="dialogForm">

        <el-form-item label="备注：" prop="remark" style="width: 700px">
          <el-input placeholder="" v-model="dialogForm.remark" clearable></el-input>
        </el-form-item>

        <el-form-item>
          <el-button type="primary" @click="saveRemark()">保存</el-button>
          <el-button @click="dialogFormVisible = false">取消</el-button>
        </el-form-item>
      </el-form>
    </el-dialog>


  </div>
</template>
<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import { mapGetters } from "vuex";
import {
  GetMonthIntegralDeductionRecordList,
  UpdateMonthRecordRemark,
  MonthRecordByMonth

} from "@/api/xinghePoint-api";

export default {
  components: {
    customTable,
    customDateTime
  },
  data() {
    return {
      dialogFormVisible: false,
      dialogForm: {
        id:null,
        remark:""
      },
      searchData: {
        groupID: null,
        shopName: "",
        year: "",
        month: ""
      },
      isGroup: false
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    if (this.$route.path.includes("Group")) {
      this.searchData.groupID = this.$route.query.mgroupID ? this.$route.query.mgroupID : this.$route.query.mgroupid;
      this.isGroup = true;
    }
  },
  methods: {
    getMonthIntegralDeductionRecordList: GetMonthIntegralDeductionRecordList,
    editRemark(id, remark){
      this.dialogForm.id = id;
      this.dialogForm.remark = remark;
      this.dialogFormVisible = true;
    },
    monthLabel(month) {
      const monthNames = ["一月", "二月", "三月", "四月", "五月", "六月",
        "七月", "八月", "九月", "十月", "十一月", "十二月"];
      return monthNames[month - 1];
    },
    Export() {
      let data = { ...this.searchData };
      let dataList = Object.entries(data);
      let _resResult = dataList.map(item => {
        if (item[1]) {
          return item[0] + "=" + item[1];
        } else {
          return "";
        }
      });
      _resResult = _resResult.filter(item => item);
      let parm = _resResult.join("&");
      window.location.href = `${process.env.VUE_APP_LOCAL}api/customv3/xinghe/point/downloadMonthRecord?${parm}`;
    },
    saveRemark() {
      UpdateMonthRecordRemark({ id: this.dialogForm.id, remark: this.dialogForm.remark }).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.dialogFormVisible = false;
            this.$refs.customTab.getList();
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
        }
      });
    },
    reloadMonth(){
      const now = new Date();
      const lastMonth = new Date(now.getFullYear(), now.getMonth() - 1, 1);

      const lastMonthYear = lastMonth.getFullYear();
      const lastMonthMonth = lastMonth.getMonth() + 1; // 注意：月份从0开始计数，所以需要加1

      MonthRecordByMonth({ year: lastMonthYear, month: lastMonthMonth }).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.dialogFormVisible = false;
            this.$refs.customTab.getList();
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
        }
      });
    },


    resetFun() {
      this.searchData = {
        groupID: null,
        shopName: "",
        year: "",
        month: ""
      };
    },

  }
};
</script>
<style lang="scss" scoped></style>
