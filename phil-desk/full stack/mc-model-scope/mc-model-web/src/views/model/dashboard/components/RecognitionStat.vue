<template>
  <div class="panel recognition-stat">
    <div class="panel__head">
      <span class="panel__title">识别观测（近 {{ trendRange }} 天）</span>
      <el-radio-group v-model="trendRange" size="small" @change="onTrendChange">
        <el-radio-button :value="7">7天</el-radio-button>
        <el-radio-button :value="30">30天</el-radio-button>
      </el-radio-group>
    </div>
    <div v-loading="loading" class="panel__body recog-body">
      <!-- 左：趋势折线 -->
      <div class="recog-trend">
        <div class="sub-title">调用趋势</div>
        <TrendChart :points="data?.trend ?? []" />
      </div>
      <!-- 中：状态环形 -->
      <div class="recog-status">
        <div class="sub-title recog-status__title">状态占比</div>
        <StatusDonut :ratio="data?.statusRatio" />
        <div class="ratio-default">
          无订阅走默认：<b>{{ defaultRatioPct }}%</b>
        </div>
      </div>
      <!-- 右上：方案 Top10 -->
      <div class="recog-top recog-top--plan">
        <div class="sub-title">方案调用量 Top10</div>
        <div class="top-list">
          <div v-for="(item, i) in (data?.planTop10 ?? [])" :key="item.id" class="top-row">
            <span class="top-rank" :class="{ 'top-rank--top': i < 3 }">{{ i + 1 }}</span>
            <span class="top-name" :title="item.name || String(item.id)">{{ item.name || item.id }}</span>
            <span class="top-count">{{ item.count }}</span>
          </div>
          <el-empty v-if="!(data?.planTop10?.length)" description="无数据" :image-size="40" />
        </div>
      </div>
      <!-- 右下：错误码 Top10 -->
      <div class="recog-top recog-top--err">
        <div class="sub-title">失败错误码 Top10</div>
        <div class="top-list">
          <div v-for="(item, i) in (data?.errorCodeTop10 ?? [])" :key="item.key" class="top-row">
            <span class="top-rank top-rank--danger">{{ i + 1 }}</span>
            <span class="top-name" :title="item.keyDesc || item.key">{{ item.keyDesc || item.key }}</span>
            <span class="top-count">{{ item.count }}</span>
          </div>
          <el-empty v-if="!(data?.errorCodeTop10?.length)" description="无失败" :image-size="40" />
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, watch, onMounted } from 'vue';
import { dashboardRecognitionStat } from '@/apis/model/dashboard';
import type { RecognitionStatVo } from '@/apis/model/dashboard';
import TrendChart from './TrendChart.vue';
import StatusDonut from './StatusDonut.vue';

defineOptions({ name: 'DashboardRecognitionStat' });

const props = defineProps<{ refreshKey: number }>();

const loading = ref(false);
const data = ref<RecognitionStatVo | null>(null);
const trendRange = ref(7);

const defaultRatioPct = computed(() => {
  const r = data.value?.defaultPlanCallRatio ?? 0;
  return (r * 100).toFixed(1);
});

const fetch = async () => {
  loading.value = true;
  try {
    data.value = await dashboardRecognitionStat(trendRange.value);
  } finally {
    loading.value = false;
  }
};

const onTrendChange = () => { fetch(); };

watch(() => props.refreshKey, () => { fetch(); });
onMounted(() => { fetch(); });
</script>

<style scoped lang="scss">
.recognition-stat {
  display: flex;
  flex-direction: column;
}
.recog-body {
  display: grid;
  grid-template-columns: repeat(2, 1fr);
  grid-template-rows: 1fr 1fr;
  gap: 1px;
  flex: 1;
  min-height: 0;
  background: #eef1f6;
  border: 1px solid #eef1f6;
  border-radius: 8px;
  overflow: hidden;
  & > * {
    background: #fff;
    padding: 8px 10px;
  }
}
.recog-trend {
  display: flex;
  flex-direction: column;
  min-height: 0;
}
.recog-status {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  &__title {
    align-self: stretch;
    text-align: center;
  }
}
.recog-top {
  display: flex;
  flex-direction: column;
  min-height: 0;
}
.sub-title {
  font-size: 12px;
  color: #909399;
  margin-bottom: 4px;
}
.top-list {
  flex: 1;
  overflow-y: auto;
  min-height: 0;
  &::-webkit-scrollbar { width: 4px; }
  &::-webkit-scrollbar-thumb { background: #dcdfe6; border-radius: 2px; }
}
.top-row {
  display: flex;
  align-items: center;
  gap: 6px;
  padding: 3px 6px;
  border-radius: 4px;
  font-size: 12px;
  transition: background 0.15s ease;
  &:hover {
    background: #f4f6fa;
  }
}
.top-rank {
  width: 17px;
  height: 17px;
  border-radius: 4px;
  background: #f4f4f5;
  color: #909399;
  text-align: center;
  line-height: 17px;
  font-size: 11px;
  font-weight: 600;
  flex-shrink: 0;
  transition: all 0.15s ease;
  &--top { background: linear-gradient(135deg, #409eff, #1e40af); color: #fff; }
  &--danger { background: #fef0f0; color: #f56c6c; }
}
.top-name {
  flex: 1;
  min-width: 0;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
  color: #303133;
}
.top-count {
  font-weight: 600;
  color: #1f2a44;
  font-variant-numeric: tabular-nums;
}
.ratio-default {
  margin-top: 4px;
  padding: 4px 10px;
  font-size: 11px;
  color: #606266;
  background: #fdf6ec;
  border-radius: 4px;
  text-align: center;
  white-space: nowrap;
  b { color: #e6a23c; font-variant-numeric: tabular-nums; }
}
</style>
