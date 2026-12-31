<template>
  <el-card  >
    <h3>查询</h3>
    <el-divider />
    <el-form ref="formRef" :inline="true">
      <el-form-item label="时间范围：">
        <el-date-picker
          v-model="dateRange"
          type="daterange"
          range-separator="至"
          start-placeholder="开始时间"
          end-placeholder="结束时间"
          value-format="YYYY-MM-DD"
          style="width: 400px"
        />
      </el-form-item>

      <el-form-item>
        <el-button type="primary" :icon="Search" @click="handleSearch">查询</el-button>
        <el-button :icon="RefreshLeft" @click="handleRefresh">刷新</el-button>
      </el-form-item>
    </el-form>

    <el-divider></el-divider>

    <div class="table-container">
      <div v-if="loading" v-loading="loading" element-loading-text="加载中..." style="min-height: 200px;"></div>
      <div v-else>
        <el-tabs v-model="activeTab">
          <el-tab-pane label="店铺汇总报表" name="ShopSummary">
            <ShopSummaryReportComponent :date-range="dateRange" :refresh="loadTableData" />
          </el-tab-pane>
          <el-tab-pane label="订单数据" name="OrderDatas">
            <OrderDatasComponent :date-range="dateRange" :refresh="loadTableData" />
          </el-tab-pane>
        </el-tabs>
      </div>
    </div>
  </el-card>
</template>

<script lang="ts" setup>
import { ref, reactive } from 'vue'
import { ElMessage } from 'element-plus'
import { getShopSummaryReportAPI, getOrderDatasAPI } from './api'
import type { ShopSummaryReportSearch, ShopSummaryReportModel, OrderDatasResponse } from './etypes'
import ShopSummaryReportComponent from './components/ShopSummaryReport.vue'
import OrderDatasComponent from './components/OrderDatas.vue'

const formRef = ref()
const dateRange = ref<[string, string]>(['', ''])
const activeTab = ref('ShopSummary')
const loading = ref(false)

const handleSearch = () => {
  activeTab.value = 'ShopSummary'
  loadTableData()
}

const handleRefresh = () => {
  loadTableData()
}

const loadTableData = () => {
  ElMessage.info('店铺汇总报表功能（需进一步开发）')
}
</script>

<style lang="scss" scoped>
</style>
