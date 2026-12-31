<template>

    <!-- 搜索表单 -->
    <el-card class="search-card">
      <template #header>
        <span class="card-title">查询</span>
      </template>
      <el-form :model="searchForm" label-width="120px">
        <el-row :gutter="20">
          <el-col :span="8">
            <el-form-item label="开始时间">
              <el-date-picker
                v-model="searchForm.StartTime"
                type="date"
                placeholder="开始时间"
                value-format="YYYY-MM-DD"
                style="width: 100%"
                clearable
              />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="结束时间">
              <el-date-picker
                v-model="searchForm.EndTime"
                type="date"
                placeholder="结束时间"
                value-format="YYYY-MM-DD"
                style="width: 100%"
                clearable
              />
            </el-form-item>
          </el-col>
        </el-row>
        <div style="text-align: right; margin-top: 10px;">
          <el-button type="primary" :icon="Search" @click="handleSearch" :loading="loading">查询</el-button>
          <el-button :icon="RefreshLeft" @click="handleReset">重置</el-button>
        </div>
      </el-form>
    </el-card>

    <!-- 统计数据显示 -->
    <el-card v-if="reportData" class="report-card">
      <template #header>
        <span class="card-title">订单概览</span>
        <span style="font-size:13px;color:#909399;margin-left:12px">（统计所有符合条件的数据，非当前页）</span>
      </template>
      <div class="report-content">
        <el-row :gutter="20">
          <el-col :span="18">
            <el-card class="stat-card">
              <div class="stat-row">
                <div class="stat-item">
                  <label class="stat-label">下单人数</label>
                  <span class="stat-value">{{ reportData?.ShopReportDomain?.OrderReport?.OrderUIDCount || 0 }}</span>
                </div>
                <div class="stat-item">
                  <label class="stat-label">下单笔数</label>
                  <span class="stat-value">{{ reportData?.ShopReportDomain?.OrderReport?.OrderCount || 0 }}</span>
                </div>
                <div class="stat-item">
                  <label class="stat-label">下单金额</label>
                  <span class="stat-value">{{ reportData?.ShopReportDomain?.OrderReport?.OrderTotalPrice || 0 }}</span>
                </div>
              </div>
              <div class="stat-row">
                <div class="stat-item">
                  <label class="stat-label">付款人数</label>
                  <span class="stat-value">{{ reportData?.ShopReportDomain?.OrderReport?.OrderPayUIDCount || 0 }}</span>
                </div>
                <div class="stat-item">
                  <label class="stat-label">付款笔数</label>
                  <span class="stat-value">{{ reportData?.ShopReportDomain?.OrderReport?.OrderPayCount || 0 }}</span>
                </div>
                <div class="stat-item">
                  <label class="stat-label">付款金额</label>
                  <span class="stat-value">{{ reportData?.ShopReportDomain?.OrderReport?.OrderPayTotalPrice || 0 }}</span>
                </div>
              </div>
            </el-card>
          </el-col>
          <el-col :span="8">
            <el-card class="stat-card percent-card">
              <div class="percent-content">
                <label class="percent-label">付款转换率</label>
                <span class="percent-value">{{ reportData?.ShopReportDomain?.OrderReport?.Percent || 0 }}%</span>
              </div>
            </el-card>
          </el-col>
        </el-row>
      </div>
    </el-card>
</template>

<script setup lang="ts">
defineOptions({ name: 'MallSummaryReportIndex' });

import { ref, reactive, onMounted, computed } from 'vue';
import { ElMessage } from 'element-plus';
import { Search, Refresh, RefreshLeft, Edit, Download, Delete, View, Plus, CopyDocument, Setting, Upload } from '@element-plus/icons-vue';
import { MallSummaryReportOrderDatasAPI } from './api';
import type { ReportSearchParams } from './etypes';
import store from '@/store';

const mallId = computed(() => store.getters.mallId);

const loading = ref(false);
const reportData = ref<any>(null);

const searchForm = reactive<ReportSearchParams>({
  MallID: mallId.value,
  StartTime: '',
  EndTime: ''
});

onMounted(() => {
  searchForm.MallID = mallId.value;
  handleSearch();
});

const handleSearch = async () => {
  loading.value = true;
  searchForm.MallID = mallId.value;
  
  try {
    const res: any = await MallSummaryReportOrderDatasAPI(searchForm);
    if (res.Code === 1) {
      reportData.value = res.Data || null;
    } else {
      ElMessage.error(res.Message || '获取统计数据失败');
      reportData.value = null;
    }
  } catch (error) {
    ElMessage.error('获取统计数据失败');
    reportData.value = null;
  } finally {
    loading.value = false;
  }
};

const handleReset = () => {
  searchForm.StartTime = '';
  searchForm.EndTime = '';
  handleSearch();
};
</script>

<style scoped>
.app-container {
  padding: 20px;
}

.search-card,
.report-card {
  margin-bottom: 20px;
}

.card-title {
  font-size: 16px;
  font-weight: bold;
}

.report-content {
  padding: 10px 0;
}

.stat-card {
  border-radius: 8px;
}

.stat-row {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
}

.stat-row:last-child {
  margin-bottom: 0;
}

.stat-item {
  display: flex;
  align-items: center;
  gap: 8px;
}

.stat-label {
  font-size: 14px;
  color: #606266;
  white-space: nowrap;
}

.stat-value {
  font-size: 16px;
  font-weight: 600;
  color: #303133;
}

.percent-card {
  display: flex;
  align-items: center;
  justify-content: center;
  height: 100%;
}

.percent-content {
  text-align: center;
}

.percent-label {
  display: block;
  font-size: 16px;
  color: #606266;
  margin-bottom: 10px;
}

.percent-value {
  font-size: 32px;
  font-weight: 700;
  color: #67C23A;
}
</style>