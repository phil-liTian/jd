<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <customTable ref="customTab" v-model="searchData" :SearchFun="getGiftExchangeOrderList">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="活动名称">
                  <el-input placeholder="活动名称" v-model="searchData.activityName" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="礼品名称">
                  <el-input
                    placeholder="礼品名称"
                    v-model="searchData.giftName"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="兑换时间">
                  <custom-date-time
                    ref="custombeginEnd"
                    v-model="searchData"
                    beginKey="timeStart"
                    endKey="timeEnd"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>
             <el-row>
              <el-col :span="8">
                <el-form-item label="手机号">
                  <el-input placeholder="手机号" v-model="searchData.mobile" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="exportOrder()" type="primary">导出</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="orderNum" label="订单号"></el-table-column>
          <el-table-column prop="activityID" label="活动ID"></el-table-column>
          <el-table-column prop="activityName" label="活动名称"></el-table-column>
          <el-table-column prop="giftName" label="礼品名称"></el-table-column>
          <el-table-column prop="couponName" label="券名称"></el-table-column>
          <el-table-column prop="ruleNo" label="券规则编号"></el-table-column>
          <el-table-column prop="mobile" label="手机号"></el-table-column>
          <el-table-column prop="memberCard" label="会员卡号"></el-table-column>
          <el-table-column prop="exchangeTimeStr" label="兑换时间">
            <template slot-scope="{ row }">
              <span v-html="row.exchangeTimeStr"></span>
            </template>
          </el-table-column>
          <el-table-column prop="deductBonus" label="实扣积分"></el-table-column>

          <el-table-column label="订单状态" prop="orderStatus">
            <template slot-scope="scope">
              <el-tag :type="orderStatusCssInit(scope.row.exchangeStatus)">{{
                orderStatusInit(scope.row.exchangeStatus)
              }}</el-tag>
            </template></el-table-column
          >

          <el-table-column prop="operation" label="操作">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="gotoEdit(row.id)">查看日志 </el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>
    <el-dialog title="操作记录" :visible.sync="dialoglogVisible">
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

import { mapGetters } from "vuex";
import { GetGiftExchangeOrderList, GetGiftExchangeOrderLogs } from "@/api/dlsdgc-api";

export default {
  components: {
    customTable,
    customDateTime
  },
  data() {
    return {
      searchData: {
        activityName:"",
        giftName: "",
        mobile: "",
        timeStart: "",
        timeEnd: ""
      },
      formData: {},
      dialoglogVisible: false,
      logsData: []
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {},
  methods: {
    getGiftExchangeOrderList: GetGiftExchangeOrderList,
    orderStatusInit(status) {
      if (status == 0) return "交易中";
      else if (status == 1) return "交易成功";
      else if (status == -1) return "交易失败";
      return "";
    },
    orderStatusCssInit(status) {
      if (status == 0) return "info";
      else if (status == 1) return "success";
      else if (status == -1) return "danger";
      return "info";
    },
    changeGiftActivityStatus(aid, status) {
      var self = this;
      self
        .$confirm(
          "此操作将会" +
            (status == 1 ? "上线" : status == 0 ? "下线" : "删除") +
            "该活动, 是否确认?",
          "提示",
          {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "warning"
          }
        )
        .then(() => {
          ChangeGiftActivityStatus({ id: aid, status: status }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1 && response.d.data) {
                self.$message({
                  message: "修改成功",
                  type: "success",
                  onClose: () => {
                    // self.getGiftActivityList();
                    window.location.reload();
                  }
                });
              } else {
                self.$message.error(res.d.msg);
              }
            } else {
              self.$message.error(res.m);
            }
          });
        })
        .catch(() => {});
    },
    gotoEdit(id) {
      GetGiftExchangeOrderLogs({ id }).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.logsData = response.d.data;
            this.dialoglogVisible = true;
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
        }
      });
    },
    exportOrder() {
      let data = { ...this.searchData }
      let dataList = Object.entries(data)
      let _resResult = dataList.map((item) => {
        if (item[1]) {
          if(item[0]=="pageIndex"){
            return item[0] + '=' + 0
          }else{
            return item[0] + '=' + item[1]
          }
        } else {
          return ''
        }
      })
      _resResult = _resResult.filter((item) => item)
      let parm = _resResult.join('&')
      window.location.href = `${process.env.VUE_APP_LOCAL}api/customv3/DLSDGC/ExportExchangeOrder?${parm}`
    },
  }
};
</script>

<style lang="scss" scoped>
</style>
