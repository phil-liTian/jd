<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>
          {{ this.$route.meta.title }}
        </h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="getStoredOrderRewardList" :ResetFun="resetFun">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="订单编号">
                  <el-input placeholder="订单编号" v-model="searchData.orderNo" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="用户手机号">
                  <el-input placeholder="用户手机号" v-model="searchData.mobile" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="提货卡ID">
                  <el-input placeholder="请输入购卡提货卡ID" v-model="searchData.cardActivityID" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="订单时间">
                  <custom-date-time ref="custombeginEnd" v-model="searchData" beginKey="timeStart"
                    endKey="timeEnd"></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" v-if="checkPermission('XH_StoreCardOrderRewardExport')" @click="Export()"
            type="primary">明细导出</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="orderNo" width="180" label="订单编号"></el-table-column>
          <el-table-column prop="cardActivityTitle" width="150" label="活动名称"></el-table-column>
          <el-table-column prop="displayAmount" width="80" label="购卡面额"></el-table-column>
          <el-table-column prop="num" width="60" label="张数"></el-table-column>
          <el-table-column prop="orderAmount" width="80" label="订单金额"></el-table-column>
          <el-table-column prop="deductionAmount" width="80" label="抵扣金额"></el-table-column>
          <el-table-column prop="payAmount" width="80" label="实付金额"></el-table-column>
          <el-table-column prop="rewardTotalAmount" width="100" label="奖励总价值"></el-table-column>
          <el-table-column prop="rewardCardTypeStr" width="90" label="赠卡类型"></el-table-column>
          <el-table-column prop="rewardCardNoStr" width="120" label="赠卡卡号">
            <template v-slot="scope">
              <!-- 应用换行样式 -->
              <div style="white-space: pre-wrap;">{{ transformOrderNosString(scope.row.rewardCardNoStr) }}</div>
            </template>
          </el-table-column>
          <el-table-column prop="rewardCardDisplayAmount" width="80" label="赠卡面值"></el-table-column>
          <el-table-column prop="rewardCardNum" width="80" label="赠卡数量"></el-table-column>
          <el-table-column prop="storedCardAmount" width="80" label="赠卡价值"></el-table-column>
          <el-table-column prop="rewardCouponName" width="120" label="赠券名称"></el-table-column>
          <el-table-column prop="rewardCouponNum" width="80" label="赠券数量"></el-table-column>
          <el-table-column prop="rewardCouponAmount" width="80" label="赠券面值"></el-table-column>
          <el-table-column prop="couponAmount" width="80" label="赠券价值"></el-table-column>
          <el-table-column prop="bonus" width="80" label="赠积分"></el-table-column>
          <el-table-column prop="cardNo" width="110" label="会员号"></el-table-column>
          <el-table-column prop="mobile" width="110" label="手机号"></el-table-column>
          <el-table-column prop="orderTime" width="160" label="下单时间"></el-table-column>
        </template>
      </customTable>
    </div>

  </div>
</template>
<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import { mapGetters } from "vuex";
import moment from "moment";

import {
  GetStoredOrderRewardList
} from "@/api/xingheCZK-api";

export default {
  components: {
    customTable,
    customDateTime
  },
  data() {
    return {
      formData: {},
      dialogLogVisible: false,
      logsData: [],
      searchData: {
        orderNo: "",
        cardActivityID: "",
        mobile: "",
        timeStart: moment(new Date()).add('year', -1).add('day', 1).format('YYYY-MM-DD 00:00:00'),
        timeEnd: moment(new Date()).format('YYYY-MM-DD 23:59:59')
      },
      refundDialogVisible: false,
      refundStatus: 1,
      refundRemark: "",
      refundId: 0
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() { },
  watch: {
    // 监听开始时间和结束时间的变化，校验时间跨度
    'searchData.timeStart': {
      handler() {
        this.validateDateRange()
      },
      immediate: false
    },
    'searchData.timeEnd': {
      handler() {
        this.validateDateRange()
      },
      immediate: false
    }
  },
  methods: {
    // 校验日期范围是否超过1年
    validateDateRange() {
      if (this.searchData.timeStart && this.searchData.timeEnd) {
        const startDate = moment(this.searchData.timeStart)
        const endDate = moment(this.searchData.timeEnd)
        
        // 计算时间差，单位为年
        const yearsDiff = endDate.diff(startDate, 'years', true)
        
        if (yearsDiff > 1) {
          this.$message.warning('查询时间范围不能超过1年，请重新选择日期范围')
          return false
        }
      }
      return true
    },
    getStoredOrderRewardList: GetStoredOrderRewardList,
    // 转换函数，可根据需要调整
    transformOrderNosString(orderNosString) {
      if(orderNosString != null && orderNosString != ""){
        return orderNosString.replace(/,/g, ',\n'); // 将逗号替换为逗号加换行符
      }
      return orderNosString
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
      window.location.href = `${process.env.VUE_APP_LOCAL}api/customv3/XingHe/ExportStoredOrderRewardList?${parm}`;
    },
    orderStatusCssInit(status) {
      if (status == 1) return "success";
      else if (status == 2) return "warning";
      else if (status == 4) return "danger";
      else return "info";
    },
    showLogs(oid) {
      GetStoredCardRefundOrderLogs({ id: oid }).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.logsData = response.d.data;
            this.dialogLogVisible = true;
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
        orderNo: "",
        cardActivityID: "",
        mobile: "",
        timeStart: moment(new Date()).add('year', -1).add('day', 1).format('YYYY-MM-DD 00:00:00'),
        timeEnd: moment(new Date()).format('YYYY-MM-DD 23:59:59')
      };
    }
  }
};
</script>
<style lang="scss">
.cbcreject {
  color: red;
}

.cbcrepass {
  color: white;
}
</style>