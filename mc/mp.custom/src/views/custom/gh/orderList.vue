<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>
          {{ this.$route.meta.title }}
        </h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="getOrderList" :ResetFun="resetFun">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="用户手机号">
                  <el-input placeholder="用户手机号" v-model="searchData.mobile" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select v-model="searchData.status" clearable placeholder="状态" style="width: 100%">
                    <el-option v-for="item in statusTypes" :key="item.value" :label="item.label" :value="item.value">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="下单时间">
                  <custom-date-time ref="custombeginEnd" v-model="searchData" beginKey="timeStart"
                    endKey="timeEnd"></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" v-if="checkPermission('ChongQingGuangHuan_Ticket_OrderList_Export')" @click="Export()" type="primary">订单导出</el-button>
          <el-button plain size="small" v-if="checkPermission('ChongQingGuangHuan_Ticket_ReturnOrderList')" @click="gotoRefundOrderList()" type="primary">退单列表</el-button>
        </template>

        <template #TableContent>
          <!-- <el-table-column prop="id" width="70" label="ID"></el-table-column> -->
          <!-- <el-table-column prop="cardActivityID" width="80" label="提货卡ID"></el-table-column> -->
          <el-table-column prop="orderNo" width="180" label="订单编号"></el-table-column>
          <el-table-column prop="refOrderNo" width="180" label="票务系统编号"></el-table-column>
          <el-table-column prop="productCode" width="160" label="产品编码"></el-table-column>
          <el-table-column prop="useDate" width="180" label="游玩日期"></el-table-column>
          <!-- <el-table-column prop="dayPartName" width="160" label="场次名称"></el-table-column> -->
          <el-table-column prop="dayPartStartTime" width="200" label="场次时间">
            <template slot-scope="{ row }">
              <span> {{ row.dayPartStartTime + "-" + row.dayPartEndTime }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="quantity" width="100" label="预订数量"></el-table-column>
          <el-table-column prop="mobile" width="160" label="会员手机号"></el-table-column>
          <el-table-column prop="nickName" width="160" label="昵称"></el-table-column>
          <el-table-column prop="status" width="100" label="订单状态">
            <template slot-scope="{ row }">
              <el-tag v-if="row.status != null" effect="plain" :type=" statusTypeCssInit(row.status) ">{{
                statusTypeInit(row.status)
                }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="createTimeStr" width="160" label="下单时间"></el-table-column>
      
          <!-- <el-table-column prop="operation" width="160" label="操作" fixed="right">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="showLogs(row.id)">查看日志 </el-button>
            </template>
          </el-table-column> -->
        </template>
      </customTable>
    </div>

    <el-dialog title="日志记录" :visible.sync="dialogLogVisible">
      <el-table :data="logsData">
        <el-table-column property="operatorTime" label="操作时间" width="200">
          <template slot-scope="{ row }">
            {{ $moment(row.operatorTime).format("YYYY-MM-DD HH:mm:ss") }}
          </template>
        </el-table-column>
        <el-table-column property="operatorName" label="操作人" width="200"></el-table-column>
        <el-table-column property="remarks" label="操作内容"></el-table-column>
      </el-table>
    </el-dialog>


  </div>
</template>
<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import moment from "moment";

import { mapGetters } from "vuex";
import {
  GetOrderList
} from "@/api/gh-api";

export default {
  components: {
    customTable,
    customDateTime
  },
  data() {
    return {
      statusTypes: [
        {
          value: 1,
          label: "成功"
        },
        {
          value: 2,
          label: "失败"
        }
      ],
      formData: {},
      dialogLogVisible: false,
      logsData: [],
      searchData: {
        status: null,
        mobile: "",
        timeStart: moment(new Date()).add('day', -7).format('YYYY-MM-DD 00:00:00'),
        timeEnd: moment(new Date()).format('YYYY-MM-DD 23:59:59')
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() { },
  methods: {
    getOrderList: GetOrderList,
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
      window.location.href = `${process.env.VUE_APP_LOCAL}api/customv3/GHTicket/ExportOrderList?${parm}`;
    },
    statusTypeInit(status) {
      if (status == 1) return "成功";
      else if (status == 2) return "失败";
      else return "";
    },
    statusTypeCssInit(status) {
      if (status == 1) return "success";
      else if (status == 0) return "info";
      else return "warning";
    },
    showLogs(oid) {
      GetStoredCardOrderLogs({ id: oid }).then(response => {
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
    gotoRefundOrderList(){
      window.open(
                `${process.env.VUE_APP_LOCAL}a/custom/gh/refundOrderList?mallid=${this.mallId}`
            );
    },
    resetFun() {
      this.searchData = {
        status: null,
        mobile: ""
      };
    }
  }
};
</script>
<style lang="scss" scoped></style>