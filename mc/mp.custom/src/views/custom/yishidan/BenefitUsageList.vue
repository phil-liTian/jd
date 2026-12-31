<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>

      <customTable ref="customTab" v-model="searchData" :SearchFun="getDataList">
        <template #SearchContent>
          <el-form ref="form" label-width="120px" size="large">
            <el-row>
              <el-col :span="6">
                <el-form-item label="会员卡号：">
                  <el-input placeholder="请输入" v-model="searchData.cardNo" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="用户ID：">
                  <el-input placeholder="请输入" v-model="searchData.userId" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="用户手机号：">
                  <el-input placeholder="请输入" v-model="searchData.mobile" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="权益核销时间：">
                  <custom-date-time ref="custombeginEnd" v-model="searchData" beginKey="timeStart"
                    endKey="timeEnd"></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" v-if="checkPermission('TJYSD_Promotion_Usage_Record_Export')" @click="Export()" type="primary">导出</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="cardNo" label="会员卡号"></el-table-column>
          <el-table-column prop="cardTitle" label="会员卡级"></el-table-column>
          <el-table-column prop="userId" label="用户ID"></el-table-column>
          <el-table-column prop="userName" label="用户名称"></el-table-column>
          <el-table-column prop="mobile" label="用户手机号"></el-table-column>
          <el-table-column prop="discountAmount" label="权益优惠金额 (元)">
            <template slot-scope="{ row }">
              <span>{{ row.discountAmount || '-' }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="usageTime" label="权益核销时间">
            <template slot-scope="{ row }">
              <span>{{ row.usageTime || '-' }}</span>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>
  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import moment from "moment";

import {
  GetMemberUsageRecordList,
  ExportMemberUsageRecordListV2
} from "@/api/yishidan-api";

export default {
  components: {
    customTable,
    customDateTime
  },
  data() {
    return {
      searchData: {
        cardNo: "",
        userId: "",
        mobile: "",
        timeStart: moment(new Date()).add('month', -1).add('day', 1).format('YYYY-MM-DD 00:00:00'),
        timeEnd: moment(new Date()).format('YYYY-MM-DD 23:59:59'),
      },
      dateRange: []
    };
  },
  mounted() {
    // 初始化数据
  },
  methods: {
    // 获取权益使用记录列表
    getDataList(params) {
      // 合并搜索条件
      const searchParams = {
        ...params,
        ...this.searchData
      };
      return GetMemberUsageRecordList(searchParams);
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
      window.location.href = `${process.env.VUE_APP_LOCAL}api/customv3/TianJinYiShiDan/ExportMemberUsageRecordList?${parm}`;
    },
  }
};
</script>

<style lang="scss" scoped>
// 保持原有样式结构
</style>