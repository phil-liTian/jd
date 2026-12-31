<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <customTable ref="customTab" v-model="searchData" :SearchFun="getCouponRecordList" :ResetFun="resetFun">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="券名称">
                  <el-input placeholder="券名称" v-model="searchData.name" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="第三方券名称">
                  <el-input placeholder="第三方券名称" v-model="searchData.refName" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="券状态">
                  <el-select v-model="searchData.status">
                    <el-option v-for="item in statusTypeData" :key="item.key" :label="item.value"
                      :value="item.key"></el-option>
                  </el-select>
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
          <el-table-column prop="recordNo" width="120" label="记录号"></el-table-column>
          <el-table-column prop="ruleID" width="120" label="券ID"></el-table-column>
          <el-table-column prop="name" width="120" label="券名称"></el-table-column>
          <el-table-column prop="vCode" width="160" label="券码"></el-table-column>
          <el-table-column prop="userID" width="100" label="用户ID"></el-table-column>
          <el-table-column prop="mobile" width="120" label="手机号"></el-table-column>
          <el-table-column prop="refRuleID" width="90" label="第三方券ID"></el-table-column>
          <el-table-column prop="refName" width="120" label="第三方券名称"></el-table-column>
          <el-table-column prop="refVCode" width="160" label="第三方券码"></el-table-column>

          <el-table-column label="券状态" width="120" prop="status">
            <template slot-scope="scope">
              <el-tag :type="orderStatusCssInit(scope.row.status)">{{
                scope.row.statusStr
              }}</el-tag>
            </template>
          </el-table-column>

          <el-table-column prop="plateNo" width="100" label="车牌号"></el-table-column>

          <el-table-column prop="createTime" width="160" label="创建时间">
            <template slot-scope="{ row }">
              <span>{{ row.createTime }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="updateTime" width="160" label="最后修改时间">
            <template slot-scope="{ row }">
              <span>{{ row.updateTime }}</span>
            </template>
          </el-table-column>

          <el-table-column prop="operation" width="120" label="操作">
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
import { GetCouponRecordList, GetCouponRecordLogs } from "@/api/jiatinghui-api";

export default {
  components: {
    customTable,
    customDateTime
  },
  data() {
    return {
      searchData: {
        name: "",
        refName: "",
        mobile: ""
      },
      statusTypeData: [
        { key: 0, value: "待发放" },
        { key: 1, value: "发放中" },
        { key: 2, value: "已发放" },
        { key: 3, value: "待核销" },
        { key: 4, value: "核销中" },
        { key: 5, value: "核销完成" },
        { key: 6, value: "核销失败" }
      ],
      formData: {},
      dialoglogVisible: false,
      logsData: []
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() { },
  methods: {
    getCouponRecordList: GetCouponRecordList,
    resetFun() {
      this.searchData.name = "";
      this.searchData.refName = "";
      this.searchData.mobile = "";
    },
    orderStatusInit(status) {
      if (status == 0) return "交易中";
      else if (status == 1) return "交易成功";
      else if (status == -1) return "交易失败";
      return "";
    },
    orderStatusCssInit(status) {
      if (status == 0) return "warning";
      else if (status == 2) return "";
      else if (status == 5) return "success";
      else if (status == 6) return "danger";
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
        .catch(() => { });
    },
    gotoEdit(id) {
      GetCouponRecordLogs({ id }).then(response => {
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
          if (item[0] == "pageIndex") {
            return item[0] + '=' + 0
          } else {
            return item[0] + '=' + item[1]
          }
        } else {
          return ''
        }
      })
      _resResult = _resResult.filter((item) => item)
      let parm = _resResult.join('&')
      window.location.href = `${process.env.VUE_APP_LOCAL}api/customv3/JiaTingHui/Coupon/downloadRecord?${parm}`
    },
  }
};
</script>

<style lang="scss" scoped></style>
