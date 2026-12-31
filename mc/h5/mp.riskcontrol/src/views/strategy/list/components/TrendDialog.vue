<template>
  <el-dialog
    v-model="visible"
    :width="1000"
    :close-on-click-modal="false"
    align-center
    class="trend-dialog"
    @close="handleClose"
  >
    <template #header>
      <div class="trend-header">
        <span class="trend-header__bar"></span>
        <span class="trend-header__title">策略命中趋势分析</span>
        <span v-if="strategyData?.strategyName" class="trend-header__name">
          {{ strategyData.strategyName }}
        </span>
      </div>
    </template>

    <div class="trend-dialog-content" v-loading="loading">
      <div class="trend-toolbar">
        <span class="trend-toolbar__label">时间范围：</span>
        <el-select v-model="rangeType" class="trend-toolbar__select" @change="onRangeTypeChange">
          <el-option
            v-for="opt in RANGE_OPTIONS"
            :key="opt.value"
            :label="opt.label"
            :value="opt.value"
          />
        </el-select>
        <el-date-picker
          v-if="rangeType === 'custom'"
          v-model="customRange"
          type="daterange"
          value-format="YYYY-MM-DD"
          range-separator="至"
          start-placeholder="开始日期"
          end-placeholder="结束日期"
          :disabled-date="disabledDate"
          @calendar-change="onCalendarChange"
          @change="onCustomRangeChange"
        />
        <el-button
          type="primary"
          plain
          :loading="downloading"
          :disabled="loading || !!error || detailRows.length === 0"
          @click="onDownload"
        >
          下载
        </el-button>
      </div>

      <template v-if="error">
        <el-result icon="error" sub-title="数据加载失败">
          <template #extra>
            <el-button type="primary" @click="retry">重试</el-button>
          </template>
        </el-result>
      </template>

      <template v-else-if="!loading && chartData.categories.length === 0">
        <el-empty description="暂无命中数据" />
      </template>

      <template v-else>
        <TrendChart :categories="chartData.categories" :series="chartData.series" />
      </template>
    </div>
  </el-dialog>
</template>

<script setup lang="ts">
  import { ref, computed, watch } from 'vue';
  import dayjs from 'dayjs';
  import { ElMessage } from 'element-plus';
  import TrendChart from './TrendChart.vue';
  import { useTrendData, defaultDateRange } from './useTrendData';
  import { exportTrendDetail } from './exportTrend';

  interface Props {
    modelValue: boolean;
    strategyData?: {
      strategyId?: string;
      strategyName?: string;
      [key: string]: any;
    } | null;
    mallID: string;
  }

  interface Emits {
    (e: 'update:modelValue', value: boolean): void;
  }

  const props = defineProps<Props>();
  const emit = defineEmits<Emits>();

  // 产品约定：命中趋势最多支持 30 天，去掉更长预设；自定义区间跨度上限同为 30 天。
  // 这样导出行数(规则组×天)有硬上界，无需再做超大数据量的额外防护。
  const MAX_RANGE_DAYS = 30;

  const RANGE_OPTIONS = [
    { label: '近7天', value: 7 },
    { label: '近30天', value: 30 },
    { label: '自定义', value: 'custom' },
  ] as const;

  const visible = ref(false);
  const rangeType = ref<number | 'custom'>(7);
  const customRange = ref<[string, string] | null>(null);
  const downloading = ref(false);
  // 自定义选择过程中记录已点击的首个日期，用于把第二次可选范围限制在 30 天窗口内
  const pickerFirstDate = ref<Date | null>(null);

  const effectiveMallID = computed(() => {
    // 项目层策略优先用策略自身的 scopeId，运营层 route.query.mallID 可能为空
    if (props.strategyData?.scopeType === 'PROJECT' && props.strategyData?.scopeId) {
      return String(props.strategyData.scopeId);
    }
    return props.mallID;
  });

  const { loading, error, chartData, detailRows, dateRange, fetchData, retry } = useTrendData(
    () => effectiveMallID.value,
  );

  watch(
    () => props.modelValue,
    (val) => {
      visible.value = val;
      if (val) {
        handleOpen();
      }
    },
    { immediate: true },
  );

  watch(visible, (val) => {
    emit('update:modelValue', val);
  });

  /** 由近 N 天计算起止日期区间 */
  function rangeByDays(days: number): [string, string] {
    const today = dayjs();
    return [today.subtract(days - 1, 'day').format('YYYY-MM-DD'), today.format('YYYY-MM-DD')];
  }

  function handleOpen() {
    rangeType.value = 7;
    customRange.value = null;
    pickerFirstDate.value = null;
    dateRange.value = defaultDateRange();
    if (props.strategyData?.strategyId) {
      fetchData(props.strategyData.strategyId);
    }
  }

  function onRangeTypeChange(val: number | 'custom') {
    if (val === 'custom') {
      // 等待用户在日期选择器中选择区间后再请求
      return;
    }
    dateRange.value = rangeByDays(val);
    if (props.strategyData?.strategyId) {
      fetchData(props.strategyData.strategyId);
    }
  }

  /** 自定义区间：日历选择过程中记录首个已点日期（第二次点击前 val[1] 为 null） */
  function onCalendarChange(val: [Date, Date | null] | null) {
    pickerFirstDate.value = val && val[1] == null ? val[0] : null;
  }

  /** 禁用未来日期；已点首个日期后，把可选范围限制在以其为中心的 30 天窗口内 */
  function disabledDate(date: Date): boolean {
    const today = new Date();
    today.setHours(23, 59, 59, 999);
    if (date > today) return true;

    const first = pickerFirstDate.value;
    if (first) {
      const min = new Date(first);
      min.setDate(min.getDate() - (MAX_RANGE_DAYS - 1));
      const max = new Date(first);
      max.setDate(max.getDate() + (MAX_RANGE_DAYS - 1));
      if (date < min || date > max) return true;
    }
    return false;
  }

  function onCustomRangeChange() {
    pickerFirstDate.value = null;
    if (!customRange.value) return;
    dateRange.value = [customRange.value[0], customRange.value[1]];
    if (props.strategyData?.strategyId) {
      fetchData(props.strategyData.strategyId);
    }
  }

  async function onDownload() {
    if (downloading.value || detailRows.value.length === 0) return;
    downloading.value = true;
    try {
      await exportTrendDetail(detailRows.value, {
        strategyName: props.strategyData?.strategyName,
        dateRange: dateRange.value,
      });
    } catch (e: any) {
      ElMessage.error(e?.message || '下载失败');
    } finally {
      downloading.value = false;
    }
  }

  function handleClose() {
    visible.value = false;
    error.value = '';
    chartData.value = { categories: [], series: [] };
    detailRows.value = [];
  }
</script>

<style lang="scss" scoped>
  .trend-header {
    display: flex;
    align-items: center;

    &__bar {
      width: 4px;
      height: 16px;
      margin-right: 8px;
      background: #4a90e2;
      border-radius: 2px;
    }

    &__title {
      font-size: 16px;
      font-weight: 600;
      color: #1f2329;
    }

    &__name {
      margin-left: 12px;
      font-size: 13px;
      color: #8a94a6;
    }
  }

  .trend-dialog-content {
    min-height: 480px;

    .trend-toolbar {
      display: flex;
      justify-content: flex-end;
      align-items: center;
      gap: 8px;
      margin-bottom: 16px;

      &__label {
        font-size: 14px;
        color: #4e5969;
      }

      &__select {
        width: 120px;
      }
    }

    .el-result {
      margin-top: 80px;
    }

    .el-empty {
      margin-top: 80px;
    }
  }
</style>
