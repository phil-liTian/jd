<template>
  <div class="dashboard-page">
    <div class="dashboard-toolbar">
      <div class="dashboard-toolbar__left">
        <span class="dashboard-toolbar__title">引擎看板</span>
        <span class="dashboard-toolbar__sub">模型配置 · 识别观测 · 变更追踪</span>
      </div>
      <el-button :icon="Refresh" :loading="anyLoading" size="small" round @click="refreshAll">刷新</el-button>
    </div>
    <div class="dashboard-grid">
      <ConfigOverview ref="configRef" class="area area-1" :refresh-key="refreshKey" />
      <RecognitionStat ref="recogRef" class="area area-2" :refresh-key="refreshKey" />
      <RecentCalls ref="callsRef" class="area area-6" :refresh-key="refreshKey" @open-detail="openDetail" />
      <MallCoverage ref="coverageRef" class="area area-4" :refresh-key="refreshKey" />
      <ModelStat ref="modelRef" class="area area-5" :refresh-key="refreshKey" />
      <ChangeTimeline ref="timelineRef" class="area area-3" :refresh-key="refreshKey" />
    </div>
    <MetadataDetailDrawer v-model:visible="detailVisible" :summary="detailSummary" />
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue';
import { Refresh } from '@element-plus/icons-vue';
import ConfigOverview from './components/ConfigOverview.vue';
import RecognitionStat from './components/RecognitionStat.vue';
import ModelStat from './components/ModelStat.vue';
import ChangeTimeline from './components/ChangeTimeline.vue';
import MallCoverage from './components/MallCoverage.vue';
import RecentCalls from './components/RecentCalls.vue';
import MetadataDetailDrawer from '../metadata/components/MetadataDetailDrawer.vue';
import type { RecognitionCallVo } from '@/apis/model/dashboard';

defineOptions({ name: 'ModelDashboard' });
definePage({ name: 'ModelDashboard', meta: { title: '引擎看板' } });

const refreshKey = ref(0);
const anyLoading = ref(false);

const refreshAll = () => {
  refreshKey.value++;
};

// ---- 最近流水点订单号弹明细抽屉 ----
const detailVisible = ref(false);
const detailSummary = ref<RecognitionCallVo | null>(null);
const openDetail = (row: RecognitionCallVo) => {
  detailSummary.value = row;
  detailVisible.value = true;
};
</script>

<style scoped lang="scss">
.dashboard-page {
  display: flex;
  flex-direction: column;
  height: 100%;
  min-height: 0;
  padding: 8px 16px 12px;
  overflow: hidden;
  background: linear-gradient(180deg, #f5f7fb 0%, #eef2f8 100%);
}
.dashboard-toolbar {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 10px;
  flex-shrink: 0;
  &__left {
    display: flex;
    align-items: baseline;
    gap: 10px;
  }
  &__title {
    position: relative;
    padding-left: 10px;
    font-size: 16px;
    font-weight: 600;
    color: #1f2a44;
    &::before {
      content: '';
      position: absolute;
      left: 0;
      top: 50%;
      transform: translateY(-50%);
      width: 3px;
      height: 15px;
      border-radius: 2px;
      background: linear-gradient(180deg, #409eff, #1e40af);
    }
  }
  &__sub {
    font-size: 12px;
    color: #909399;
    letter-spacing: 0.2px;
  }
}
.dashboard-grid {
  flex: 1;
  display: grid;
  grid-template-columns: 1fr 1fr 1fr;
  grid-template-rows: 1fr 1fr;
  gap: 10px;
  min-height: 0;
}
// 网格布局（2 行 × 3 列）：
// row1：1=配置概览 2=识别观测 6=最近调用流水
// row2：4=商场覆盖 5=模型维度 3=变更时间线
.area-1 { grid-column: 1; grid-row: 1; }
.area-2 { grid-column: 2; grid-row: 1; }
.area-6 { grid-column: 3; grid-row: 1; }
.area-4 { grid-column: 1; grid-row: 2; }
.area-5 { grid-column: 2; grid-row: 2; }
.area-3 { grid-column: 3; grid-row: 2; }

// 面板公共样式（穿透到子组件 .panel 容器，避免每个组件重复定义）
:deep(.panel) {
  display: flex;
  flex-direction: column;
  background: #fff;
  border: 1px solid #eaeef5;
  border-radius: 10px;
  padding: 12px 14px;
  min-height: 0;
  overflow: hidden;
  box-shadow: 0 1px 2px rgba(30, 64, 175, 0.04), 0 4px 12px rgba(30, 64, 175, 0.04);
  transition: box-shadow 0.2s ease, border-color 0.2s ease;
  &:hover {
    border-color: #d6e2ff;
    box-shadow: 0 2px 6px rgba(30, 64, 175, 0.08), 0 8px 20px rgba(30, 64, 175, 0.06);
  }
}
:deep(.panel__head) {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 10px;
  padding-bottom: 8px;
  border-bottom: 1px solid #f2f5fa;
  flex-shrink: 0;
}
:deep(.panel__title) {
  position: relative;
  padding-left: 9px;
  font-size: 13px;
  font-weight: 600;
  color: #1f2a44;
  &::before {
    content: '';
    position: absolute;
    left: 0;
    top: 50%;
    transform: translateY(-50%);
    width: 3px;
    height: 12px;
    border-radius: 2px;
    background: #409eff;
  }
}
:deep(.panel__body) {
  flex: 1;
  min-height: 0;
}

@media (max-width: 1440px) {
  .dashboard-grid {
    grid-template-columns: 1fr 1fr 1fr;
  }
}

@media (prefers-reduced-motion: reduce) {
  :deep(.panel) {
    transition: none;
  }
}
</style>
