<template>
  <div class="trend-chart" :class="{ 'is-empty': !points.length }">
    <div v-if="points.length" class="trend-canvas" @mouseleave="onLeave">
      <svg class="trend-svg" :viewBox="`0 0 ${W} ${H}`" preserveAspectRatio="none">
        <!-- Y 网格线 -->
        <line v-for="g in gridLines" :key="'g' + g" :x1="PAD_L" :x2="W - PAD_R" :y1="g" :y2="g" stroke="#eef1f6" stroke-width="1" />
        <!-- 总量面积 -->
        <path v-if="areaPath" :d="areaPath" fill="url(#trendAreaFill)" />
        <defs>
          <linearGradient id="trendAreaFill" x1="0" y1="0" x2="0" y2="1">
            <stop offset="0%" stop-color="rgba(64,158,255,0.18)" />
            <stop offset="100%" stop-color="rgba(64,158,255,0.01)" />
          </linearGradient>
        </defs>
        <!-- 总量折线 -->
        <polyline :points="totalLine" fill="none" stroke="#409eff" stroke-width="1.8" stroke-linejoin="round" stroke-linecap="round" />
        <!-- 成功折线 -->
        <polyline :points="successLine" fill="none" stroke="#67c23a" stroke-width="1.3" stroke-linejoin="round" />
        <!-- 失败折线 -->
        <polyline :points="failedLine" fill="none" stroke="#f56c6c" stroke-width="1.3" stroke-linejoin="round" />
        <!-- hover 游标线 -->
        <line v-if="hoverIdx >= 0" :x1="xAt(hoverIdx)" :x2="xAt(hoverIdx)" :y1="PAD_T" :y2="H - PAD_B" stroke="#c0c4cc" stroke-width="1" stroke-dasharray="2 2" />
        <!-- 数据点 -->
        <circle v-for="(p, i) in points" :key="'c' + i" :cx="xAt(i)" :cy="yAt(p.total)" :r="hoverIdx === i ? 3 : 1.8" :fill="hoverIdx === i ? '#fff' : '#409eff'" :stroke="'#409eff'" :stroke-width="hoverIdx === i ? 1.6 : 0" />
      </svg>
      <!-- hover 命中区 -->
      <div class="trend-hover" @mousemove="onMove">
        <div v-for="(_p, i) in points" :key="'h' + i" class="trend-hit" @mouseenter="onEnter(i)" />
      </div>
      <!-- tooltip -->
      <div v-if="hoverIdx >= 0" class="trend-tip" :style="tipStyle">
        <div class="trend-tip__date">{{ points[hoverIdx]?.date }}</div>
        <div class="trend-tip__row"><i class="lg lg--total" />总量<b>{{ points[hoverIdx]?.total ?? 0 }}</b></div>
        <div class="trend-tip__row"><i class="lg lg--success" />成功<b>{{ points[hoverIdx]?.success ?? 0 }}</b></div>
        <div class="trend-tip__row"><i class="lg lg--failed" />失败<b>{{ points[hoverIdx]?.failed ?? 0 }}</b></div>
      </div>
    </div>
    <div v-else class="trend-empty"><el-empty description="无趋势数据" :image-size="50" /></div>
    <div v-if="points.length" class="trend-axis">
      <span>{{ points[0]?.date?.slice(5) }}</span>
      <span class="trend-legend">
        <i class="lg lg--total" />总量
        <i class="lg lg--success" />成功
        <i class="lg lg--failed" />失败
      </span>
      <span>{{ points[points.length - 1]?.date?.slice(5) }}</span>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed, ref } from 'vue';
import type { TrendPointVo } from '@/apis/model/dashboard';

defineOptions({ name: 'DashboardTrendChart' });

const props = withDefaults(defineProps<{ points: TrendPointVo[] }>(), { points: () => [] });

const W = 320;
const H = 120;
const PAD_L = 4;
const PAD_R = 4;
const PAD_T = 6;
const PAD_B = 6;

const maxVal = computed(() => {
  if (!props.points.length) return 1;
  const m = Math.max(...props.points.map(p => p.total || 0));
  return m > 0 ? m : 1;
});

const stepX = computed(() => {
  const n = props.points.length;
  return n > 1 ? (W - PAD_L - PAD_R) / (n - 1) : 0;
});

const xAt = (i: number) => PAD_L + i * stepX.value;
const yAt = (v: number) => H - PAD_B - ((v / maxVal.value) * (H - PAD_T - PAD_B));

const toLine = (key: keyof TrendPointVo) =>
  props.points.map((p, i) => `${xAt(i)},${yAt(p[key] as number)}`).join(' ');

const totalLine = computed(() => toLine('total'));
const successLine = computed(() => toLine('success'));
const failedLine = computed(() => toLine('failed'));

const areaPath = computed(() => {
  if (!props.points.length) return '';
  const top = props.points.map((p, i) => `${xAt(i)},${yAt(p.total)}`).join(' L ');
  return `M ${PAD_L},${H - PAD_B} L ${top} L ${W - PAD_R},${H - PAD_B} Z`;
});

const gridLines = computed(() => {
  const ys: number[] = [];
  for (let i = 1; i <= 3; i++) {
    ys.push(PAD_T + ((H - PAD_T - PAD_B) * i) / 4);
  }
  return ys;
});

const hoverIdx = ref(-1);
const onEnter = (i: number) => { hoverIdx.value = i; };
const onLeave = () => { hoverIdx.value = -1; };
const onMove = (e: MouseEvent) => {
  // 命中区 div 已通过 mouseenter 设置 hoverIdx，此处保留以触发更新
  void e;
};

const tipStyle = computed(() => {
  if (hoverIdx.value < 0) return {};
  const ratio = props.points.length > 1 ? hoverIdx.value / (props.points.length - 1) : 0;
  return { left: `${Math.min(Math.max(ratio * 100, 18), 82)}%` };
});
</script>

<style scoped lang="scss">
.trend-chart {
  flex: 1;
  display: flex;
  flex-direction: column;
  min-height: 0;
}
.trend-canvas {
  position: relative;
  flex: 1;
  min-height: 0;
}
.trend-svg {
  width: 100%;
  height: 100%;
}
.trend-hover {
  position: absolute;
  inset: 0;
  display: flex;
}
.trend-hit {
  flex: 1;
  height: 100%;
}
.trend-tip {
  position: absolute;
  top: 4px;
  transform: translateX(-50%);
  z-index: 2;
  min-width: 96px;
  padding: 6px 8px;
  background: rgba(31, 42, 68, 0.92);
  border-radius: 6px;
  font-size: 11px;
  color: #fff;
  pointer-events: none;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.2);
  &__date {
    font-size: 11px;
    font-weight: 600;
    margin-bottom: 3px;
    opacity: 0.85;
  }
  &__row {
    display: flex;
    align-items: center;
    gap: 4px;
    line-height: 1.5;
    b {
      margin-left: auto;
      font-variant-numeric: tabular-nums;
      font-weight: 600;
    }
  }
}
.trend-empty {
  flex: 1;
  display: flex;
  align-items: center;
  justify-content: center;
}
.trend-axis {
  display: flex;
  justify-content: space-between;
  align-items: center;
  font-size: 10px;
  color: #909399;
  margin-top: 2px;
}
.trend-legend {
  display: inline-flex;
  align-items: center;
  gap: 4px;
  font-size: 10px;
}
.lg {
  display: inline-block;
  width: 8px;
  height: 2px;
  margin: 0 2px 0 6px;
  border-radius: 1px;
  &--total { background: #409eff; }
  &--success { background: #67c23a; }
  &--failed { background: #f56c6c; }
}
.trend-tip__row .lg {
  width: 7px;
  height: 7px;
  border-radius: 50%;
  margin-left: 0;
  &--total { background: #409eff; }
  &--success { background: #67c23a; }
  &--failed { background: #f56c6c; }
}
</style>
