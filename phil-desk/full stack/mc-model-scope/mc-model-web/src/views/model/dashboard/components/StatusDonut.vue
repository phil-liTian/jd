<template>
  <div class="status-donut">
    <div class="donut-ring">
      <svg class="donut-svg" viewBox="0 0 36 36">
        <!-- 底环 -->
        <circle cx="18" cy="18" r="15.9" fill="none" stroke="#f0f2f5" stroke-width="4.2" />
        <!-- 成功弧 -->
        <circle v-if="successArc.len > 0" cx="18" cy="18" r="15.9" fill="none" stroke="#67c23a"
          stroke-width="4.2" :stroke-dasharray="`${successArc.len} ${100 - successArc.len}`"
          stroke-dashoffset="25" transform="rotate(-90 18 18)" stroke-linecap="round"
          :class="{ 'arc-active': hoverKey === 'success' }" />
        <!-- 失败弧 -->
        <circle v-if="failedArc.len > 0" cx="18" cy="18" r="15.9" fill="none" stroke="#f56c6c"
          stroke-width="4.2" :stroke-dasharray="`${failedArc.len} ${100 - failedArc.len}`"
          :stroke-dashoffset="25 - successArc.len" transform="rotate(-90 18 18)"
          :class="{ 'arc-active': hoverKey === 'failed' }" />
        <!-- 部分成功弧 -->
        <circle v-if="partialArc.len > 0" cx="18" cy="18" r="15.9" fill="none" stroke="#e6a23c"
          stroke-width="4.2" :stroke-dasharray="`${partialArc.len} ${100 - partialArc.len}`"
          :stroke-dashoffset="25 - successArc.len - failedArc.len" transform="rotate(-90 18 18)"
          :class="{ 'arc-active': hoverKey === 'partial' }" />
        <text x="18" y="17.2" text-anchor="middle" class="donut-num">{{ ratio?.total ?? 0 }}</text>
        <text x="18" y="22.5" text-anchor="middle" class="donut-label">总数</text>
      </svg>
    </div>
    <div class="donut-legend">
      <span class="lg-row" :class="{ 'lg-row--active': hoverKey === 'success' }" @mouseenter="hoverKey = 'success'" @mouseleave="hoverKey = ''">
        <i class="lg lg--success" />成功<b>{{ ratio?.success ?? 0 }}</b>
      </span>
      <span class="lg-row" :class="{ 'lg-row--active': hoverKey === 'partial' }" @mouseenter="hoverKey = 'partial'" @mouseleave="hoverKey = ''">
        <i class="lg lg--partial" />部分<b>{{ ratio?.partial ?? 0 }}</b>
      </span>
      <span class="lg-row" :class="{ 'lg-row--active': hoverKey === 'failed' }" @mouseenter="hoverKey = 'failed'" @mouseleave="hoverKey = ''">
        <i class="lg lg--failed" />失败<b>{{ ratio?.failed ?? 0 }}</b>
      </span>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed, ref } from 'vue';
import type { StatusRatioVo } from '@/apis/model/dashboard';

defineOptions({ name: 'DashboardStatusDonut' });

const props = defineProps<{ ratio?: StatusRatioVo | null }>();

const pct = (v: number) => {
  const total = props.ratio?.total ?? 0;
  if (total <= 0) return 0;
  return (v / total) * 100;
};

const successArc = computed(() => ({ len: pct(props.ratio?.success ?? 0) }));
const failedArc = computed(() => ({ len: pct(props.ratio?.failed ?? 0) }));
const partialArc = computed(() => ({ len: pct(props.ratio?.partial ?? 0) }));

const hoverKey = ref('');
</script>

<style scoped lang="scss">
.status-donut {
  flex: 1;
  display: flex;
  flex-direction: row;
  align-items: center;
  justify-content: center;
  gap: 10px;
  min-height: 0;
}
.donut-ring {
  position: relative;
  width: 104px;
  height: 104px;
  flex-shrink: 0;
  display: flex;
  align-items: center;
  justify-content: center;
}
.donut-svg {
  width: 104px;
  height: 104px;
  circle {
    transition: stroke-width 0.2s ease, opacity 0.2s ease;
  }
  .arc-active {
    stroke-width: 5.2;
  }
}
// 有 hover 时非激活弧淡化
.status-donut:hover .donut-svg circle:not(.arc-active):not([stroke='#f0f2f5']) {
  opacity: 0.35;
}
.donut-num {
  font-size: 8px;
  fill: #1f2a44;
  font-weight: 700;
}
.donut-label {
  font-size: 3.5px;
  fill: #909399;
}
.donut-legend {
  display: flex;
  flex-direction: column;
  gap: 2px;
  font-size: 12px;
  color: #606266;
}
.lg-row {
  display: flex;
  align-items: center;
  gap: 5px;
  padding: 2px 8px;
  border-radius: 4px;
  cursor: default;
  transition: background 0.15s ease;
  b {
    margin-left: auto;
    font-variant-numeric: tabular-nums;
    color: #1f2a44;
    font-weight: 600;
  }
  &--active {
    background: #f4f6fa;
  }
}
.lg {
  display: inline-block;
  width: 8px;
  height: 8px;
  border-radius: 50%;
  &--success { background: #67c23a; }
  &--partial { background: #e6a23c; }
  &--failed { background: #f56c6c; }
}
</style>
