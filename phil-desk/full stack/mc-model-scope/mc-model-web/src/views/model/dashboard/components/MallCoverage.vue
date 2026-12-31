<template>
  <div class="panel mall-coverage">
    <div class="panel__head">
      <span class="panel__title">商场覆盖</span>
      <el-tag v-if="loading" type="info" size="small" effect="plain">加载中</el-tag>
    </div>
    <div v-loading="loading" class="panel__body coverage-body">
      <div class="coverage-cards">
        <div class="cov-card cov-card--sub">
          <div class="cov-card__label">已订阅商场</div>
          <div class="cov-card__value">{{ data?.subscribedMallCount ?? '-' }}</div>
        </div>
        <div class="cov-card cov-card--active">
          <div class="cov-card__label">近 7 天活跃商场</div>
          <div class="cov-card__value">{{ data?.activeMall7d ?? '-' }}</div>
        </div>
      </div>
      <div class="coverage-top">
        <div class="sub-title">方案覆盖商场数 Top10</div>
        <div class="top-list">
          <div v-for="(item, i) in (data?.planCoverageTop10 ?? [])" :key="item.id" class="top-row">
            <span class="top-rank" :class="{ 'top-rank--top': i < 3 }">{{ i + 1 }}</span>
            <span class="top-name" :title="item.name || String(item.id)">{{ item.name || item.id }}</span>
            <div class="top-bar">
              <div class="top-bar__fill" :style="{ width: barWidth(item.count) }" />
            </div>
            <span class="top-count">{{ item.count }}</span>
          </div>
          <el-empty v-if="!(data?.planCoverageTop10?.length)" description="无数据" :image-size="40" />
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, watch, onMounted } from 'vue';
import { dashboardMallCoverage } from '@/apis/model/dashboard';
import type { MallCoverageVo } from '@/apis/model/dashboard';

defineOptions({ name: 'DashboardMallCoverage' });

const props = defineProps<{ refreshKey: number }>();

const loading = ref(false);
const data = ref<MallCoverageVo | null>(null);

const maxCount = computed(() => {
  const list = data.value?.planCoverageTop10 ?? [];
  return list.length ? Math.max(...list.map(i => i.count)) : 1;
});

const barWidth = (count: number) => `${Math.max(4, (count / maxCount.value) * 100)}%`;

const fetch = async () => {
  loading.value = true;
  try {
    data.value = await dashboardMallCoverage();
  } finally {
    loading.value = false;
  }
};

watch(() => props.refreshKey, () => { fetch(); });
onMounted(() => { fetch(); });
</script>

<style scoped lang="scss">
.mall-coverage {
  display: flex;
  flex-direction: column;
}
.coverage-body {
  display: flex;
  flex-direction: column;
  gap: 8px;
  flex: 1;
  min-height: 0;
}
.coverage-cards {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 8px;
}
.cov-card {
  position: relative;
  padding: 10px 12px;
  border-radius: 8px;
  background: #f7f9fc;
  border: 1px solid #eaeef5;
  overflow: hidden;
  transition: border-color 0.2s ease, background 0.2s ease, transform 0.15s ease;
  &::before {
    content: '';
    position: absolute;
    left: 0;
    top: 8px;
    bottom: 8px;
    width: 3px;
    border-radius: 0 2px 2px 0;
    opacity: 0.7;
  }
  &:hover {
    background: #fff;
    transform: translateY(-1px);
  }
  &--sub {
    &::before { background: #409eff; }
    &:hover { border-color: #d6e2ff; }
  }
  &--active {
    &::before { background: #67c23a; }
    &:hover { border-color: #c2e7b0; }
  }
  &__label {
    font-size: 12px;
    color: #909399;
    margin-bottom: 2px;
  }
  &__value {
    font-size: 26px;
    font-weight: 700;
    color: #1f2a44;
    line-height: 1.3;
    font-variant-numeric: tabular-nums;
    letter-spacing: -0.3px;
  }
  &--sub .cov-card__value { color: #409eff; }
  &--active .cov-card__value { color: #67c23a; }
}
.coverage-top {
  flex: 1;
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
}
.top-name {
  width: 80px;
  flex-shrink: 0;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
  color: #303133;
}
.top-bar {
  flex: 1;
  height: 7px;
  background: #f4f4f5;
  border-radius: 4px;
  overflow: hidden;
  min-width: 0;
  &__fill {
    height: 100%;
    background: linear-gradient(90deg, #409eff, #79bbff);
    border-radius: 4px;
    transition: width 0.4s cubic-bezier(0.16, 1, 0.3, 1);
  }
}
.top-count {
  width: 32px;
  text-align: right;
  font-weight: 600;
  color: #1f2a44;
  flex-shrink: 0;
  font-variant-numeric: tabular-nums;
}

@media (prefers-reduced-motion: reduce) {
  .cov-card,
  .top-row,
  .top-rank,
  .top-bar__fill {
    transition: none;
  }
}
</style>
