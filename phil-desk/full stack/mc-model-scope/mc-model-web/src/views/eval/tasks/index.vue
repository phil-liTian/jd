<template>
  <div class="evaluation-page">
    <div class="page-heading">
      <div>
        <h1>评估任务管理</h1>
      </div>
      <el-button
        v-if="userStore.canWriteScope"
        v-permission="PERMISSION_CODE.EVAL_TASK_EDIT"
        type="primary"
        :icon="Plus"
        @click="openCreateDialog"
        >新建评估任务</el-button
      >
    </div>

    <el-card shadow="never" class="filter-card">
      <el-form :model="filters" inline>
        <el-form-item label="评估任务名称">
          <el-input
            v-model="filters.name"
            clearable
            placeholder="请输入任务名称"
            @keyup.enter="handleQuery"
          />
        </el-form-item>
        <el-form-item label="评测集名称">
          <el-select
            v-model="filters.evaluationSetId"
            clearable
            filterable
            placeholder="全部评测集"
            @change="handleEvaluationSetChange"
          >
            <el-option
              v-for="set in evaluationSets"
              :key="set.id"
              :label="set.name"
              :value="String(set.id)"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="推理模型">
          <el-select
            v-model="filters.candidateModelId"
            clearable
            filterable
            remote
            :remote-method="searchModelVersions"
            :loading="modelVersionsLoading"
            placeholder="全部推理模型"
          >
            <el-option
              v-for="model in modelVersions"
              :key="model.id"
              :label="formatModelVersion(model)"
              :value="model.id"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="任务状态">
          <el-select v-model="filters.status" clearable placeholder="全部状态">
            <el-option
              v-for="option in evaluationTaskStatusOptions"
              :key="option.value"
              :label="option.label"
              :value="option.value"
            />
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" :loading="loading" @click="handleQuery">查询</el-button>
          <el-button @click="handleReset">重置</el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <el-card shadow="never" class="table-card">
      <el-table v-loading="loading" :data="tableData" row-key="id">
        <el-table-column prop="name" label="评估任务名称" min-width="220" show-overflow-tooltip />
        <el-table-column
          prop="evaluationSetName"
          label="评测集"
          min-width="210"
          show-overflow-tooltip
        />
        <el-table-column label="Baseline 模型" min-width="210" show-overflow-tooltip>
          <template #default="{ row }">
            {{ formatBaselineModel(row as EvaluationTask) }}
          </template>
        </el-table-column>
        <el-table-column label="推理模型" min-width="210" show-overflow-tooltip>
          <template #default="{ row }">
            {{ formatModel(row.taskConfig?.candidateModelId) }}
          </template>
        </el-table-column>
        <el-table-column label="状态" width="150">
          <template #default="{ row }">
            <span class="status-text">
              <i :class="['status-dot', `is-${statusTone(row.status as number)}`]" />
              {{ evaluationTaskStatusMap[row.status as number] || '-' }}
            </span>
          </template>
        </el-table-column>
        <el-table-column label="操作" fixed="right" width="120" align="center">
          <template #default="{ row }">
            <el-button
              v-permission="PERMISSION_CODE.EVAL_TASK_LIST"
              link
              type="primary"
              @click="enterWorkbench(row as EvaluationTask)"
            >
              进入工作台
            </el-button>
          </template>
        </el-table-column>
        <template #empty>
          <el-empty description="暂无评估任务" :image-size="72" />
        </template>
      </el-table>

      <div class="pagination-row">
        <el-pagination
          v-model:current-page="pagination.pageIndex"
          v-model:page-size="pagination.pageSize"
          :page-sizes="DEFAULT_PAGINATION.pageSizes"
          :total="total"
          layout="total, sizes, prev, pager, next, jumper"
          @current-change="fetchList"
          @size-change="handleSizeChange"
        />
      </div>
    </el-card>

    <el-dialog
      v-model="createDialogVisible"
      title="新建评估任务"
      width="520px"
      destroy-on-close
      @closed="resetCreateForm"
    >
      <el-form ref="createFormRef" :model="createForm" :rules="createRules" label-width="110px">
        <el-form-item label="评测集" prop="setId">
          <el-select
            v-model="createForm.setId"
            filterable
            placeholder="请选择评测集"
            @change="handleCreateSetChange"
          >
            <el-option
              v-for="set in readyEvaluationSets"
              :key="set.id"
              :label="set.name"
              :value="set.id"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="评估任务名称" prop="name">
          <el-input
            v-model="createForm.name"
            maxlength="100"
            show-word-limit
            placeholder="请输入任务名称"
          />
        </el-form-item>
        <el-form-item label="推理模型" prop="candidateModelId">
          <el-select
            v-model="createForm.candidateModelId"
            filterable
            remote
            :remote-method="searchModelVersions"
            :loading="modelVersionsLoading"
            placeholder="请输入模型名称"
          >
            <el-option
              v-for="model in modelVersions"
              :key="model.id"
              :label="formatModelVersion(model)"
              :value="model.id"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="评测字段" prop="fieldCodeList">
          <el-select
            v-model="createForm.fieldCodeList"
            multiple
            filterable
            collapse-tags
            collapse-tags-tooltip
            placeholder="请选择要评测的字段"
          >
            <el-option
              v-for="option in createFieldOptions"
              :key="option.value"
              :label="option.label"
              :value="option.value"
            />
          </el-select>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="createDialogVisible = false">取消</el-button>
        <el-button
          v-permission="PERMISSION_CODE.EVAL_TASK_EDIT"
          type="primary"
          :loading="creating"
          @click="submitCreate"
          >创建并进入工作台</el-button
        >
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
  import { computed, onMounted, reactive, ref, watch } from 'vue';
  import { Plus, Refresh } from '@element-plus/icons-vue';
  import { ElMessage, type FormInstance, type FormRules } from 'element-plus';
  import { useRoute, useRouter } from 'vue-router';
  import evaluationApi from '@/apis/evaluation';
  import { useUserStore } from '@s/modules/user';
  import { PERMISSION_CODE } from '@/utils/constant/permission';
  import { DEFAULT_PAGINATION } from '@/utils/constant/pagination';
  import {
    evaluationTaskStatusMap,
    evaluationTaskStatusOptions,
    fieldNameMap,
  } from '@/config/evaluation';
  import type {
    EvaluationSet,
    EvaluationTask,
    EvaluationTaskCreateRequest,
    EvaluationTaskStatusName,
    ModelEngineVersion,
    ResourceId,
  } from '@/types/evaluation';

  defineOptions({ name: 'EvaluationTaskList' });
  definePage({
    name: 'EvaluationTaskList',
    path: '/evaluation/tasks',
    meta: { title: '评估任务' },
  });

  const route = useRoute();
  const router = useRouter();
  const userStore = useUserStore();
  const loading = ref(false);
  const tableData = ref<EvaluationTask[]>([]);
  const evaluationSets = ref<EvaluationSet[]>([]);
  const modelVersions = ref<ModelEngineVersion[]>([]);
  const modelVersionLookup = ref<Record<string, ModelEngineVersion>>({});
  const modelVersionsLoading = ref(false);
  let modelVersionRequestSequence = 0;
  const total = ref(0);
  const filters = reactive({
    name: '',
    evaluationSetId: '',
    // 仅用于兼容旧链接和下拉框回填，实际请求优先使用 evaluationSetId。
    evaluationSetName: '',
    candidateModelId: '' as ResourceId | '',
    status: '' as EvaluationTaskStatusName | '',
  });
  const pageInitialized = ref(false);
  const pagination = reactive({
    pageIndex: DEFAULT_PAGINATION.page,
    pageSize: DEFAULT_PAGINATION.pageSize,
    prePageIndex: 0,
  });

  const fetchList = async () => {
    loading.value = true;
    try {
      const result = await evaluationApi.getEvaluationTaskList({
        pageIndex: pagination.pageIndex,
        pageSize: pagination.pageSize,
        prePageIndex: pagination.prePageIndex,
        name: filters.name.trim() || undefined,
        evaluationSetId: filters.evaluationSetId || undefined,
        evaluationSetName: filters.evaluationSetId
          ? undefined
          : filters.evaluationSetName.trim() || undefined,
        candidateModelId: filters.candidateModelId || undefined,
        status: filters.status || undefined,
      });
      tableData.value = result.data || [];
      total.value = Number(result.totalCount || 0);
      pagination.prePageIndex = pagination.pageIndex;
    } catch {
      ElMessage.error('评估任务列表加载失败');
    } finally {
      loading.value = false;
    }
  };

  const handleQuery = () => {
    pagination.pageIndex = 1;
    pagination.prePageIndex = 0;
    fetchList();
  };

  const handleReset = () => {
    filters.name = '';
    filters.evaluationSetId = '';
    filters.evaluationSetName = '';
    filters.candidateModelId = '';
    filters.status = '';
    handleQuery();
  };

  const handleSizeChange = () => {
    pagination.pageIndex = 1;
    pagination.prePageIndex = 0;
    fetchList();
  };

  const fetchEvaluationSets = async () => {
    try {
      evaluationSets.value = await evaluationApi.getAllEvaluationSets();
    } catch {
      ElMessage.error('评测集加载失败');
    }
  };

  const syncEvaluationSetFilterFromRoute = () => {
    const routeSetId =
      typeof route.query.evaluationSetId === 'string' ? route.query.evaluationSetId.trim() : '';
    const routeSetName =
      typeof route.query.evaluationSetName === 'string' ? route.query.evaluationSetName.trim() : '';
    const selectedSet = evaluationSets.value.find(
      set =>
        (routeSetId && String(set.id) === routeSetId) ||
        (!routeSetId && routeSetName && set.name === routeSetName)
    );

    filters.evaluationSetId = selectedSet ? String(selectedSet.id) : routeSetId;
    filters.evaluationSetName = selectedSet?.name || routeSetName;
  };

  const handleEvaluationSetChange = (setId?: string) => {
    const selectedSet = evaluationSets.value.find(set => String(set.id) === String(setId || ''));
    filters.evaluationSetName = selectedSet?.name || '';
  };

  const formatModelVersion = (model: ModelEngineVersion) => `${model.modelName}[${model.version}]`;

  const formatModel = (modelId?: ResourceId) => {
    if (modelId === undefined || modelId === null || modelId === '') return '-';
    const model = modelVersionLookup.value[String(modelId)];
    return model ? formatModelVersion(model) : '-';
  };

  const formatBaselineModel = (task: EvaluationTask) => {
    const set = evaluationSets.value.find(item => String(item.id) === String(task.setId));
    return formatModel(set?.baselineModelId);
  };

  const cacheModelVersions = (models: ModelEngineVersion[]) => {
    const next = { ...modelVersionLookup.value };
    models.forEach(model => {
      next[String(model.id)] = model;
    });
    modelVersionLookup.value = next;
  };

  const searchModelVersions = async (modelName = '') => {
    const requestSequence = ++modelVersionRequestSequence;
    modelVersionsLoading.value = true;
    try {
      const result = await evaluationApi.getModelEngineVersions(modelName.trim() || undefined);
      cacheModelVersions(result || []);
      if (requestSequence === modelVersionRequestSequence) modelVersions.value = result || [];
    } catch {
      if (requestSequence === modelVersionRequestSequence) {
        modelVersions.value = [];
        ElMessage.error('模型列表加载失败');
      }
    } finally {
      if (requestSequence === modelVersionRequestSequence) modelVersionsLoading.value = false;
    }
  };

  const readyEvaluationSets = computed(() =>
    evaluationSets.value.filter(set => set.importStatus === 2)
  );

  const statusTone = (status: number) => {
    if ([2, 6].includes(status)) return 'running';
    if ([5, 7, 8].includes(status)) return 'complete';
    return 'draft';
  };

  const enterWorkbench = (task: EvaluationTask) => {
    router.push({ path: '/evaluation/workbench', query: { id: String(task.id) } });
  };

  const createDialogVisible = ref(false);
  const creating = ref(false);
  const createFormRef = ref<FormInstance>();
  const buildRequestId = () => `eval-ui-${Date.now()}-${Math.random().toString(36).slice(2, 8)}`;
  const createForm = reactive<EvaluationTaskCreateRequest>({
    setId: '',
    name: '',
    fieldCodeList: [],
    requestId: buildRequestId(),
    candidateModelId: '',
  });
  const createRules: FormRules = {
    setId: [{ required: true, message: '请选择评测集', trigger: 'change' }],
    name: [
      { required: true, message: '请输入评估任务名称', trigger: 'blur' },
      { max: 100, message: '任务名称不能超过 100 个字符', trigger: 'blur' },
    ],
    fieldCodeList: [
      { required: true, type: 'array', min: 1, message: '请选择评测字段', trigger: 'change' },
    ],
    candidateModelId: [{ required: true, message: '请选择推理模型', trigger: 'change' }],
  };

  const openCreateDialog = async () => {
    if (evaluationSets.value.length === 0) await fetchEvaluationSets();
    await searchModelVersions();
    const selectedSet = filters.evaluationSetId
      ? evaluationSets.value.find(set => String(set.id) === filters.evaluationSetId)
      : evaluationSets.value.find(set => set.name === filters.evaluationSetName);
    createForm.setId = selectedSet?.id || '';
    createForm.fieldCodeList = [];
    createDialogVisible.value = true;
  };

  const resetCreateForm = () => {
    createForm.setId = '';
    createForm.name = '';
    createForm.fieldCodeList = [];
    createForm.requestId = buildRequestId();
    createForm.candidateModelId = '';
    createFormRef.value?.clearValidate();
  };

  const selectedCreateSet = computed(() =>
    evaluationSets.value.find(set => String(set.id) === String(createForm.setId))
  );
  const createFieldOptions = computed(() => {
    const fieldCodes = selectedCreateSet.value?.fieldCodeList?.length
      ? selectedCreateSet.value.fieldCodeList
      : Object.keys(fieldNameMap).map(Number);
    return fieldCodes.map(code => ({ value: code, label: fieldNameMap[code] || `字段 ${code}` }));
  });

  const handleCreateSetChange = () => {
    createForm.fieldCodeList = [];
  };

  const submitCreate = async () => {
    const valid = await createFormRef.value?.validate().catch(() => false);
    if (!valid) return;
    creating.value = true;
    try {
      const taskId = await evaluationApi.createEvaluationTask({
        ...createForm,
        name: createForm.name.trim(),
        fieldCodeList: [...createForm.fieldCodeList],
        requestId: createForm.requestId.trim(),
      });
      ElMessage.success('评估任务创建成功');
      createDialogVisible.value = false;
      router.push({ path: '/evaluation/workbench', query: { id: String(taskId) } });
    } catch {
      ElMessage.error('评估任务创建失败，请确认评测集状态和请求参数');
    } finally {
      creating.value = false;
    }
  };

  watch(
    () => [route.query.evaluationSetId, route.query.evaluationSetName],
    () => {
      if (!pageInitialized.value) return;
      syncEvaluationSetFilterFromRoute();
      pagination.pageIndex = 1;
      pagination.prePageIndex = 0;
      fetchList();
    }
  );

  onMounted(async () => {
    await Promise.all([fetchEvaluationSets(), searchModelVersions()]);
    syncEvaluationSetFilterFromRoute();
    pageInitialized.value = true;
    fetchList();
    if (route.query.create === '1' && userStore.canWriteScope) {
      openCreateDialog();
      router.replace({
        path: route.path,
        query: filters.evaluationSetId
          ? { evaluationSetId: filters.evaluationSetId }
          : filters.evaluationSetName
            ? { evaluationSetName: filters.evaluationSetName }
            : {},
      });
    }
  });
</script>

<style scoped lang="scss">
  .evaluation-page {
    height: 100%;
    min-height: 0;
    padding: 20px 24px 28px;
    overflow-y: auto;
    color: #303133;
  }

  .page-heading,
  .card-header,
  .pagination-row {
    display: flex;
    align-items: center;
    justify-content: space-between;
  }

  .page-heading {
    margin-bottom: 16px;

    h1 {
      margin: 0;
      font-size: 20px;
      font-weight: 600;
    }
  }

  .filter-card,
  .table-card {
    border-color: #ebeef5;
    border-radius: 6px;
  }

  .filter-card {
    margin-bottom: 12px;

    :deep(.el-card__body) {
      padding: 16px 18px 0;
    }

    :deep(.el-form-item) {
      margin-bottom: 16px;
    }

    :deep(.el-select) {
      width: 210px;
    }
  }

  .table-card {
    :deep(.el-card__header) {
      padding: 13px 18px;
    }

    :deep(.el-card__body) {
      padding: 0 18px 16px;
    }
  }

  .card-header {
    font-weight: 600;
  }

  .pagination-row {
    justify-content: flex-end;
    padding-top: 16px;
  }

  .status-text {
    display: inline-flex;
    align-items: center;
    gap: 8px;
  }

  .status-dot {
    width: 7px;
    height: 7px;
    border-radius: 50%;
    background: #a8abb2;

    &.is-running {
      background: #e6a23c;
      box-shadow: 0 0 0 4px rgba(230, 162, 60, 0.12);
    }

    &.is-complete {
      background: #36a269;
    }
  }

  @media (max-width: 900px) {
    .evaluation-page {
      padding: 16px;
    }
  }
</style>
