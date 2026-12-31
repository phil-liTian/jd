<template>
  <div class="extraction-report">
    <nav class="scope-tabs" aria-label="报告指标范围">
      <button
        type="button"
        :class="{ 'is-active': activePage === 'global' }"
        @click="activePage = 'global'"
      >
        总体指标
      </button>
      <button
        type="button"
        :class="{ 'is-active': activePage === 'local' }"
        @click="activePage = 'local'"
      >
        局部指标
      </button>
    </nav>

    <header class="report-intro">
      <div>
        <h2>{{ pageTitle }}</h2>
        <p>{{ pageDescription }}</p>
      </div>
    </header>

    <template v-if="activeScope">
      <section class="accuracy-visual" aria-label="模型准确率对比图">
        <div class="visual-heading">
          <div>
            <strong>{{ leadText }}</strong>
          </div>
          <div :class="['delta-value', deltaTone]">
            {{ signedPercent(activeDelta) }}
          </div>
        </div>

        <div class="chart-axis" aria-hidden="true">
          <span>0%</span>
          <span>50%</span>
          <span>100%</span>
        </div>
        <div class="accuracy-row">
          <div class="model-label">
            <span>Baseline结果</span>
          </div>
          <div class="bar-track">
            <span
              :class="[
                'accuracy-bar',
                performanceClass(
                  'baseline',
                  activeScope.baseline.accuracy,
                  activeScope.candidate.accuracy
                ),
              ]"
              :style="{ width: percentWidth(activeScope.baseline.accuracy) }"
            />
          </div>
          <strong
            :class="
              performanceClass(
                'baseline',
                activeScope.baseline.accuracy,
                activeScope.candidate.accuracy
              )
            "
          >
            {{ formatPercent(activeScope.baseline.accuracy) }}
          </strong>
        </div>
        <div class="accuracy-row">
          <div class="model-label">
            <span>推理模型</span>
            <small>{{ candidateModelName }}</small>
          </div>
          <div class="bar-track">
            <span
              :class="[
                'accuracy-bar',
                performanceClass(
                  'candidate',
                  activeScope.baseline.accuracy,
                  activeScope.candidate.accuracy
                ),
              ]"
              :style="{ width: percentWidth(activeScope.candidate.accuracy) }"
            />
          </div>
          <strong
            :class="
              performanceClass(
                'candidate',
                activeScope.baseline.accuracy,
                activeScope.candidate.accuracy
              )
            "
          >
            {{ formatPercent(activeScope.candidate.accuracy) }}
          </strong>
        </div>
      </section>

      <section class="field-visual">
        <div class="field-heading">
          <div>
            <h3>字段准确率对比</h3>
          </div>
          <div class="chart-legend" aria-label="图例">
            <span><i class="is-better" />表现更好</span>
            <span><i class="is-worse" />表现较差</span>
            <span><i class="is-tied" />持平</span>
          </div>
        </div>

        <div v-if="fieldRows.length" class="field-chart">
          <article v-for="row in fieldRows" :key="row.fieldCode" class="field-row">
            <div class="field-name">
              <strong>{{ row.fieldName }}</strong>
              <button
                v-if="activePage === 'local' && row.candidate.errorCount > 0"
                type="button"
                @click="emit('browseBadcases', row.fieldCode)"
              >
                {{ formatNumber(row.candidate.errorCount) }} 张badcase，查看样本
              </button>
              <span v-else>{{ formatNumber(row.candidate.errorCount) }} 张错误</span>
            </div>
            <div class="field-bars">
              <div aria-label="基线结果字段准确率">
                <span class="bar-model-label">B</span>
                <span class="field-track">
                  <i
                    :class="
                      performanceClass(
                        'baseline',
                        row.baseline?.accuracy,
                        row.candidate.accuracy
                      )
                    "
                    :style="{ width: percentWidth(row.baseline?.accuracy) }"
                  />
                </span>
                <strong
                  :class="
                    performanceClass(
                      'baseline',
                      row.baseline?.accuracy,
                      row.candidate.accuracy
                    )
                  "
                >
                  {{ formatPercent(row.baseline?.accuracy) }}
                </strong>
              </div>
              <div aria-label="推理模型字段准确率">
                <span class="bar-model-label">推</span>
                <span class="field-track">
                  <i
                    :class="
                      performanceClass(
                        'candidate',
                        row.baseline?.accuracy,
                        row.candidate.accuracy
                      )
                    "
                    :style="{ width: percentWidth(row.candidate.accuracy) }"
                  />
                </span>
                <strong
                  :class="
                    performanceClass(
                      'candidate',
                      row.baseline?.accuracy,
                      row.candidate.accuracy
                    )
                  "
                >
                  {{ formatPercent(row.candidate.accuracy) }}
                </strong>
              </div>
            </div>
            <span :class="['field-delta', deltaClass(row.delta)]">
              {{ signedPercent(row.delta) }}
            </span>
          </article>
        </div>
        <el-empty v-else description="暂无字段准确率数据" :image-size="64" />
      </section>
    </template>

    <el-empty v-else description="当前范围暂无准确率指标">
      <template #description>
        <p class="empty-description">
          当前报告尚未获得有效人工真值，无法计算准确率。模型结果变化样本共
          {{ formatNumber(report.metrics.modelDiffCount) }} 条。
        </p>
      </template>
    </el-empty>
  </div>
</template>

<script setup lang="ts">
  import { computed, ref } from 'vue';
  import type { AccuracyScopeMetrics, EvaluationReport } from '@/types/evaluation';

  const props = defineProps<{
    report: EvaluationReport;
    candidateModelName: string;
    fieldLabels: Record<number, string>;
  }>();

  const emit = defineEmits<{
    browseBadcases: [fieldCode: number];
  }>();

  type ReportPage = 'global' | 'local';
  type ModelRole = 'baseline' | 'candidate';

  const activePage = ref<ReportPage>('global');
  const globalMetrics = computed(() => props.report.metrics.globalAccuracy);
  const localMetrics = computed(() => props.report.metrics.localAccuracy);
  const activeScope = computed<AccuracyScopeMetrics | undefined>(() =>
    activePage.value === 'global' ? globalMetrics.value : localMetrics.value
  );
  const activeDelta = computed(
    () =>
      Number(activeScope.value?.candidate.accuracy || 0) -
      Number(activeScope.value?.baseline.accuracy || 0)
  );
  const deltaTone = computed(() => deltaClass(activeDelta.value));
  const pageTitle = computed(() =>
    activePage.value === 'global' ? '总体指标 · 全量任务口径' : '局部指标 · 人工标注口径'
  );
  const pageDescription = computed(() =>
    activePage.value === 'global'
      ? `覆盖本次任务全部 ${formatNumber(globalMetrics.value?.sampleCount)} 条样本。`
      : `聚焦 ${formatNumber(localMetrics.value?.sampleCount)} 条有效人工标注样本。`
  );
  const leadText = computed(() => {
    if (activeDelta.value > 0) return '推理模型准确率领先';
    if (activeDelta.value < 0) return '基线结果准确率领先';
    return '两个模型准确率持平';
  });

  const formatNumber = (value?: number) => Number(value || 0).toLocaleString('zh-CN');
  const formatPercent = (value?: number) => `${(Number(value || 0) * 100).toFixed(2)}%`;
  const signedPercent = (value: number) => `${value >= 0 ? '+' : ''}${(value * 100).toFixed(2)}%`;
  const formatDate = (value?: string) => value?.replace('T', ' ').slice(0, 19) || '-';
  const percentWidth = (value?: number) =>
    `${Math.min(100, Math.max(0, Number(value || 0) * 100))}%`;
  const deltaClass = (value: number) => {
    if (value > 0) return 'is-positive';
    if (value < 0) return 'is-negative';
    return 'is-neutral';
  };
  const performanceClass = (
    role: ModelRole,
    baselineAccuracy?: number,
    candidateAccuracy?: number
  ) => {
    if (baselineAccuracy === undefined || candidateAccuracy === undefined) return 'is-tied';
    const delta = Number(candidateAccuracy) - Number(baselineAccuracy);
    if (Math.abs(delta) < Number.EPSILON) return 'is-tied';
    const candidateIsBetter = delta > 0;
    return (role === 'candidate') === candidateIsBetter ? 'is-better' : 'is-worse';
  };

  const fieldRows = computed(() => {
    const scope = activeScope.value;
    if (!scope) return [];
    return Object.values(scope.candidate.fieldMetrics || {})
      .map(candidate => {
        const baseline = scope.baseline.fieldMetrics[String(candidate.fieldCode)];
        return {
          fieldCode: candidate.fieldCode,
          fieldName: props.fieldLabels[candidate.fieldCode] || `字段 ${candidate.fieldCode}`,
          baseline,
          candidate,
          delta: Number(candidate.accuracy || 0) - Number(baseline?.accuracy || 0),
        };
      })
      .sort(
        (left, right) =>
          left.candidate.accuracy - right.candidate.accuracy ||
          right.candidate.errorCount - left.candidate.errorCount
      );
  });
</script>

<style scoped lang="scss">
  .extraction-report {
    max-width: 840px;
    margin: 0 auto;
    color: #1d1d1f;
    font-family: -apple-system, BlinkMacSystemFont, 'SF Pro Text', 'PingFang SC', sans-serif;
  }

  .scope-tabs {
    display: grid;
    grid-template-columns: 1fr 1fr;
    margin-bottom: 34px;
    border-bottom: 1px solid #d2d2d7;

    button {
      position: relative;
      padding: 12px 16px 13px;
      border: 0;
      color: #6e6e73;
      font: inherit;
      font-size: 14px;
      background: transparent;
      cursor: pointer;

      &::after {
        position: absolute;
        right: 30%;
        bottom: -1px;
        left: 30%;
        height: 1px;
        background: transparent;
        content: '';
      }

      &.is-active {
        color: #1d1d1f;
        font-weight: 600;

        &::after {
          background: #0071e3;
        }
      }
    }
  }

  .report-intro {
    display: flex;
    align-items: flex-start;
    justify-content: space-between;
    gap: 24px;
    padding-bottom: 30px;

    h2 {
      margin: 8px 0 8px;
      font-size: 28px;
      font-weight: 600;
      letter-spacing: -0.035em;
    }

    p {
      margin: 0;
      color: #6e6e73;
      font-size: 13px;
    }
  }

  .eyebrow {
    color: #0071e3;
    font-size: 11px;
    font-weight: 600;
    letter-spacing: 0.08em;
  }

  .report-time {
    display: flex;
    align-items: flex-end;
    flex-direction: column;
    gap: 4px;
    color: #86868b;
    font-size: 11px;
  }

  .accuracy-visual {
    padding: 34px 36px 38px;
    border-radius: 24px;
    background: #f5f5f7;
  }

  .visual-heading {
    display: flex;
    align-items: flex-start;
    justify-content: space-between;
    gap: 24px;
    margin-bottom: 32px;

    > div:first-child {
      span,
      strong {
        display: block;
      }

      span {
        color: #6e6e73;
        font-size: 12px;
      }

      strong {
        margin-top: 7px;
        font-size: 20px;
        font-weight: 600;
        letter-spacing: -0.02em;
      }
    }
  }

  .delta-value {
    color: #6e6e73;
    font-size: 28px;
    font-weight: 600;
    line-height: 1;
    text-align: right;

    small {
      display: block;
      margin-top: 7px;
      color: #86868b;
      font-size: 10px;
      font-weight: 400;
    }
  }

  .is-positive {
    color: #248a3d;
  }

  .is-negative {
    color: #d70015;
  }

  .is-neutral {
    color: #6e6e73;
  }

  .chart-axis {
    display: flex;
    justify-content: space-between;
    margin: 0 76px 7px 142px;
    color: #86868b;
    font-size: 10px;
  }

  .accuracy-row {
    display: grid;
    grid-template-columns: 130px minmax(0, 1fr) 64px;
    align-items: center;
    gap: 12px;
    margin-top: 18px;

    > strong {
      font-size: 16px;
      font-weight: 600;
      text-align: right;

      &.is-better {
        color: #1f7a3f;
      }

      &.is-worse {
        color: #c9342f;
      }

      &.is-tied {
        color: #6e6e73;
      }
    }
  }

  .model-label {
    min-width: 0;

    span,
    small {
      display: block;
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;
    }

    span {
      font-size: 13px;
      font-weight: 600;
    }

    small {
      margin-top: 3px;
      color: #86868b;
      font-size: 10px;
    }
  }

  .bar-track,
  .field-track {
    overflow: hidden;
    background: #e8e8ed;
  }

  .bar-track {
    height: 14px;
    border-radius: 999px;
    background-image: linear-gradient(to right, transparent 49.8%, #d2d2d7 50%, transparent 50.2%);
  }

  .accuracy-bar {
    display: block;
    height: 100%;
    border-radius: 999px;
  }

  .accuracy-bar,
  .chart-legend i,
  .field-track i {
    &.is-better {
      background: #34a853;
    }

    &.is-worse {
      background: #e24a43;
    }

    &.is-tied {
      background: #8e8e93;
    }
  }

  .field-visual {
    padding-top: 44px;
  }

  .field-heading {
    display: flex;
    align-items: flex-end;
    justify-content: space-between;
    gap: 20px;
    margin-bottom: 20px;

    h3 {
      margin: 0;
      font-size: 20px;
      font-weight: 600;
      letter-spacing: -0.02em;
    }

    p {
      margin: 5px 0 0;
      color: #6e6e73;
      font-size: 12px;
    }
  }

  .chart-legend {
    display: flex;
    gap: 16px;
    color: #6e6e73;
    font-size: 12px;

    span {
      display: flex;
      align-items: center;
      gap: 5px;
    }

    i {
      width: 12px;
      height: 4px;
      border-radius: 999px;
    }
  }

  .field-chart {
    border-top: 1px solid #d2d2d7;
  }

  .field-row {
    display: grid;
    grid-template-columns: 150px minmax(0, 1fr) 62px;
    align-items: center;
    gap: 16px;
    padding: 20px 2px;
    border-bottom: 1px solid #e5e5ea;
  }

  .field-name {
    min-width: 0;

    strong,
    span,
    button {
      display: block;
      max-width: 100%;
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;
    }

    strong {
      font-size: 13px;
      font-weight: 600;
    }

    span,
    button {
      margin-top: 4px;
      padding: 0;
      border: 0;
      color: #86868b;
      font: inherit;
      font-size: 11px;
      text-align: left;
      background: transparent;
    }

    button {
      color: #0071e3;
      cursor: pointer;
    }
  }

  .field-bars {
    display: flex;
    flex-direction: column;
    gap: 7px;

    > div {
      display: grid;
      grid-template-columns: 18px minmax(0, 1fr) 52px;
      align-items: center;
      gap: 8px;
    }

    strong {
      color: #6e6e73;
      font-size: 11px;
      font-weight: 500;
      text-align: right;

      &.is-better {
        color: #1f7a3f;
      }

      &.is-worse {
        color: #c9342f;
      }

      &.is-tied {
        color: #6e6e73;
      }
    }
  }

  .bar-model-label {
    color: #86868b;
    font-size: 10px;
    font-weight: 600;
    text-align: center;
  }

  .field-track {
    height: 7px;
    border-radius: 999px;

    i {
      display: block;
      height: 100%;
      border-radius: 999px;
    }
  }

  .field-delta {
    font-size: 11px;
    font-weight: 600;
    text-align: right;
  }

  .empty-description {
    max-width: 520px;
    color: #6e6e73;
    line-height: 1.7;
  }

  @media (max-width: 720px) {
    .report-intro,
    .visual-heading,
    .field-heading {
      align-items: flex-start;
      flex-direction: column;
    }

    .report-time {
      align-items: flex-start;
    }

    .delta-value {
      text-align: left;
    }

    .accuracy-visual {
      padding: 18px 16px;
    }

    .chart-axis {
      display: none;
    }

    .accuracy-row {
      grid-template-columns: 90px minmax(100px, 1fr) 58px;
      gap: 8px;
    }

    .field-row {
      grid-template-columns: 100px minmax(120px, 1fr) 54px;
      gap: 8px;
    }

    .chart-legend {
      flex-wrap: wrap;
    }
  }
</style>
