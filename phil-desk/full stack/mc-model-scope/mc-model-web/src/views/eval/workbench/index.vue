<template>
  <div class="workbench-page" v-loading="pageLoading">
    <template v-if="task">
      <header class="page-header">
        <div class="header-main">
          <h1>{{ task.name }}</h1>
          <span :class="['status-badge', 'is-' + taskStatusTone]">
            <i />{{ currentStatusLabel }}
          </span>
        </div>
        <div class="header-actions">
          <el-button
            v-if="task.report"
            v-permission="PERMISSION_CODE.EVAL_TASK_LIST"
            type="primary"
            :icon="DataAnalysis"
            @click="openReport"
          >
            查看报告
          </el-button>
          <el-button
            v-permission="PERMISSION_CODE.EVAL_TASK_LIST"
            :icon="Refresh"
            :loading="refreshing"
            @click="refreshWorkbench"
          >
            {{ task.status === 2 ? '更新推理进度' : '刷新状态' }}
          </el-button>
        </div>
      </header>

      <section class="overview-card">
        <div class="overview-heading">
          <span class="section-kicker">任务概览</span>
        </div>

        <div v-if="task.inferenceSummary" class="overview-metrics">
          <article class="overview-metric is-total">
            <span>总样本</span>
            <strong>{{ formatNumber(task.inferenceSummary.totalCount) }}</strong>
            <small>本次评估范围</small>
          </article>
          <article class="overview-metric is-finished">
            <span>推理完成</span>
            <strong>{{ formatNumber(task.inferenceSummary.terminalCount) }}</strong>
            <small>含 {{ formatNumber(task.inferenceSummary.degradedCount) }} 条降级</small>
          </article>
          <article class="overview-metric is-diff">
            <span>新旧模型识别差异</span>
            <strong>{{
              formatNumber(task.report?.metrics.modelDiffCount ?? modelDiffTotal)
            }}</strong>
            <small>{{ modelDiffRate }}% 的样本识别结果不一致</small>
          </article>
          <article class="overview-metric is-truth">
            <span>人工真值</span>
            <strong>{{ formatNumber(task.annotation?.validCount) }}</strong>
            <small>已回导的有效标注</small>
          </article>
        </div>

        <dl class="overview-context">
          <div class="context-item is-dataset">
            <dt>评测集</dt>
            <dd>{{ task.evaluationSetName || evaluationSet?.name || '-' }}</dd>
          </div>
          <div class="context-item is-models">
            <dd class="model-route">
              <span class="model-node is-baseline">
                <small>Baseline 模型</small>
                <strong>{{ formatModel(evaluationSet?.baselineModelId) }}</strong>
              </span>
              <span class="model-route-arrow" aria-hidden="true"><i /></span>
              <span class="model-node is-candidate">
                <small>推理模型</small>
                <strong>{{ formatModel(task.taskConfig?.candidateModelId) }}</strong>
              </span>
            </dd>
          </div>
          <div class="context-item is-fields">
            <dt>评测字段</dt>
            <dd>{{ evaluationFields }}</dd>
          </div>
        </dl>
      </section>

      <div class="workflow-guide-grid">
        <section class="workflow-card">
          <div class="card-heading">
            <span class="section-kicker">工作流</span>
            <h2>评估任务进度</h2>
          </div>
          <div class="workflow" aria-label="评估任务流程">
            <template v-for="(stage, index) in workflowStages" :key="stage.label">
              <div :class="['workflow-stage', `is-${stage.state}`]">
                <span class="stage-marker">
                  <el-icon v-if="stage.state === 'done'"><Check /></el-icon>
                  <span v-else>{{ Number(index) + 1 }}</span>
                </span>
                <div>
                  <strong>{{ stage.label }}</strong>
                  <span>{{ stage.description }}</span>
                </div>
              </div>
              <span
                v-if="Number(index) < workflowStages.length - 1"
                :class="['workflow-line', { 'is-done': isWorkflowLineDone(Number(index)) }]"
              />
            </template>
          </div>
        </section>

        <section :class="['action-card', `is-${actionGuide.tone}`]">
          <div class="action-icon" aria-hidden="true">
            <el-icon v-if="actionGuide.kind === 'wait'"><Loading /></el-icon>
            <el-icon v-else-if="actionGuide.kind === 'complete'"><CircleCheck /></el-icon>
            <el-icon v-else><Guide /></el-icon>
          </div>
          <div class="action-content">
            <span class="section-kicker">下一步操作</span>
            <h2>{{ actionGuide.title }}</h2>
            <p>{{ actionGuide.description }}</p>
            <div v-if="actionGuide.hint" class="action-hint">{{ actionGuide.hint }}</div>
          </div>
          <div class="action-buttons">
            <el-button
              v-if="actionGuide.action && userStore.canWriteScope"
              v-permission="PERMISSION_CODE.EVAL_TASK_EDIT"
              type="primary"
              size="large"
              :loading="actionLoading"
              @click="handlePrimaryAction"
            >
              {{ actionGuide.action }}
              <el-icon class="action-arrow"><ArrowRight /></el-icon>
            </el-button>
            <el-button
              v-if="showDirectReportAction && userStore.canWriteScope"
              v-permission="PERMISSION_CODE.EVAL_TASK_EDIT"
              link
              type="primary"
              :loading="actionLoading"
              @click="generateReport"
            >
              无需人工标注，直接生成报告
            </el-button>
          </div>
        </section>
      </div>

      <section ref="samplesSectionRef" class="samples-card">
        <div class="samples-heading">
          <div>
            <h2>样本明细列表</h2>
          </div>
          <span class="sample-total">共 {{ formatNumber(sampleTotal) }} 条</span>
        </div>

        <div class="sample-filters">
          <el-select v-model="sampleFilters.inferenceStatus" clearable placeholder="全部推理状态">
            <el-option
              v-for="option in inferenceStatusOptions"
              :key="option.value"
              :label="option.label"
              :value="option.value"
            />
          </el-select>
          <el-select v-model="sampleFilters.hasModelDiff" clearable placeholder="新旧模型差异">
            <el-option label="有差异" :value="true" />
            <el-option label="无差异" :value="false" />
          </el-select>
          <el-select v-model="sampleFilters.annotationStatus" clearable placeholder="全部标注状态">
            <el-option
              v-for="option in annotationStatusOptions"
              :key="option.value"
              :label="option.label"
              :value="option.value"
            />
          </el-select>
          <el-select
            v-model="sampleFilters.candidateBadcaseFieldCode"
            clearable
            placeholder="badcase字段"
          >
            <el-option
              v-for="code in task.fieldCodeList"
              :key="code"
              :label="fieldLabel(code)"
              :value="code"
            />
          </el-select>
          <el-button
            v-permission="PERMISSION_CODE.EVAL_TASK_LIST"
            type="primary"
            :loading="sampleLoading"
            @click="querySamples"
            >筛选</el-button
          >
          <el-button @click="resetSampleFilters">重置</el-button>
        </div>

        <el-table
          v-loading="sampleLoading"
          :data="sampleData"
          row-key="setItemId"
          class="sample-table"
        >
          <el-table-column label="序号" width="90" align="center">
            <template #default="{ row }">
              {{ sampleSequence(row as EvaluationTaskSample) }}
            </template>
          </el-table-column>
          <el-table-column label="推理状态" width="130" align="center">
            <template #default="{ row }">
              {{ inferenceStatusMap[row.inferenceStatus as number] || '-' }}
            </template>
          </el-table-column>
          <el-table-column label="标注状态" width="150" align="center">
            <template #default="{ row }">
              {{ annotationStatusMap[row.annotationStatus as number] || '-' }}
            </template>
          </el-table-column>
          <el-table-column label="结论" min-width="220" align="center">
            <template #default="{ row }">
              {{ sampleVerdict(row as EvaluationTaskSample) }}
            </template>
          </el-table-column>
          <el-table-column label="badcase字段" min-width="320">
            <template #default="{ row }">
              <template v-if="candidateErrorFields(row as EvaluationTaskSample).length">
                {{ candidateErrorFieldText(row as EvaluationTaskSample) }}
              </template>
              <template v-else-if="row.annotationStatus === 3">无</template>
              <template v-else>-</template>
            </template>
          </el-table-column>
          <el-table-column label="操作" width="120" fixed="right" align="center">
            <template #default="{ row }">
              <el-button
                v-permission="PERMISSION_CODE.EVAL_TASK_LIST"
                link
                type="primary"
                @click="openSampleDrawer(row as EvaluationTaskSample)"
              >
                查看详情
              </el-button>
            </template>
          </el-table-column>
          <template #empty>
            <el-empty description="暂无符合条件的样本" :image-size="68" />
          </template>
        </el-table>

        <div class="table-pagination">
          <el-pagination
            v-model:current-page="samplePagination.pageIndex"
            v-model:page-size="samplePagination.pageSize"
            :page-sizes="DEFAULT_PAGINATION.pageSizes"
            :total="sampleTotal"
            prev-text="上一页"
            next-text="下一页"
            layout="prev, pager, next, sizes"
            :background="true"
            @current-change="fetchSamples"
            @size-change="handleSampleSizeChange"
          />
        </div>
      </section>

      <el-drawer v-model="sampleDrawerVisible" size="88%" append-to-body destroy-on-close>
        <template #header>
          <div class="detail-drawer-header">
            <span>样本详情</span>
          </div>
        </template>
        <div v-if="selectedSample" class="sample-detail">
          <aside class="sample-preview">
            <el-image
              class="detail-image"
              :src="selectedSample.imageUrl"
              :preview-src-list="[selectedSample.imageUrl]"
              preview-teleported
              fit="contain"
            >
              <template #error><span class="detail-image-error">图片加载失败</span></template>
            </el-image>
          </aside>
          <main class="comparison-panel">
            <div class="comparison-heading">
              <div>
                <h3>识别结果对比</h3>
              </div>
              <span class="error-legend"><i />红色表示该模型结果与人工真值不一致</span>
            </div>
            <div class="comparison-table">
              <div class="comparison-row is-header">
                <span>字段</span>
                <span class="comparison-column-title"> Baseline </span>
                <span class="comparison-column-title">
                  推理模型
                  <small>{{ formatModel(task?.taskConfig?.candidateModelId) }}</small>
                </span>
                <span class="comparison-column-title">人工真值</span>
              </div>
              <div
                v-for="row in selectedComparisonRows"
                :key="row.fieldCode"
                :class="[
                  'comparison-row',
                  {
                    'has-baseline-error': row.baselineError,
                    'has-candidate-error': row.candidateError,
                  },
                ]"
              >
                <strong>{{ row.fieldName }}</strong>
                <span>{{ displayValue(row.baselineValue) }}</span>
                <span>{{ displayValue(row.candidateValue) }}</span>
                <span>{{ row.hasGroundTruth ? displayValue(row.groundTruthValue) : '-' }}</span>
              </div>
            </div>
            <dl class="detail-meta" aria-label="样本排查信息">
              <div>
                <dt>样本 ID</dt>
                <dd>{{ selectedSample.setItemId }}</dd>
              </div>
              <div>
                <dt>请求 ID</dt>
                <dd>{{ selectedSample.inferenceRequestId || '-' }}</dd>
              </div>
            </dl>
            <div class="detail-navigation detail-navigation-bottom">
              <el-button
                text
                :disabled="!canNavigatePrevious || detailNavigationLoading"
                @click="navigateSample(-1)"
              >
                <el-icon><ArrowLeft /></el-icon>
                上一条
              </el-button>
              <span>{{ detailPositionText }}</span>
              <el-button
                text
                :disabled="!canNavigateNext || detailNavigationLoading"
                @click="navigateSample(1)"
              >
                下一条
                <el-icon><ArrowRight /></el-icon>
              </el-button>
            </div>
          </main>
        </div>
      </el-drawer>

      <el-drawer
        v-model="reportDrawerVisible"
        title="评测报告"
        size="min(960px, 96vw)"
        append-to-body
        destroy-on-close
      >
        <div v-loading="reportLoading" class="report-drawer-body">
          <EvaluationReportRenderer
            v-if="activeReport"
            :report="activeReport"
            :candidate-model-name="formatModel(activeReport.candidateModelId)"
            :field-labels="fieldNameMap"
            @browse-badcases="browseCandidateBadcases"
          />
        </div>
      </el-drawer>

      <el-dialog v-model="annotationDialogVisible" title="发起人工标注" width="500px">
        <div class="dialog-intro">
          当前有 <strong>{{ formatNumber(annotationCandidateTotal) }}</strong>
          条未标注的模型差异样本。 请选择抽样数量，系统会随机派发至标注平台。
        </div>
        <el-form label-position="top">
          <el-form-item label="标注样本数">
            <el-input-number
              v-model="annotationSampleCount"
              :min="1"
              :max="Math.max(1, Math.min(annotationCandidateTotal, 10000))"
              :disabled="annotationCandidateTotal === 0"
              controls-position="right"
            />
            <span class="input-tip">最多 10,000 条，派发后不可追加或修改</span>
          </el-form-item>
        </el-form>
        <template #footer>
          <el-button @click="annotationDialogVisible = false">取消</el-button>
          <el-button
            v-permission="PERMISSION_CODE.EVAL_TASK_EDIT"
            type="primary"
            :disabled="!annotationSampleCount || annotationSampleCount > annotationCandidateTotal"
            :loading="actionLoading"
            @click="submitAnnotation"
          >
            确认派发
          </el-button>
        </template>
      </el-dialog>

      <el-dialog
        v-model="deriveDialogVisible"
        title="迭代新评测集"
        width="540px"
        destroy-on-close
        @closed="resetDeriveForm"
      >
        <div class="dialog-intro">使用本次识别结果创建新的评测集，原评测集数据不会被修改。</div>
        <el-form ref="deriveFormRef" :model="deriveForm" :rules="deriveRules" label-width="116px">
          <el-form-item label="新评测集名称" prop="name">
            <el-input v-model="deriveForm.name" maxlength="100" show-word-limit />
          </el-form-item>
          <el-form-item label="baseline生成方式" prop="baselineDerivationType">
            <el-select v-model="deriveForm.baselineDerivationType" placeholder="请选择">
              <el-option
                v-for="option in derivationTypeOptions"
                :key="option.value"
                :label="option.label"
                :value="option.value"
              />
            </el-select>
          </el-form-item>
          <el-form-item label="备注">
            <el-input
              v-model="deriveForm.description"
              type="textarea"
              :rows="3"
              maxlength="2000"
              show-word-limit
            />
          </el-form-item>
        </el-form>
        <template #footer>
          <el-button @click="deriveDialogVisible = false">取消</el-button>
          <el-button
            v-permission="PERMISSION_CODE.EVAL_SET_EDIT"
            type="primary"
            :loading="deriving"
            @click="submitDerive"
            >开始迭代</el-button
          >
        </template>
      </el-dialog>
    </template>

    <el-empty v-else-if="loadError" description="任务不存在或已被删除">
      <el-button type="primary" @click="goBack">返回任务列表</el-button>
    </el-empty>
  </div>
</template>

<script setup lang="ts">
  import { computed, nextTick, onBeforeUnmount, onMounted, reactive, ref, watch } from 'vue';
  import {
    ArrowLeft,
    ArrowRight,
    Check,
    CircleCheck,
    DataAnalysis,
    Guide,
    Loading,
    Refresh,
  } from '@element-plus/icons-vue';
  import { ElMessage, ElMessageBox, type FormInstance, type FormRules } from 'element-plus';
  import { useRoute, useRouter } from 'vue-router';
  import evaluationApi from '@/apis/evaluation';
  import { DEFAULT_PAGINATION } from '@/utils/constant/pagination';
  import EvaluationReportRenderer from '@/components/evaluation-report/EvaluationReportRenderer.vue';
  import {
    annotationStatusMap,
    annotationStatusOptions,
    derivationTypeOptions,
    evaluationTaskStatusMap,
    fieldNameMap,
    formatDateTime,
    inferenceStatusMap,
    inferenceStatusOptions,
  } from '@/config/evaluation';
  import type {
    AnnotationSampleStatusName,
    BaselineDerivationType,
    EvaluationSet,
    EvaluationSetDeriveRequest,
    EvaluationReport,
    EvaluationTask,
    EvaluationTaskSample,
    InferenceStatusName,
    ModelEngineVersion,
    ResourceId,
  } from '@/types/evaluation';
  import { useUserStore } from '@s/modules/user';
  import { PERMISSION_CODE } from '@/utils/constant/permission';

  defineOptions({ name: 'EvaluationTaskWorkbench' });
  definePage({
    name: 'EvaluationTaskWorkbench',
    path: '/evaluation/workbench',
    meta: { title: '评估任务工作台' },
  });

  const userStore = useUserStore();

  type ActionKind =
    'inference' | 'annotation' | 'annotationRetry' | 'report' | 'derive' | 'wait' | 'complete';

  interface ActionGuide {
    kind: ActionKind;
    title: string;
    description: string;
    hint?: string;
    action?: string;
    tone: 'default' | 'running' | 'success';
  }

  interface WorkflowStage {
    label: string;
    description: string;
    state: 'done' | 'current' | 'pending';
  }

  const route = useRoute();
  const router = useRouter();
  const taskId = computed(() => (typeof route.query.id === 'string' ? route.query.id.trim() : ''));
  const task = ref<EvaluationTask>();
  const evaluationSet = ref<EvaluationSet>();
  const modelLookup = ref<Record<string, ModelEngineVersion>>({});
  const pageLoading = ref(true);
  const refreshing = ref(false);
  const loadError = ref(false);
  const actionLoading = ref(false);
  const sampleLoading = ref(false);
  const sampleData = ref<EvaluationTaskSample[]>([]);
  const sampleTotal = ref(0);
  const modelDiffTotal = ref(0);
  const annotationCandidateTotal = ref(0);
  const samplePagination = reactive({
    pageIndex: 1,
    pageSize: DEFAULT_PAGINATION.pageSize,
    prePageIndex: 0,
  });
  const samplesSectionRef = ref<HTMLElement>();
  const sampleFilters = reactive({
    inferenceStatus: '' as InferenceStatusName | '',
    annotationStatus: '' as AnnotationSampleStatusName | '',
    hasModelDiff: '' as boolean | '',
    candidateBadcaseFieldCode: undefined as number | undefined,
  });
  const sampleDrawerVisible = ref(false);
  const selectedSample = ref<EvaluationTaskSample>();
  const detailNavigationLoading = ref(false);
  const reportDrawerVisible = ref(false);
  const reportLoading = ref(false);
  const activeReport = ref<EvaluationReport>();

  const formatNumber = (value?: number) => Number(value || 0).toLocaleString('zh-CN');
  const displayValue = (value?: string) => (value === '' ? '-' : value || '-');
  const fieldLabel = (code: number) => fieldNameMap[code] || `字段 ${code}`;
  const formatModelVersion = (model: ModelEngineVersion) => `${model.modelName}[${model.version}]`;
  const formatModel = (modelId?: ResourceId) => {
    if (modelId === undefined || modelId === null || modelId === '') return '-';
    const model = modelLookup.value[String(modelId)];
    return model ? formatModelVersion(model) : `模型 #${modelId}`;
  };

  const selectedComparisonRows = computed(() => {
    const sample = selectedSample.value;
    if (!sample) return [];
    const baselineMap = new Map((sample.baselineValues || []).map(item => [item.code, item.value]));
    const candidateMap = new Map(
      (sample.candidateValues || []).map(item => [item.code, item.value])
    );
    const truthMap = new Map((sample.groundTruthValues || []).map(item => [item.code, item.value]));
    const codes = task.value?.fieldCodeList || [
      ...new Set([...baselineMap.keys(), ...candidateMap.keys(), ...truthMap.keys()]),
    ];
    const hasGroundTruth = Boolean(sample.groundTruthValues);
    return codes.map(fieldCode => {
      const labelDiff = sample.labelDiff;
      return {
        fieldCode,
        fieldName: fieldLabel(fieldCode),
        baselineValue: baselineMap.get(fieldCode),
        candidateValue: candidateMap.get(fieldCode),
        groundTruthValue: truthMap.get(fieldCode),
        hasGroundTruth,
        baselineError:
          Boolean(labelDiff?.baselineChangedCodes.includes(fieldCode)) ||
          (hasGroundTruth && !sample.baselineValues),
        candidateError:
          Boolean(
            labelDiff &&
            (labelDiff.candidateChangedCodes === undefined ||
              labelDiff.candidateChangedCodes.includes(fieldCode))
          ) ||
          (hasGroundTruth && !sample.candidateValues),
      };
    });
  });

  const sampleVerdict = (sample: EvaluationTaskSample) => {
    if (sample.annotationStatus !== 3 || !sample.labelDiff) {
      return '-';
    }
    const baselineError = sample.labelDiff.baselineChangedCodes.length > 0;
    const candidateError =
      sample.labelDiff.candidateChangedCodes === undefined ||
      sample.labelDiff.candidateChangedCodes.length > 0;
    if (!baselineError && candidateError) {
      return 'Baseline 胜';
    }
    if (baselineError && !candidateError) {
      return '推理模型胜';
    }
    if (!baselineError && !candidateError) {
      return '均正确';
    }
    return '均错误';
  };

  const candidateErrorFields = (sample: EvaluationTaskSample) => {
    if (sample.annotationStatus !== 3 || !sample.labelDiff) return [];
    return sample.labelDiff.candidateChangedCodes ?? task.value?.fieldCodeList ?? [];
  };

  const candidateErrorFieldText = (sample: EvaluationTaskSample) =>
    candidateErrorFields(sample).map(fieldLabel).join('、');

  const sampleSequence = (sample: EvaluationTaskSample) => {
    const index = sampleData.value.findIndex(item => item.id === sample.id);
    return (samplePagination.pageIndex - 1) * samplePagination.pageSize + Math.max(index, 0) + 1;
  };

  const openSampleDrawer = (sample: EvaluationTaskSample) => {
    selectedSample.value = sample;
    sampleDrawerVisible.value = true;
  };

  const selectedSampleIndex = computed(() => {
    if (!selectedSample.value) return -1;
    return sampleData.value.findIndex(
      sample => String(sample.id) === String(selectedSample.value?.id)
    );
  });
  const selectedSampleGlobalIndex = computed(() => {
    if (selectedSampleIndex.value < 0) return -1;
    return (samplePagination.pageIndex - 1) * samplePagination.pageSize + selectedSampleIndex.value;
  });
  const detailPositionText = computed(() => {
    if (selectedSampleGlobalIndex.value < 0 || sampleTotal.value === 0) return '-';
    return `${selectedSampleGlobalIndex.value + 1} / ${sampleTotal.value}`;
  });
  const canNavigatePrevious = computed(() => selectedSampleGlobalIndex.value > 0);
  const canNavigateNext = computed(
    () =>
      selectedSampleGlobalIndex.value >= 0 &&
      selectedSampleGlobalIndex.value < sampleTotal.value - 1
  );

  const navigateSample = async (direction: -1 | 1) => {
    if (!selectedSample.value || detailNavigationLoading.value) return;
    const currentIndex = selectedSampleIndex.value;
    if (currentIndex < 0) return;
    const targetIndex = currentIndex + direction;
    if (targetIndex >= 0 && targetIndex < sampleData.value.length) {
      selectedSample.value = sampleData.value[targetIndex];
      return;
    }

    const targetPage = samplePagination.pageIndex + direction;
    if (targetPage < 1 || targetPage > Math.ceil(sampleTotal.value / samplePagination.pageSize)) {
      return;
    }
    detailNavigationLoading.value = true;
    try {
      await fetchSamplesPage(targetPage);
      const nextSample =
        direction > 0 ? sampleData.value[0] : sampleData.value[sampleData.value.length - 1];
      if (nextSample) selectedSample.value = nextSample;
    } catch {
      ElMessage.error('样本详情加载失败');
    } finally {
      detailNavigationLoading.value = false;
    }
  };

  const openReport = async () => {
    if (!task.value?.report) return;
    reportDrawerVisible.value = true;
    reportLoading.value = true;
    try {
      activeReport.value = await evaluationApi.getEvaluationReport(task.value.id);
    } catch {
      reportDrawerVisible.value = false;
      ElMessage.error('评测报告加载失败');
    } finally {
      reportLoading.value = false;
    }
  };

  const browseCandidateBadcases = async (fieldCode: number) => {
    reportDrawerVisible.value = false;
    sampleFilters.inferenceStatus = '';
    sampleFilters.annotationStatus = '';
    sampleFilters.hasModelDiff = '';
    sampleFilters.candidateBadcaseFieldCode = fieldCode;
    samplePagination.pageIndex = 1;
    samplePagination.prePageIndex = 0;
    await fetchSamples();
    await nextTick();
    samplesSectionRef.value?.scrollIntoView({ behavior: 'smooth', block: 'start' });
    ElMessage.success(`已筛选“${fieldLabel(fieldCode)}”候选模型 Badcase`);
  };

  const currentStatusLabel = computed(() => {
    if (!task.value) return '-';
    if (task.value.reportGenerating) return '报告生成中';
    return evaluationTaskStatusMap[task.value.status] || '未知状态';
  });
  const taskStatusTone = computed(() => {
    if (!task.value) return 'draft';
    if (task.value.status === 8) return 'complete';
    if ([2, 6].includes(task.value.status) || task.value.reportGenerating) return 'running';
    if ([5, 7].includes(task.value.status)) return 'ready';
    return 'draft';
  });
  const modelDiffRate = computed(() => {
    const total = task.value?.inferenceSummary?.totalCount || 0;
    if (!total) return 0;
    const diffCount = task.value?.report?.metrics.modelDiffCount ?? modelDiffTotal.value;
    const rate = (diffCount / total) * 100;
    return Number.isInteger(rate) ? rate : Number(rate.toFixed(1));
  });
  const evaluationFields = computed(() => {
    if (!task.value?.fieldCodeList?.length) return '-';
    return task.value.fieldCodeList.map(fieldLabel).join('、');
  });
  const workflowStages = computed<WorkflowStage[]>(() => {
    const status = task.value?.status || 1;
    const reportDone = status === 8 && Boolean(task.value?.report);
    const reportRunning = Boolean(task.value?.reportGenerating);
    const annotationStarted = Boolean(task.value?.annotation && task.value.annotation.status !== 1);
    const annotationDone = task.value?.annotation?.status === 5;
    const stageState = (started: boolean, done: boolean): WorkflowStage['state'] => {
      if (done) return 'done';
      if (started) return 'current';
      return 'pending';
    };
    return [
      { label: '草稿', description: '配置评估范围', state: status > 1 ? 'done' : 'current' },
      {
        label: '模型推理',
        description: '生成候选结果并自动完成后台比较',
        state: stageState(status >= 2, status >= 5),
      },
      {
        label: '人工标注',
        description: reportDone && !annotationStarted ? '本次评测已跳过' : '人工真值确认',
        state:
          reportDone && !annotationStarted ? 'done' : stageState(annotationStarted, annotationDone),
      },
      {
        label: '生成报告',
        description: '沉淀评测结论',
        state: stageState(reportRunning || reportDone, reportDone),
      },
    ];
  });

  const isWorkflowLineDone = (index: number) =>
    workflowStages.value[index + 1]?.state !== 'pending';

  const actionGuide = computed<ActionGuide>(() => {
    const current = task.value;
    if (!current) {
      return { kind: 'wait', title: '正在加载任务', description: '', tone: 'running' };
    }
    if (current.report) {
      return {
        kind: 'derive',
        title: '评测已完成，可以迭代下一轮评测集',
        description: '报告与样本结果已生成。您可以查看下方明细，或基于本次结果迭代下一轮评测集。',
        hint: `报告生成于 ${formatDateTime(current.report.generatedAt)}，包含 ${formatNumber(current.report.metrics.comparableCount)} 条可比较样本。`,
        action: '迭代新评测集',
        tone: 'success',
      };
    }
    if (current.reportGenerating) {
      return {
        kind: 'wait',
        title: '报告正在生成',
        description: '系统正在汇总准确率、差异字段与人工标注结果，完成后页面会自动更新。',
        hint: '当前无需操作，你可以先浏览样本明细。',
        tone: 'running',
      };
    }
    if ((current.status === 5 || current.status === 6) && current.annotation?.status === 6) {
      return {
        kind: 'annotationRetry',
        title: '人工标注工单创建失败',
        description: '首次抽取的样本已保留，重试会使用同一批样本创建全新的标注工单。',
        hint: current.annotation.lastError
          ? `失败原因：${current.annotation.lastError}`
          : '旧标注工单不会被复用。',
        action: '重试创建标注工单',
        tone: 'default',
      };
    }
    if (current.status === 1) {
      return {
        kind: 'inference',
        title: '配置已就绪，开始新模型推理',
        description:
          '启动后，系统会对评测集中的全部样本执行新模型推理，并持续更新每条样本的处理状态。',
        hint: '请确认推理模型与评测字段无误。',
        action: '开始推理',
        tone: 'default',
      };
    }
    if (current.status === 2) {
      return {
        kind: 'wait',
        title: '模型正在处理评测样本',
        description: `已完成 ${formatNumber(current.inferenceSummary?.terminalCount)} / ${formatNumber(current.inferenceSummary?.totalCount)} 条；每条推理结束后会自动计算并保存新旧模型差异。`,
        hint: '点击【更新推理进度】按钮，刷新推理进度.',
        tone: 'running',
      };
    }
    if (current.status === 5) {
      const canAnnotate = !current.annotation || current.annotation.status === 1;
      if (canAnnotate && annotationCandidateTotal.value > 0) {
        return {
          kind: 'annotation',
          title: '模型推理已完成，建议抽样进行人工确认',
          description: `发现 ${formatNumber(modelDiffTotal.value)} 条差异样本，其中 ${formatNumber(annotationCandidateTotal.value)} 条可发起标注。人工标注可进一步判断新旧模型谁更准确。`,
          hint: '如本次只关注模型差异分布，也可以跳过人工标注直接生成报告。',
          action: '发起人工标注',
          tone: 'default',
        };
      }
      if (current.annotation && current.annotation.status !== 1) {
        return {
          kind: 'wait',
          title: '人工标注工单正在准备',
          description: '系统已接收标注请求，正在创建并派发工单，完成后会自动进入标注阶段。',
          hint: current.annotation.externalTaskId
            ? `外部标注工单：#${current.annotation.externalTaskId}`
            : undefined,
          tone: 'running',
        };
      }
      return {
        kind: 'report',
        title: modelDiffTotal.value === 0 ? '模型结果一致，可以生成报告' : '模型推理已完成',
        description: '系统将根据当前基线结果与推理模型识别结果生成报告，报告只能生成一次。',
        action: '生成评测报告',
        tone: 'default',
      };
    }
    if (current.status === 6) {
      return {
        kind: 'wait',
        title: '等待人工标注结果回导',
        description: `已回导 ${formatNumber(current.annotation?.validCount)} / ${formatNumber(current.annotation?.sampleCount)} 条有效标注；回流时会自动计算人工真值、基线结果与新模型的差异。`,
        hint: current.annotation?.externalTaskId
          ? `外部标注工单：#${current.annotation.externalTaskId}`
          : '标注工单正在创建。',
        tone: 'running',
      };
    }
    return {
      kind: 'report',
      title: '所有结果已就绪，生成最终评测报告',
      description: '报告将汇总推理模型与基线结果的准确表现、差异字段和人工标注结论。',
      hint: '报告只能生成一次。',
      action: '生成评测报告',
      tone: 'default',
    };
  });

  const showDirectReportAction = computed(
    () => actionGuide.value.kind === 'annotation' && !task.value?.reportGenerating
  );

  const fetchSamplesPage = async (pageIndex: number) => {
    if (!task.value) return;
    const result = await evaluationApi.getEvaluationTaskSamples({
      taskId: task.value.id,
      pageIndex,
      pageSize: samplePagination.pageSize,
      prePageIndex:
        pageIndex === samplePagination.pageIndex
          ? samplePagination.prePageIndex
          : samplePagination.pageIndex,
      inferenceStatus: sampleFilters.inferenceStatus || undefined,
      annotationStatus: sampleFilters.annotationStatus || undefined,
      hasModelDiff:
        typeof sampleFilters.hasModelDiff === 'boolean' ? sampleFilters.hasModelDiff : undefined,
      candidateBadcaseFieldCode: sampleFilters.candidateBadcaseFieldCode,
    });
    sampleData.value = result.data || [];
    sampleTotal.value = Number(result.totalCount || 0);
    samplePagination.prePageIndex = samplePagination.pageIndex;
    samplePagination.pageIndex = pageIndex;
  };

  const fetchSamples = async () => {
    if (!task.value) return;
    sampleLoading.value = true;
    try {
      await fetchSamplesPage(samplePagination.pageIndex);
    } catch {
      ElMessage.error('样本明细加载失败');
    } finally {
      sampleLoading.value = false;
    }
  };

  const fetchDiffSampleTotals = async () => {
    if (!task.value || task.value.status < 5) {
      modelDiffTotal.value = 0;
      annotationCandidateTotal.value = 0;
      return;
    }
    try {
      const [allDiffResult, candidateResult] = await Promise.all([
        evaluationApi.getEvaluationTaskSamples({
          taskId: task.value.id,
          pageIndex: 1,
          pageSize: 1,
          prePageIndex: 0,
          hasModelDiff: true,
        }),
        evaluationApi.getEvaluationTaskSamples({
          taskId: task.value.id,
          pageIndex: 1,
          pageSize: 1,
          prePageIndex: 0,
          annotationStatus: 'NOT_REQUIRED',
          hasModelDiff: true,
        }),
      ]);
      modelDiffTotal.value = Number(allDiffResult.totalCount || 0);
      annotationCandidateTotal.value = Number(candidateResult.totalCount || 0);
    } catch {
      modelDiffTotal.value = Number(task.value.report?.metrics.modelDiffCount || 0);
      annotationCandidateTotal.value = 0;
    }
  };

  const querySamples = () => {
    samplePagination.pageIndex = 1;
    samplePagination.prePageIndex = 0;
    fetchSamples();
  };

  const resetSampleFilters = () => {
    sampleFilters.inferenceStatus = '';
    sampleFilters.annotationStatus = '';
    sampleFilters.hasModelDiff = '';
    sampleFilters.candidateBadcaseFieldCode = undefined;
    querySamples();
  };

  const handleSampleSizeChange = () => {
    samplePagination.pageIndex = 1;
    samplePagination.prePageIndex = 0;
    fetchSamples();
  };

  const loadWorkbench = async () => {
    pageLoading.value = true;
    loadError.value = false;
    try {
      task.value = await evaluationApi.getEvaluationTask(taskId.value);
      const [setResult, modelsResult] = await Promise.allSettled([
        evaluationApi.getEvaluationSet(task.value.setId),
        evaluationApi.getModelEngineVersions(),
      ]);
      if (setResult.status === 'fulfilled') evaluationSet.value = setResult.value;
      if (modelsResult.status === 'fulfilled') {
        modelLookup.value = Object.fromEntries(
          modelsResult.value.map(model => [String(model.id), model])
        );
      }
      await Promise.all([fetchSamples(), fetchDiffSampleTotals()]);
    } catch {
      loadError.value = true;
      task.value = undefined;
    } finally {
      pageLoading.value = false;
    }
  };

  const refreshTask = async (showFeedback = false) => {
    if (!task.value) return;
    const previousStatus = task.value.status;
    const hadReport = Boolean(task.value.report);
    try {
      task.value = await evaluationApi.getEvaluationTask(task.value.id);
      if (task.value.status !== previousStatus || Boolean(task.value.report) !== hadReport) {
        await Promise.all([fetchSamples(), fetchDiffSampleTotals()]);
      }
      if (showFeedback) ElMessage.success('状态已更新');
    } catch {
      if (showFeedback) ElMessage.error('状态刷新失败');
    }
  };

  const refreshWorkbench = async () => {
    refreshing.value = true;
    try {
      const refreshingInference = task.value?.status === 2 && userStore.canWriteScope;
      if (refreshingInference && task.value) {
        await evaluationApi.refreshInferenceSummary(task.value.id);
      }
      await refreshTask();
      await Promise.all([fetchSamples(), fetchDiffSampleTotals()]);
      ElMessage.success(refreshingInference ? '推理进度已更新' : '状态已更新');
    } catch {
      ElMessage.error(task.value?.status === 2 ? '推理进度更新失败' : '状态刷新失败');
    } finally {
      refreshing.value = false;
    }
  };

  const confirmAndRun = async (
    title: string,
    description: string,
    request: () => Promise<unknown>
  ) => {
    try {
      await ElMessageBox.confirm(description, title, {
        type: 'warning',
        confirmButtonText: '确认',
        cancelButtonText: '取消',
      });
    } catch {
      return;
    }
    actionLoading.value = true;
    try {
      await request();
      ElMessage.success(`${title}已提交`);
      await refreshTask();
    } catch {
      ElMessage.error(`${title}失败，请刷新状态后重试`);
    } finally {
      actionLoading.value = false;
    }
  };

  const annotationDialogVisible = ref(false);
  const annotationSampleCount = ref<number>();
  const openAnnotationDialog = () => {
    annotationSampleCount.value = Math.min(annotationCandidateTotal.value, 500);
    annotationDialogVisible.value = true;
  };

  const submitAnnotation = async () => {
    if (!task.value || !annotationSampleCount.value) return;
    actionLoading.value = true;
    try {
      const externalTaskId = await evaluationApi.createAnnotation(
        task.value.id,
        annotationSampleCount.value
      );
      ElMessage.success(`标注工单 #${externalTaskId} 已创建`);
      annotationDialogVisible.value = false;
      await refreshTask();
    } catch {
      ElMessage.error('标注工单创建失败，请刷新任务状态后重试');
    } finally {
      actionLoading.value = false;
    }
  };

  const retryAnnotation = async () => {
    if (!task.value?.annotation?.sampleCount) return;
    actionLoading.value = true;
    try {
      const externalTaskId = await evaluationApi.createAnnotation(
        task.value.id,
        task.value.annotation.sampleCount
      );
      ElMessage.success(`标注工单 #${externalTaskId} 已创建`);
      await refreshTask();
    } catch {
      ElMessage.error('标注工单重试失败，可稍后再次手动重试');
      await refreshTask();
    } finally {
      actionLoading.value = false;
    }
  };

  const generateReport = () => {
    if (!task.value) return;
    confirmAndRun(
      '生成评测报告',
      '报告生成后将永久冻结，不可覆盖或重新生成。确认使用当前结果生成报告吗？',
      () => evaluationApi.generateReport(task.value!.id)
    );
  };

  const deriveDialogVisible = ref(false);
  const deriving = ref(false);
  const deriveFormRef = ref<FormInstance>();
  const deriveForm = reactive<EvaluationSetDeriveRequest>({
    taskId: '',
    name: '',
    description: '',
    baselineDerivationType: 'CANDIDATE_WITH_GROUND_TRUTH',
  });
  const deriveRules: FormRules = {
    name: [
      { required: true, message: '请输入新评测集名称', trigger: 'blur' },
      { max: 100, message: '名称不能超过 100 个字符', trigger: 'blur' },
    ],
    baselineDerivationType: [{ required: true, message: '请选择基线生成方式', trigger: 'change' }],
  };

  const openDeriveDialog = () => {
    if (!task.value) return;
    deriveForm.taskId = task.value.id;
    const modelLabel = formatModel(task.value.taskConfig.candidateModelId);
    deriveForm.name = `评测集-${modelLabel}`.slice(0, 100);
    deriveForm.baselineDerivationType =
      task.value.annotation?.status === 5 ? 'CANDIDATE_WITH_GROUND_TRUTH' : 'CANDIDATE_ONLY';
    deriveDialogVisible.value = true;
  };

  const resetDeriveForm = () => {
    deriveForm.taskId = '';
    deriveForm.name = '';
    deriveForm.description = '';
    deriveForm.baselineDerivationType = 'CANDIDATE_WITH_GROUND_TRUTH';
    deriveFormRef.value?.clearValidate();
  };

  const submitDerive = async () => {
    const valid = await deriveFormRef.value?.validate().catch(() => false);
    if (!valid) return;
    deriving.value = true;
    try {
      const setId = await evaluationApi.deriveEvaluationSet({
        ...deriveForm,
        name: deriveForm.name.trim(),
        description: deriveForm.description?.trim() || undefined,
        baselineDerivationType: deriveForm.baselineDerivationType as BaselineDerivationType,
      });
      ElMessage.success(`评测集 #${setId} 已开始生成`);
      deriveDialogVisible.value = false;
      router.push('/evaluation/sets');
    } catch {
      ElMessage.error('评测集迭代失败，请确认报告与候选结果状态');
    } finally {
      deriving.value = false;
    }
  };

  const handlePrimaryAction = () => {
    if (!task.value) return;
    const kind = actionGuide.value.kind;
    if (kind === 'annotation') return openAnnotationDialog();
    if (kind === 'annotationRetry') return retryAnnotation();
    if (kind === 'report') return generateReport();
    if (kind === 'derive') return openDeriveDialog();
    if (kind === 'inference') {
      return confirmAndRun(
        '开始推理',
        '启动后，系统会对评测集中的全部样本执行候选模型推理。确认继续吗？',
        () => evaluationApi.startInference(task.value!.id)
      );
    }
  };

  const goBack = () => router.push('/evaluation/tasks');
  let pollingTimer: number | undefined;

  watch(
    taskId,
    currentTaskId => {
      task.value = undefined;
      evaluationSet.value = undefined;
      sampleData.value = [];
      sampleTotal.value = 0;
      modelDiffTotal.value = 0;
      annotationCandidateTotal.value = 0;
      loadError.value = false;
      if (currentTaskId) {
        void loadWorkbench();
      } else {
        void router.replace('/evaluation/tasks');
      }
    },
    { immediate: true }
  );

  onMounted(() => {
    pollingTimer = window.setInterval(() => {
      if (task.value && ([2, 6].includes(task.value.status) || task.value.reportGenerating)) {
        refreshTask();
      }
    }, 12000);
  });

  onBeforeUnmount(() => {
    if (pollingTimer) window.clearInterval(pollingTimer);
  });
</script>

<style scoped lang="scss">
  .workbench-page {
    height: 100%;
    min-height: 0;
    padding: 20px 24px 40px;
    overflow-y: auto;
    color: #303133;
  }

  .cockpit-topline,
  .task-title-row,
  .model-journey,
  .field-line,
  .cockpit-metrics,
  .cockpit-metric,
  .samples-heading,
  .table-pagination {
    display: flex;
    align-items: center;
  }

  .task-cockpit {
    padding: 4px 0 18px;
    border-bottom: 1px solid #e4e7ed;
  }

  .cockpit-topline {
    justify-content: space-between;
    gap: 24px;
  }

  .task-identity {
    min-width: 0;
  }

  .task-title-row {
    min-width: 0;
    gap: 12px;

    h1 {
      min-width: 0;
      overflow: hidden;
      margin: 0;
      font-size: 23px;
      font-weight: 650;
      text-overflow: ellipsis;
      white-space: nowrap;
    }
  }

  .header-actions {
    display: flex;
    flex: 0 0 auto;
    gap: 8px;
  }

  .workflow-card,
  .samples-card {
    border: 1px solid #ebeef5;
    border-radius: 8px;
    background: #fff;
  }

  .section-kicker {
    display: block;
    margin-bottom: 8px;
    color: #909399;
    font-size: 12px;
    font-weight: 500;
    letter-spacing: 0.08em;
  }

  .status-badge {
    display: inline-flex;
    align-items: center;
    flex: 0 0 auto;
    gap: 7px;

    i {
      width: 7px;
      height: 7px;
      border-radius: 50%;
      background: currentcolor;
    }
  }

  .status-badge {
    padding: 6px 10px;
    border-radius: 4px;
    color: #606266;
    background: #f4f4f5;
    font-size: 14px;
    font-weight: 600;

    &.is-running {
      color: #a26704;
      background: #fdf6ec;

      i {
        box-shadow: 0 0 0 4px rgba(230, 162, 60, 0.13);
      }
    }

    &.is-ready {
      color: #2f6eb5;
      background: #ecf5ff;
    }

    &.is-complete {
      color: #2c7a52;
      background: #edf7f2;
    }
  }

  .model-journey {
    min-width: 0;
    flex: 1;
    gap: 0;
    margin-top: 22px;
  }

  .evaluation-set-endpoint {
    min-width: 0;
    max-width: 320px;

    span,
    strong {
      display: block;
    }

    span {
      margin-bottom: 5px;
      color: #909399;
      font-size: 12px;
      font-weight: 500;
      letter-spacing: 0.04em;
    }

    strong {
      overflow: hidden;
      color: #606266;
      font-size: 15px;
      font-weight: 500;
      text-overflow: ellipsis;
      white-space: nowrap;
    }
  }

  .dataset-divider {
    width: 1px;
    height: 34px;
    flex: 0 0 1px;
    margin: 6px 28px 0;
    background: #dcdfe6;
  }

  .model-endpoint {
    min-width: 0;
    max-width: 320px;

    span,
    strong {
      display: block;
    }

    span {
      margin-bottom: 5px;
      color: #909399;
      font-size: 12px;
      font-weight: 500;
      letter-spacing: 0.04em;
    }

    strong {
      overflow: hidden;
      color: #303133;
      font-size: 16px;
      font-weight: 600;
      text-overflow: ellipsis;
      white-space: nowrap;
    }

    &.is-candidate strong {
      color: #337ecc;
    }
  }

  .model-connector {
    position: relative;
    width: 72px;
    height: 1px;
    flex: 0 0 72px;
    margin: 19px 18px 0;
    background: #c6d8ee;

    i {
      position: absolute;
      top: -3px;
      right: 0;
      width: 7px;
      height: 7px;
      border-top: 1px solid #7da6d7;
      border-right: 1px solid #7da6d7;
      transform: rotate(45deg);
    }
  }

  .field-line {
    min-width: 0;
    gap: 12px;
    margin-top: 20px;
    color: #909399;
    font-size: 13px;

    strong {
      overflow: hidden;
      color: #303133;
      font-size: 14px;
      font-weight: 500;
      line-height: 1.6;
      text-overflow: ellipsis;
      white-space: nowrap;
    }
  }

  .cockpit-metrics {
    margin-top: 17px;
    padding-top: 15px;
    border-top: 1px solid #ebeef5;
    flex-wrap: wrap;
    gap: 0;
  }

  .cockpit-metric {
    position: relative;
    gap: 8px;
    padding: 0 24px;

    &:first-child {
      padding-left: 0;
    }

    & + &::before {
      position: absolute;
      top: 2px;
      bottom: 2px;
      left: 0;
      width: 1px;
      background: #dcdfe6;
      content: '';
    }

    > span {
      color: #909399;
      font-size: 13px;
    }

    strong {
      color: #303133;
      font-size: 19px;
      font-weight: 600;

      &.is-interactive {
        cursor: help;
        text-decoration: underline;
        text-decoration-color: #c0c4cc;
        text-decoration-style: dotted;
        text-underline-offset: 4px;
      }
    }
  }

  .page-header,
  .header-main,
  .overview-heading,
  .samples-heading,
  .table-pagination {
    display: flex;
    align-items: center;
  }

  .page-header {
    justify-content: space-between;
    gap: 24px;
    margin-bottom: 16px;
  }

  .header-main {
    min-width: 0;
    gap: 12px;

    h1 {
      overflow: hidden;
      margin: 0;
      font-size: 21px;
      font-weight: 600;
      text-overflow: ellipsis;
      white-space: nowrap;
    }
  }

  .overview-card {
    overflow: hidden;
    padding: 24px;
    border: 1px solid var(--el-border-color-lighter);
    border-radius: 8px;
    background: #fff;
  }

  .overview-heading {
    .section-kicker {
      margin-bottom: 0;
      color: #7c8798;
    }
  }

  .overview-metrics {
    display: grid;
    grid-template-columns: repeat(4, minmax(0, 1fr));
    margin-top: 12px;
    border-top: 1px solid var(--el-border-color-lighter);
    border-bottom: 1px solid var(--el-border-color-lighter);
  }

  .overview-metric {
    min-width: 0;
    padding: 20px;

    & + & {
      border-left: 1px solid var(--el-border-color-lighter);
    }

    span,
    strong,
    small {
      display: block;
    }

    span {
      color: #667085;
      font-size: 13px;
      font-weight: 500;
    }

    strong {
      margin-top: 7px;
      color: #1f2329;
      font-size: 28px;
      font-weight: 650;
      line-height: 1.2;
      letter-spacing: -0.035em;
    }

    small {
      margin-top: 5px;
      overflow: hidden;
      color: #98a2b3;
      font-size: 12px;
      text-overflow: ellipsis;
      white-space: nowrap;
    }
  }

  .overview-context {
    display: grid;
    grid-template-columns: minmax(160px, 0.8fr) minmax(360px, 1.6fr) minmax(180px, 1fr);
    gap: 0;
    margin: 20px 0 0;
    padding: 18px 0 0;
    border-top: 1px solid #edf0f5;
  }

  .context-item {
    min-width: 0;
    padding: 0 22px;

    &:first-child {
      padding-left: 0;
    }

    & + & {
      border-left: 1px solid #edf0f5;
    }

    dt,
    dd {
      min-width: 0;
      margin: 0;
    }

    dt {
      margin-bottom: 8px;
      color: #98a2b3;
      font-size: 12px;
      font-weight: 500;
    }

    dd {
      overflow: hidden;
      color: #344054;
      font-size: 14px;
      font-weight: 600;
      line-height: 1.6;
      text-overflow: ellipsis;
      white-space: nowrap;
    }
  }

  .model-route {
    display: flex;
    align-items: center;
    gap: 10px;
  }

  .context-item.is-models {
    display: flex;
    align-items: center;

    .model-route {
      width: 100%;
    }
  }

  .model-node {
    min-width: 0;
    flex: 1;

    small,
    strong {
      display: block;
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;
    }

    small {
      margin-bottom: 2px;
      color: #98a2b3;
      font-size: 10px;
      font-weight: 500;
      letter-spacing: 0.03em;
      text-transform: uppercase;
    }

    strong {
      color: #1f2937;
      font-size: 13px;
      font-weight: 600;
    }

    &.is-candidate strong {
      color: #1f2937;
    }
  }

  .model-route-arrow {
    position: relative;
    width: 32px;
    height: 1px;
    flex: 0 0 32px;
    background: #cbd5e1;

    i {
      position: absolute;
      top: -3px;
      right: 0;
      width: 7px;
      height: 7px;
      border-top: 1px solid #94a3b8;
      border-right: 1px solid #94a3b8;
      transform: rotate(45deg);
    }
  }

  .workflow-guide-grid {
    display: grid;
    grid-template-columns: minmax(0, 1fr) minmax(0, 1fr);
    gap: 14px;
    margin-top: 14px;
  }

  .workflow-card {
    padding: 22px 24px;
  }

  .card-heading h2 {
    margin: 0;
    font-size: 16px;
    font-weight: 600;
  }

  .workflow {
    display: flex;
    align-items: stretch;
    flex-direction: column;
    margin-top: 20px;
    padding-left: 2px;
  }

  .workflow-stage {
    display: flex;
    min-width: 0;
    flex: 0 0 auto;
    align-items: center;
    gap: 12px;
    color: #a8abb2;

    .stage-marker {
      display: inline-flex;
      width: 28px;
      height: 28px;
      flex: 0 0 auto;
      align-items: center;
      justify-content: center;
      border: 1px solid #dcdfe6;
      border-radius: 50%;
      background: #fff;
      font-size: 12px;
    }

    strong,
    span {
      display: block;
    }

    strong {
      color: #909399;
      font-size: 13px;
      font-weight: 600;
    }

    div > span {
      margin-top: 3px;
      font-size: 12px;
    }

    &.is-current {
      color: #409eff;

      .stage-marker {
        border-color: #409eff;
        color: #fff;
        background: #409eff;
        box-shadow: 0 0 0 4px rgba(64, 158, 255, 0.1);
      }

      strong {
        color: #303133;
      }
    }

    &.is-done {
      color: #36a269;

      .stage-marker {
        border-color: #36a269;
        color: #fff;
        background: #36a269;
      }

      strong {
        color: #606266;
      }
    }
  }

  .workflow-line {
    width: 1px;
    height: 18px;
    flex: 0 0 18px;
    margin: 3px 0 3px 14px;
    background: #dcdfe6;

    &.is-done {
      background: #7cc9a1;
    }
  }

  .action-card {
    display: grid;
    grid-template-columns: auto minmax(0, 1fr);
    align-content: center;
    align-items: start;
    gap: 18px;
    padding: 22px 24px;
    border: 1px solid #d9ecff;
    border-radius: 8px;
    background: linear-gradient(110deg, #f7fbff 0%, #fff 72%);

    &.is-running {
      border-color: #faecd8;
      background: linear-gradient(110deg, #fdf8ef 0%, #fff 72%);

      .action-icon {
        color: #c78009;
        background: #faecd8;

        :deep(svg) {
          animation: spin 1.2s linear infinite;
        }
      }
    }

    &.is-success {
      border-color: #d9eee3;
      background: linear-gradient(110deg, #f2faf6 0%, #fff 72%);

      .action-icon {
        color: #2c7a52;
        background: #d9eee3;
      }
    }
  }

  .action-icon {
    display: inline-flex;
    width: 42px;
    height: 42px;
    align-items: center;
    justify-content: center;
    border-radius: 8px;
    color: #337ecc;
    background: #d9ecff;
    font-size: 21px;
  }

  .action-content {
    h2 {
      margin: 0;
      font-size: 16px;
      font-weight: 600;
    }

    p {
      margin: 7px 0 0;
      color: #606266;
      font-size: 13px;
      line-height: 1.6;
    }

    .section-kicker {
      margin-bottom: 5px;
    }
  }

  .action-hint {
    margin-top: 6px;
    color: #909399;
    font-size: 12px;
  }

  .action-buttons {
    display: flex;
    grid-column: 2;
    align-items: center;
    flex-wrap: wrap;
    gap: 8px;

    :deep(.el-button + .el-button) {
      margin-left: 0;
    }
  }

  .action-arrow {
    margin-left: 7px;
  }

  .samples-card {
    margin-top: 14px;
    padding: 22px 24px 18px;
  }

  .samples-heading {
    justify-content: space-between;
    gap: 24px;

    h2 {
      margin: 0;
      font-size: 17px;
      font-weight: 600;
    }

    p {
      margin: 6px 0 0;
      color: #909399;
      font-size: 12px;
    }
  }

  .sample-total {
    flex: 0 0 auto;
    color: #606266;
    font-size: 13px;
  }

  .sample-filters {
    display: flex;
    flex-wrap: wrap;
    gap: 10px;
    margin: 20px 0 14px;
    padding: 14px;
    border-radius: 6px;
    background: #f7f8fa;

    :deep(.el-select) {
      width: 160px;
    }
  }

  .sample-table {
    border-top: 1px solid #ebeef5;

    :deep(.el-table__header th) {
      height: 46px;
      color: #606266;
      font-size: 13px;
      font-weight: 600;
      background: #fafafa;
    }

    :deep(.el-table__cell) {
      padding: 14px 0;
      font-size: 14px;
    }
  }

  .sample-status {
    color: #909399;
    font-size: 12px;

    &.is-running {
      color: #b2760b;
    }

    &.is-complete {
      color: #2c7a52;
    }
  }

  .table-pagination {
    justify-content: flex-end;
    padding-top: 18px;
  }

  .detail-drawer-header,
  .detail-navigation,
  .comparison-heading {
    display: flex;
    align-items: center;
    gap: 16px;
  }

  .detail-drawer-header {
    justify-content: space-between;

    > span {
      color: #303133;
      font-size: 17px;
      font-weight: 600;
    }
  }

  .detail-navigation {
    color: #909399;
    font-size: 13px;

    :deep(.el-button) {
      margin-left: 0;
      font-size: 13px;
    }
  }

  .detail-navigation-bottom {
    justify-content: center;
    margin-top: auto;
    padding-top: 32px;
    padding-bottom: 8px;
  }

  .sample-detail {
    display: grid;
    grid-template-columns: minmax(360px, 40%) minmax(0, 1fr);
    gap: 32px;
    min-height: calc(100vh - 130px);
  }

  .sample-preview {
    display: flex;
    min-width: 0;
    align-items: center;
    justify-content: center;
    padding-right: 32px;
    border-right: 1px solid #e8edf3;
  }

  .comparison-panel {
    display: flex;
    min-width: 0;
    flex-direction: column;
  }

  .comparison-heading {
    justify-content: space-between;
    margin-bottom: 16px;

    h3 {
      margin: 0;
      color: #1f2329;
      font-size: 18px;
      font-weight: 600;
    }

    .error-legend {
      display: inline-flex;
      align-items: center;
      gap: 7px;
      color: #909399;
      font-size: 13px;

      i {
        width: 7px;
        height: 7px;
        flex: 0 0 auto;
        border-radius: 50%;
        background: var(--el-color-danger);
      }
    }
  }

  .detail-image {
    width: 100%;
    height: min(72vh, 720px);
    min-height: 460px;
    border: 1px solid #e3e8ef;
    border-radius: 8px;
    background: #f6f8fa;
  }

  .detail-image-error {
    display: flex;
    width: 100%;
    height: 100%;
    align-items: center;
    justify-content: center;
    color: #a8abb2;
    font-size: 12px;
  }

  .comparison-table {
    overflow: hidden;
    border: 1px solid var(--el-border-color-lighter);
    border-radius: 8px;
  }

  .detail-meta {
    display: grid;
    grid-template-columns: repeat(2, minmax(0, 1fr));
    gap: 12px 24px;
    margin: 16px 0 0;
    padding: 14px 16px;
    border: 1px solid var(--el-border-color-lighter);
    border-radius: 8px;
    background: #fafbfd;

    > div {
      min-width: 0;
    }

    dt {
      margin-bottom: 5px;
      color: #909399;
      font-size: 12px;
    }

    dd {
      margin: 0;
      color: #303133;
      font-size: 13px;
      line-height: 1.5;
      overflow-wrap: anywhere;
    }
  }

  .comparison-row {
    display: grid;
    grid-template-columns: minmax(120px, 0.7fr) repeat(3, minmax(150px, 1fr));
    border-top: 1px solid var(--el-border-color-lighter);

    > span,
    > strong {
      min-width: 0;
      padding: 17px 16px;
      border-left: 1px solid var(--el-border-color-lighter);
      overflow-wrap: anywhere;
      font-size: 14px;
      line-height: 1.6;
    }

    > :first-child {
      border-left: 0;
    }

    > strong {
      color: #556278;
      font-weight: 600;
      background: #fafbfd;
    }

    &.is-header {
      border-top: 0;
      color: #606266;
      background: var(--el-fill-color-light);

      span {
        padding-top: 14px;
        padding-bottom: 14px;
        font-size: 13px;
        font-weight: 600;
      }
    }

    &.has-baseline-error > span:nth-child(2),
    &.has-candidate-error > span:nth-child(3) {
      color: var(--el-color-danger);
      font-weight: 600;
      background: var(--el-color-danger-light-9);
      box-shadow: inset 3px 0 0 var(--el-color-danger-light-5);
    }
  }

  .comparison-column-title {
    display: flex;
    flex-direction: column;
    gap: 3px;

    small {
      overflow: hidden;
      color: #909399;
      font-size: 12px;
      font-weight: 400;
      text-overflow: ellipsis;
      white-space: nowrap;
    }
  }

  .report-drawer-body {
    min-height: calc(100vh - 130px);
    padding: 0 6px 24px;
  }

  .dialog-intro {
    margin-bottom: 20px;
    padding: 12px 14px;
    border-radius: 5px;
    color: #606266;
    font-size: 13px;
    line-height: 1.6;
    background: #f5f7fa;
  }

  .input-tip {
    margin-left: 10px;
    color: #a8abb2;
    font-size: 12px;
  }

  @keyframes spin {
    to {
      transform: rotate(360deg);
    }
  }

  @media (max-width: 1100px) {
    .overview-metrics {
      grid-template-columns: repeat(2, minmax(0, 1fr));
    }

    .overview-metric:nth-child(3),
    .overview-metric:nth-child(4) {
      border-top: 1px solid var(--el-border-color-lighter);
    }

    .overview-metric:nth-child(3) {
      border-left: 0;
    }

    .overview-context {
      grid-template-columns: minmax(160px, 0.8fr) minmax(360px, 1.6fr);
    }

    .context-item.is-fields {
      grid-column: 1 / -1;
      margin-top: 16px;
      padding: 16px 0 0;
      border-top: 1px solid #edf0f5;
      border-left: 0;
    }

    .model-connector {
      width: 42px;
      flex-basis: 42px;
      margin-right: 12px;
      margin-left: 12px;
    }

    .dataset-divider {
      margin-right: 16px;
      margin-left: 16px;
    }

    .cockpit-metric {
      padding-right: 16px;
      padding-left: 16px;
    }
  }

  @media (max-width: 760px) {
    .workbench-page {
      padding: 16px;
    }

    .page-header {
      align-items: flex-start;
      flex-direction: column;
      gap: 12px;
    }

    .header-main {
      width: 100%;
    }

    .cockpit-topline {
      align-items: flex-start;
    }

    .samples-heading {
      align-items: flex-start;
      flex-direction: column;
    }

    .overview-card {
      padding: 18px;
    }

    .overview-heading {
      align-items: flex-start;
    }

    .overview-metrics {
      grid-template-columns: 1fr;
    }

    .overview-metric {
      padding-top: 14px;
      padding-bottom: 14px;

      & + & {
        border-left: 0;
      }

      &:not(:first-child) {
        border-top: 1px solid var(--el-border-color-lighter);
      }
    }

    .overview-context {
      grid-template-columns: 1fr;
    }

    .context-item {
      padding: 0;

      & + &,
      &.is-fields {
        margin-top: 14px;
        padding-top: 14px;
        border-top: 1px solid #edf0f5;
        border-left: 0;
      }
    }

    .model-route-arrow {
      width: 24px;
      flex-basis: 24px;
    }

    .task-title-row {
      align-items: flex-start;
      flex-direction: column;
      gap: 8px;
    }

    .model-journey {
      overflow-x: auto;
      padding-bottom: 4px;
    }

    .evaluation-set-endpoint,
    .model-endpoint {
      flex: 0 0 180px;
    }

    .model-connector {
      flex-basis: 42px;
    }

    .field-line {
      align-items: flex-start;
      flex-direction: column;
      gap: 4px;

      strong {
        white-space: normal;
      }
    }

    .workflow-guide-grid {
      grid-template-columns: 1fr;
    }

    .cockpit-metrics {
      align-items: stretch;
      row-gap: 14px;
    }

    .cockpit-metric {
      width: 50%;
      padding: 0 12px;

      &:nth-child(odd) {
        padding-left: 0;
      }

      & + &::before {
        display: none;
      }
    }

    .action-card {
      grid-template-columns: auto 1fr;
    }

    .action-buttons {
      grid-column: 1 / -1;
      align-items: stretch;
    }

    .sample-filters :deep(.el-select) {
      width: 100%;
    }

    .sample-detail {
      grid-template-columns: 1fr;
    }

    .sample-preview {
      min-height: 320px;
    }

    .detail-image {
      min-height: 320px;
      height: 58vh;
    }

    .sample-preview {
      padding-right: 0;
      padding-bottom: 24px;
      border-right: 0;
      border-bottom: 1px solid #e8edf3;
    }

    .comparison-table {
      overflow-x: auto;
    }

    .comparison-heading {
      align-items: flex-start;
      flex-direction: column;
      gap: 8px;
    }

    .comparison-row {
      min-width: 720px;
    }
  }
</style>
