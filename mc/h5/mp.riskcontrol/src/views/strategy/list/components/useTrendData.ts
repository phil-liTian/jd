import { ref } from 'vue';
import dayjs from 'dayjs';
import { ElMessage } from 'element-plus';
import { getTrendAnalysisApi } from '@/apis/risk';

export interface TrendColumn {
  alias: string;
  title: string;
  fullAlias: string;
}

/** 单条曲线数据 */
export interface TrendSeries {
  /** 规则组名称，作为图例与曲线名 */
  name: string;
  /** 与 categories 对齐的每日命中人数，缺失日期补 0 */
  values: number[];
}

/** 多条曲线：日期分类 + 每个规则组一条命中人数波动线 */
export interface MultiTrend {
  categories: string[];
  series: TrendSeries[];
}

/** 明细行：用于下载导出，对应后端返回的每条（规则组×日期）记录 */
export interface DetailRow {
  /** 事件发生时间（日期） */
  date: string;
  /** 规则名称（规则组） */
  ruleGroup: string;
  /** 用户命中策略规则的手机号的计数(不同) */
  hitCount: number;
}

/** 解析后端 columns，定位日期列 / 规则组列 / 命中人数列的下标，供曲线与明细导出复用 */
function resolveColumns(columns: TrendColumn[]): {
  dateIdx: number;
  groupIndices: number[];
  hitIdx: number;
} | null {
  const isGroup = (a: string) => /^g(_|\d)/.test(a);
  const isMeasure = (a: string) => /^m(_|\d)/.test(a);

  const gIndices: number[] = [];
  const mIndices: number[] = [];
  columns.forEach((col, i) => {
    const alias = col.alias || '';
    if (isGroup(alias)) {
      gIndices.push(i);
    } else if (isMeasure(alias)) {
      mIndices.push(i);
    }
  });

  if (!gIndices.length || !mIndices.length) {
    return null;
  }

  // 日期列：优先命名匹配，否则取最后一个分组列
  const dateFound = columns.findIndex(c => c.fullAlias === 'g_date' || c.title === '日期');
  const dateIdx = dateFound !== -1 ? dateFound : (gIndices[gIndices.length - 1] ?? 0);

  // 规则组列：除日期外的其余分组列；若不存在则整策略作为单条曲线
  const groupIndices = gIndices.filter(i => i !== dateIdx);

  // 命中人数度量列：优先命名匹配，否则取第一个度量列
  const hitFound = columns.findIndex(c => c.fullAlias === 'm_hit_count' || c.title === '命中人数');
  const hitIdx = hitFound !== -1 ? hitFound : (mIndices[0] ?? 0);

  // 认列兜底告警：命名匹配失败时可能认错列（静默画错），dev 环境打出真实 columns 便于联调核对契约
  if (import.meta.env.DEV && (dateFound === -1 || hitFound === -1)) {
    // eslint-disable-next-line no-console
    console.warn('[trend] 列名未命中预期契约，已走兜底认列，请核对后端 columns：', {
      dateMatched: dateFound !== -1,
      hitMatched: hitFound !== -1,
      columns,
    });
  }

  return { dateIdx, groupIndices, hitIdx };
}

/**
 * 将后端 columns + rows 拆分为「每个规则组一条命中人数波动线」。
 * <p>
 * - 同一（规则组, 日期）若出现多行则求和，缺失日期补 0，保证各曲线 x 轴对齐。
 */
function transformToMultiSeries(columns: TrendColumn[], rows: any[][]): MultiTrend {
  if (!columns.length || !rows.length) {
    return { categories: [], series: [] };
  }

  const resolved = resolveColumns(columns);
  if (!resolved) {
    return { categories: [], series: [] };
  }
  const { dateIdx, groupIndices, hitIdx } = resolved;

  // seriesKey -> (date -> 命中人数)
  const bySeries = new Map<string, Map<string, number>>();
  // 保持首次出现顺序作为图例顺序
  const seriesOrder: string[] = [];
  const dateSet = new Set<string>();

  rows.forEach(row => {
    const date = String(row[dateIdx] ?? '');
    if (!date) return;
    dateSet.add(date);

    const seriesKey = groupIndices.length
      ? groupIndices.map(i => String(row[i] ?? '')).join(' / ')
      : '命中人数';

    let dateMap = bySeries.get(seriesKey);
    if (!dateMap) {
      dateMap = new Map<string, number>();
      bySeries.set(seriesKey, dateMap);
      seriesOrder.push(seriesKey);
    }

    const hit = Number(row[hitIdx]) || 0;
    dateMap.set(date, (dateMap.get(date) ?? 0) + hit);
  });

  const categories = Array.from(dateSet).sort();
  const series: TrendSeries[] = seriesOrder.map(name => {
    const dateMap = bySeries.get(name)!;
    return { name, values: categories.map(d => dateMap.get(d) ?? 0) };
  });

  return { categories, series };
}

/**
 * 将后端 columns + rows 拉平为下载用明细行（每条真实记录一行，不补 0）。
 * 与曲线共用同一套列解析逻辑，保证导出口径与图表一致；按（日期, 规则组）升序排列。
 */
function flattenDetail(columns: TrendColumn[], rows: any[][]): DetailRow[] {
  if (!columns.length || !rows.length) return [];
  const resolved = resolveColumns(columns);
  if (!resolved) return [];
  const { dateIdx, groupIndices, hitIdx } = resolved;

  const detail: DetailRow[] = [];
  rows.forEach(row => {
    const date = String(row[dateIdx] ?? '');
    if (!date) return;
    const ruleGroup = groupIndices.length
      ? groupIndices.map(i => String(row[i] ?? '')).join(' / ')
      : '命中人数';
    detail.push({ date, ruleGroup, hitCount: Number(row[hitIdx]) || 0 });
  });

  detail.sort((a, b) => a.date.localeCompare(b.date) || a.ruleGroup.localeCompare(b.ruleGroup));
  return detail;
}

export function defaultDateRange(): [string, string] {
  const today = dayjs();
  return [today.subtract(6, 'day').format('YYYY-MM-DD'), today.format('YYYY-MM-DD')];
}

export function useTrendData(mallID: string | (() => string)) {
  const loading = ref(false);
  const error = ref('');
  const chartData = ref<MultiTrend>({ categories: [], series: [] });
  const detailRows = ref<DetailRow[]>([]);
  const dateRange = ref<[string, string] | null>(null);
  const currentStrategyId = ref('');

  let requestSeq = 0;

  async function fetchData(strategyId: string) {
    currentStrategyId.value = strategyId;
    loading.value = true;
    error.value = '';
    chartData.value = { categories: [], series: [] };
    detailRows.value = [];

    const seq = ++requestSeq;

    try {
      if (!dateRange.value) return;
      const [start, end] = dateRange.value;

      const res: any = await getTrendAnalysisApi({
        strategyId,
        // 用户只选到日期，这里补齐为整日区间：起始 00:00:00 ~ 结束 23:59:59
        startDate: `${start} 00:00:00`,
        endDate: `${end} 23:59:59`,
        mallID: typeof mallID === 'function' ? mallID() : mallID,
      });
      if (res?.d?.bizCode === 1) {
        const columns: TrendColumn[] = res.d?.data?.columns ?? [];
        const rows: any[][] = res.d?.data?.rows ?? [];
  
        if (seq !== requestSeq) return;
  
        chartData.value = transformToMultiSeries(columns, rows);
        detailRows.value = flattenDetail(columns, rows);
      }
    } finally {
      if (seq === requestSeq) {
        loading.value = false;
      }
    }
  }

  function retry() {
    if (currentStrategyId.value) {
      fetchData(currentStrategyId.value);
    }
  }

  return {
    loading,
    error,
    chartData,
    detailRows,
    dateRange,
    fetchData,
    retry,
  };
}
