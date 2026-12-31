<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>
          {{ this.$route.meta.title }}
        </h1>
      </div>
      <customTable
        ref="customTab"
        v-model="searchData"
        :SearchFun="exchangeOrderList"
        :ResetFun="resetFun"
      >
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="6">
                <el-form-item label="权益配置编号">
                  <el-input
                    placeholder="请输入权益配置编号"
                    v-model="searchData.settingNo"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="权益配置名称">
                  <el-input
                    placeholder="请输入权益配置名称"
                    v-model="searchData.settingName"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="订单号">
                  <el-input
                    placeholder="请输入订单号"
                    v-model="searchData.orderNo"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="退款单号">
                  <el-input
                    placeholder="请输入退款单号"
                    v-model="searchData.refundOrderNo"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="手机号">
                  <el-input
                    placeholder="请输入手机号"
                    v-model="searchData.mobile"
                    clearable
                  ></el-input> </el-form-item
              ></el-col>
              <el-col :span="6">
                <el-form-item label="所属项目">
                  <el-select
                    v-model="searchData.mallCode"
                    clearable
                    placeholder="请选择所属项目"
                    style="width: 100%"
                  >
                    <el-option
                      v-for="item in memberLevels"
                      :key="item.relatedMallCode"
                      :value="item.relatedMallCode"
                      :label="item.relatedMallName"
                    ></el-option>
                  </el-select> </el-form-item
              ></el-col>
              <el-col :span="6">
                <el-form-item label="兑券分类">
                  <el-cascader
                    style="width:100% !important;"
                    v-model="searchData.categorys"
                    :options="categoryList"
                    :props="{ checkStrictly: true, value: 'id', label: 'label' }"
                    clearable
                  >
                  </el-cascader>
                </el-form-item>
              </el-col>

              <!-- <el-col :span="8">
                <el-form-item label="退单时间">
                  <custom-date-time
                    ref="exchangeTimeEnd"
                    v-model="searchData"
                    beginKey="exchangeStartTime"
                    endKey="exchangeEndTime"
                  ></custom-date-time>
                </el-form-item>
              </el-col> -->

              <!-- <el-col :span="6">
                <el-form-item label="兑换状态" >
                  <el-select v-model="searchData.show" style="width:100% !important;" placeholder="请选择" clearable>
                    <el-option label="兑换成功" :value="1"></el-option>
                    <el-option label="兑换失败" :value="-1"></el-option>
                  </el-select> </el-form-item
              ></el-col> -->
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="Export()" type="primary">导出</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="orderNo" width="120" label="订单编号"></el-table-column>
          <el-table-column prop="refundOrderNo" width="120" label="退单编号"></el-table-column>
          <el-table-column prop="settingNo" width="120" label="权益配置编号"></el-table-column>
          <el-table-column prop="settingName" width="120" label="权益配置名称"></el-table-column>
          <el-table-column prop="categoryName" width="120" label="一级分类"></el-table-column>
          <el-table-column prop="subCategoryName" width="120" label="二级分类"></el-table-column>
          <el-table-column prop="mobile" width="90" label="会员手机号"></el-table-column>
          <el-table-column prop="cardTypeName" width="100" label="会员卡级"></el-table-column>
          <el-table-column prop="relatedName" width="120" label="所属项目"></el-table-column>
          <el-table-column prop="exchangeCount" width="80" label="退单数量"></el-table-column>
          <el-table-column prop="exchangeTime" width="160" label="退单时间"></el-table-column>
          <el-table-column prop="bonus" width="80" label="退还积分"></el-table-column>
          <el-table-column prop="exchangeStatusName" label="退还状态"></el-table-column>
          <el-table-column prop="remark" width="120" label="说明"></el-table-column>
        </template>
      </customTable>
    </div>
  </div>
</template>
<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";

import { mapGetters } from "vuex";
import {
  ExchangeRefundOrderList,
  ExportExchangeRefundOrderList,
  MemberSpLevels,
  CategoryList
} from "@/api/taikoo-api";

export default {
  components: {
    customTable,
    customDateTime
  },
  data() {
    return {
      searchData: {
        categorys: [],
        settingNo: null,
        mallCode: null
      },
      categoryList: [],
      memberLevels: []
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  async mounted() {
    this.searchData.settingNo = this.$route.query.settingNo || "";
    let category_res = await CategoryList({});
    this.categoryList = category_res.d.data;
    let level_res = await MemberSpLevels({ subCategoryId: 0 });
    this.memberLevels = level_res.d.data;
  },
  methods: {
    exchangeOrderList: ExchangeRefundOrderList,
    Export() {
      ExportExchangeRefundOrderList(this.searchData).then(res => {
        if (res.d && res.d.bizCode==1) {
          this.$confirm("导出成功是否到下载中心下载?", "提示", {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "warning"
          })
            .then(() => {
              let gourl = `${process.env.VUE_APP_DownloadCenter}?mallID=${this.mallId}`;
              window.open(gourl);
            })
            .catch(() => {});
        } else {
          this.$message.error(res.d.msg);
        }
      });
    },
    resetFun() {
      this.searchData = {
        settingNo: null
      };
    }
  }
};
</script>
<style lang="scss" scoped></style>
