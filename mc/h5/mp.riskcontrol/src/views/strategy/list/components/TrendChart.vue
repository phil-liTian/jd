<template>
  <div ref="chartRef" class="trend-chart"></div>
</template>

<script setup lang="ts">
  import { ref, onMounted, onUnmounted, watch } from 'vue';
  import * as echarts from 'echarts/core';
  import { LineChart } from 'echarts/charts';
  import type { LineSeriesOption } from 'echarts/charts';
  import { GridComponent, TooltipComponent, LegendComponent, MarkPointComponent } from 'echarts/components';
  import type {
    GridComponentOption,
    TooltipComponentOption,
    LegendComponentOption,
    MarkPointComponentOption,
  } from 'echarts/components';
  import { CanvasRenderer } from 'echarts/renderers';
  import type { ComposeOption } from 'echarts/core';
  import type { TrendSeries } from './useTrendData';

  echarts.use([
    LineChart,
    GridComponent,
    TooltipComponent,
    LegendComponent,
    MarkPointComponent,
    CanvasRenderer,
  ]);

  type ECOption = ComposeOption<
    | LineSeriesOption
    | GridComponentOption
    | TooltipComponentOption
    | LegendComponentOption
    | MarkPointComponentOption
  >;

  interface Props {
    /** x 轴日期分类 */
    categories: string[];
    /** 每个规则组一条命中人数波动线 */
    series: TrendSeries[];
  }

  const props = defineProps<Props>();

  /** 多规则组配色，循环取用 */
  const PALETTE = [
    '#4A90E2',
    '#52C41A',
    '#FAAD14',
    '#F5222D',
    '#722ED1',
    '#13C2C2',
    '#EB2F96',
    '#FA8C16',
    '#2F54EB',
    '#A0D911',
    '#1890FF',
    '#F759AB',
  ];

  const chartRef = ref<HTMLElement>();
  let chartInstance: echarts.ECharts | null = null;
  let resizeObserver: ResizeObserver | null = null;

  function getOptions(): ECOption {
    const seriesList: LineSeriesOption[] = props.series.map((s, i) => {
      const color = PALETTE[i % PALETTE.length];
      return {
        name: s.name,
        type: 'line',
        smooth: true,
        data: s.values,
        symbol: 'circle',
        symbolSize: 6,
        showSymbol: props.categories.length <= 15,
        itemStyle: { color: '#fff', borderColor: color, borderWidth: 2 },
        lineStyle: { color, width: 2 },
        // 标注该规则组在所选时间窗口内的最大值 / 最小值，颜色跟随曲线
        markPoint: {
          symbol: 'pin',
          symbolSize: 40,
          itemStyle: { color },
          label: { color: '#fff', fontSize: 11, fontWeight: 'bold' },
          data: [
            { type: 'max', name: '最大值' },
            { type: 'min', name: '最小值' },
          ],
        },
      };
    });

    return {
      color: PALETTE,
      tooltip: {
        trigger: 'axis',
        confine: true,
        formatter: (params: any) => {
          const list = Array.isArray(params) ? params : [params];
          if (!list.length) return '';
          const rows = list
            .slice()
            .sort((a, b) => (Number(b.data) || 0) - (Number(a.data) || 0))
            .map(
              (p) =>
                `<div style="display:flex;justify-content:space-between;gap:16px;">
                   <span>${p.marker}${p.seriesName}</span>
                   <b>${p.data ?? 0}</b>
                 </div>`,
            )
            .join('');
          return `<div style="font-weight:600;margin-bottom:4px;">${list[0].axisValue}</div>${rows}`;
        },
      },
      legend: {
        type: 'scroll',
        top: 0,
        left: 0,
        right: 0,
        icon: 'roundRect',
        itemWidth: 12,
        itemHeight: 4,
        textStyle: { color: '#4E5969', fontSize: 12 },
      },
      grid: {
        top: 56,
        left: 16,
        right: 24,
        bottom: 8,
        containLabel: true,
      },
      xAxis: {
        type: 'category',
        boundaryGap: false,
        data: props.categories,
        axisLine: { lineStyle: { color: '#E5E9F0' } },
        axisTick: { show: false },
        axisLabel: { color: '#8A94A6' },
      },
      yAxis: {
        type: 'value',
        minInterval: 1,
        axisLine: { show: false },
        axisTick: { show: false },
        axisLabel: {
          color: '#8A94A6',
          formatter: (v: number) => (Number.isInteger(v) ? String(v) : ''),
        },
        splitLine: { lineStyle: { color: '#F0F2F5', type: 'dashed' } },
      },
      series: seriesList,
    };
  }

  onMounted(() => {
    if (!chartRef.value) return;
    chartInstance = echarts.init(chartRef.value);
    chartInstance.setOption(getOptions());

    resizeObserver = new ResizeObserver(() => {
      chartInstance?.resize();
    });
    resizeObserver.observe(chartRef.value);
  });

  watch(
    () => [props.categories, props.series],
    () => {
      chartInstance?.setOption(getOptions(), { notMerge: true });
    },
    { deep: true },
  );

  onUnmounted(() => {
    resizeObserver?.disconnect();
    chartInstance?.dispose();
  });
</script>

<style lang="scss" scoped>
  .trend-chart {
    width: 100%;
    height: 420px;
  }
</style>
