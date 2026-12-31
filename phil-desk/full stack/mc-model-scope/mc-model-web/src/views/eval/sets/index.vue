<template>
  <div class="evaluation-page">
    <div class="page-heading">
      <div>
        <h1>评测集管理</h1>
      </div>
      <el-button
        v-if="userStore.canWriteScope"
        v-permission="PERMISSION_CODE.EVAL_SET_EDIT"
        type="primary"
        :icon="Upload"
        @click="openImportDialog"
        >导入评测集</el-button
      >
    </div>

    <el-card shadow="never" class="filter-card">
      <el-form :model="filters" inline>
        <el-form-item label="评测集名称">
          <el-input
            v-model="filters.name"
            clearable
            placeholder="请输入名称"
            @keyup.enter="handleQuery"
          />
        </el-form-item>
        <el-form-item class="filter-actions">
          <el-button type="primary" :loading="loading" @click="handleQuery">查询</el-button>
          <el-button @click="handleReset">重置</el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <el-card shadow="never" class="table-card">
      <el-table v-loading="loading" :data="tableData" row-key="id">
        <el-table-column prop="name" label="名称" min-width="180" show-overflow-tooltip />
        <el-table-column label="Baseline 模型" min-width="210" show-overflow-tooltip>
          <template #default="{ row }">
            {{ formatModel(row.baselineModelId) }}
          </template>
        </el-table-column>
        <el-table-column label="来源" width="110">
          <template #default="{ row }">
            {{ evaluationSetSourceMap[row.sourceType as number] || '-' }}
          </template>
        </el-table-column>
        <el-table-column label="状态" width="110">
          <template #default="{ row }">
            <el-tooltip
              :disabled="!row.importError"
              :content="row.importError || ''"
              placement="top"
            >
              <span>{{ evaluationSetStatusMap[row.importStatus as number] || '-' }}</span>
            </el-tooltip>
          </template>
        </el-table-column>
        <el-table-column prop="sampleCount" label="样本数" width="110" align="right">
          <template #default="{ row }">{{ formatNumber(row.sampleCount as number) }}</template>
        </el-table-column>
        <el-table-column label="源文件" width="100" align="center">
          <template #default="{ row }">
            <el-button
              v-if="userStore.canExportScope && row.ossUrl"
              v-permission="PERMISSION_CODE.EVAL_SET_LIST"
              link
              type="primary"
              @click="downloadSourceFile(row as EvaluationSet)"
            >
              下载
            </el-button>
            <el-button
              v-else-if="row.importStatus === 2 && [1, 3, 4].includes(row.sourceType)"
              v-permission="PERMISSION_CODE.EVAL_SET_EDIT"
              link
              type="primary"
              @click="generateSourceFile(row as EvaluationSet)"
            >
              生成
            </el-button>
            <span v-else>-</span>
          </template>
        </el-table-column>
        <el-table-column prop="description" label="备注" min-width="150" show-overflow-tooltip />
        <el-table-column label="创建时间" width="170">
          <template #default="{ row }">{{ formatDateTime(row.createTime as string) }}</template>
        </el-table-column>
        <el-table-column label="操作" fixed="right" width="160" align="center">
          <template #default="{ row }">
            <el-button
              link
              type="primary"
              v-permission="PERMISSION_CODE.EVAL_TASK_LIST"
              :disabled="row.importStatus !== 2"
              @click="viewTaskFromSet(row as EvaluationSet)"
            >
              查看任务
            </el-button>
            <el-button
              v-if="
                userStore.canWriteScope &&
                row.importStatus === 3 &&
                row.sourceType === 1 &&
                hasOnlineImportRequest(row.id)
              "
              v-permission="PERMISSION_CODE.EVAL_SET_EDIT"
              link
              type="primary"
              @click="retryOnlineImport(row as EvaluationSet)"
            >
              重试
            </el-button>
            <el-button
              v-if="
                userStore.canWriteScope &&
                row.importStatus === 3 &&
                row.sourceType === 4 &&
                hasManualImportRequest(row.id)
              "
              v-permission="PERMISSION_CODE.EVAL_SET_EDIT"
              link
              type="primary"
              @click="retryManualImport(row as EvaluationSet)"
            >
              重试
            </el-button>
            <el-button
              v-if="userStore.canWriteScope"
              v-permission="PERMISSION_CODE.EVAL_SET_EDIT"
              link
              type="danger"
              :loading="deletingSetId === row.id"
              :disabled="row.importStatus === 1 || deletingSetId !== null"
              @click="deleteSet(row as EvaluationSet)"
            >
              删除
            </el-button>
          </template>
        </el-table-column>
        <template #empty>
          <el-empty description="暂无评测集" :image-size="72" />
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
      v-model="importDialogVisible"
      title="导入评测集"
      width="600px"
      destroy-on-close
      @closed="resetImportForm"
    >
      <el-form
        ref="importFormRef"
        :model="importForm"
        :rules="importRules"
        :validate-on-rule-change="false"
        label-width="130px"
      >
        <el-form-item label="导入方式">
          <el-radio-group v-model="importMode">
            <el-radio value="excel">离线导入</el-radio>
            <el-radio value="online">线上模型识别</el-radio>
            <el-radio value="manual">线上人工识别</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="评测集名称" prop="name">
          <el-input
            v-model="importForm.name"
            maxlength="100"
            show-word-limit
            placeholder="请输入评测集名称"
          />
        </el-form-item>
        <el-form-item label="评估类型" prop="evaluationType">
          <el-radio-group v-model="importForm.evaluationType">
            <el-radio value="EXTRACTION">识别</el-radio>
            <el-radio value="CLASSIFICATION" :disabled="importMode !== 'excel'">分类</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item
          v-if="importForm.evaluationType && importMode !== 'manual'"
          label="Baseline 模型"
          prop="baselineModelId"
        >
          <el-select
            v-model="importForm.baselineModelId"
            filterable
            remote
            clearable
            :remote-method="searchBaselineModels"
            :loading="modelVersionsLoading"
            :placeholder="importMode === 'online' ? '请选择 Baseline 模型' : '请选择（选填）'"
            @change="handleBaselineModelChange"
          >
            <el-option
              v-for="model in modelVersions"
              :key="model.id"
              :label="formatModelVersion(model)"
              :value="model.id"
            />
          </el-select>
        </el-form-item>
        <template v-if="importMode === 'excel'">
          <el-form-item label="Excel 文件" required>
            <el-upload
              v-model:file-list="uploadFiles"
              drag
              action="#"
              :auto-upload="false"
              :limit="1"
              accept=".xls,.xlsx"
              :on-exceed="handleFileExceed"
            >
              <el-icon class="upload-icon"><UploadFilled /></el-icon>
              <div class="el-upload__text">拖放文件到此处，或<em>点击选择</em></div>
              <template #tip>
                <div class="el-upload__tip">
                  支持 .xls / .xlsx，首行必须含“图片地址”和至少一个识别字段，最多 200,000 行
                </div>
                <div v-if="excelHeaderExample" class="form-tip excel-header-example">
                  表头支持项：{{ excelHeaderExample }}
                </div>
              </template>
            </el-upload>
          </el-form-item>
        </template>
        <template v-else>
          <el-form-item
            v-if="importMode === 'online' && importForm.baselineModelId"
            label="导入字段"
            prop="fieldCodeList"
          >
            <el-select
              v-model="importForm.fieldCodeList"
              multiple
              filterable
              collapse-tags
              collapse-tags-tooltip
              :disabled="!importForm.baselineModelId"
              placeholder="请选择导入字段"
            >
              <el-option
                v-for="option in baselineFieldOptions"
                :key="option.value"
                :label="option.label"
                :value="option.value"
              />
            </el-select>
          </el-form-item>
          <el-form-item
            v-if="importMode === 'manual' && importForm.evaluationType"
            label="导入字段"
            prop="fieldCodeList"
          >
            <el-select
              v-model="importForm.fieldCodeList"
              multiple
              filterable
              collapse-tags
              collapse-tags-tooltip
              placeholder="请选择导入字段"
            >
              <el-option
                v-for="option in manualEvaluationFieldOptions"
                :key="option.value"
                :label="option.label"
                :value="option.value"
              />
            </el-select>
          </el-form-item>
          <el-form-item label="单据创建时间" required>
            <el-date-picker
              v-model="onlineDateRange"
              type="datetimerange"
              format="YYYY-MM-DD HH:mm:ss"
              value-format="YYYY-MM-DD HH:mm:ss"
              range-separator="至"
              start-placeholder="开始时间"
              end-placeholder="结束时间"
              :default-time="defaultOnlineDateTime"
              unlink-panels
              style="width: 100%"
            />
          </el-form-item>
          <template v-if="importMode === 'manual'">
            <el-form-item label="最终识别角色" prop="manualIdentifyOwner">
              <el-radio-group v-model="importForm.manualIdentifyOwner">
                <el-radio
                  v-for="option in manualIdentifyOwnerOptions"
                  :key="option.value"
                  :value="option.value"
                  >{{ option.label }}</el-radio
                >
              </el-radio-group>
            </el-form-item>
            <el-form-item label="主流程状态" prop="mainProcessStatus">
              <el-radio-group v-model="importForm.mainProcessStatus">
                <el-radio
                  v-for="option in manualMainProcessStatusOptions"
                  :key="option.value"
                  :value="option.value"
                  >{{ option.label }}</el-radio
                >
              </el-radio-group>
              <el-button
                v-if="importForm.mainProcessStatus !== ''"
                link
                type="primary"
                class="clear-filter-button"
                @click="importForm.mainProcessStatus = ''"
              >
                清空
              </el-button>
            </el-form-item>
            <el-form-item label="AI识别状态" prop="aiIdentifyStatus">
              <el-radio-group v-model="importForm.aiIdentifyStatus">
                <el-radio
                  v-for="option in aiIdentifyStatusOptions"
                  :key="option.value"
                  :value="option.value"
                  >{{ option.label }}</el-radio
                >
              </el-radio-group>
              <el-button
                v-if="importForm.aiIdentifyStatus !== ''"
                link
                type="primary"
                class="clear-filter-button"
                @click="importForm.aiIdentifyStatus = ''"
              >
                清空
              </el-button>
            </el-form-item>
            <el-form-item label="消费积分状态" prop="consumeStatus">
              <el-radio-group v-model="importForm.consumeStatus">
                <el-radio
                  v-for="option in consumeStatusOptions"
                  :key="option.value"
                  :value="option.value"
                  >{{ option.label }}</el-radio
                >
              </el-radio-group>
              <el-button
                v-if="importForm.consumeStatus !== ''"
                link
                type="primary"
                class="clear-filter-button"
                @click="importForm.consumeStatus = ''"
              >
                清空
              </el-button>
            </el-form-item>
          </template>
          <el-form-item label="项目" prop="mallIdList">
            <el-select
              ref="mallSelectRef"
              v-model="importForm.mallIdList"
              multiple
              filterable
              remote
              clearable
              collapse-tags
              collapse-tags-tooltip
              :remote-method="searchMalls"
              :loading="mallSearchLoading"
              placeholder="输入项目名称或 ID 搜索"
              style="width: 100%"
              @change="handleMallChange"
            >
              <el-option
                v-for="project in mallOptions"
                :key="project.mallId"
                :label="`[${project.mallId}]${project.mallName}`"
                :value="project.mallId"
              />
            </el-select>
          </el-form-item>
          <el-form-item label="抽样数量" required>
            <el-input-number
              v-model="importForm.sampleCount"
              :min="1"
              :max="200000"
              :step="100"
              controls-position="right"
              placeholder="请输入抽样数量"
              style="width: 100%"
            />
          </el-form-item>
        </template>
        <el-form-item label="备注" prop="description">
          <el-input
            v-model="importForm.description"
            type="textarea"
            :rows="3"
            maxlength="2000"
            show-word-limit
            placeholder="请输入备注（选填）"
          />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="importDialogVisible = false">取消</el-button>
        <el-button
          v-permission="PERMISSION_CODE.EVAL_SET_EDIT"
          type="primary"
          :loading="importing"
          @click="submitImport"
          >开始导入</el-button
        >
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
  import { computed, nextTick, onMounted, reactive, ref, watch } from 'vue';
  import { Upload, UploadFilled } from '@element-plus/icons-vue';
  import {
    ElMessage,
    ElMessageBox,
    type FormInstance,
    type FormRules,
    type SelectInstance,
    type UploadUserFile,
  } from 'element-plus';
  import { useRouter } from 'vue-router';
  import evaluationApi from '@/apis/evaluation';
  import { DEFAULT_PAGINATION } from '@/utils/constant/pagination';
  import {
    aiIdentifyStatusOptions,
    classificationFieldCodes,
    consumeStatusOptions,
    evaluationSetSourceMap,
    evaluationSetStatusMap,
    extractionFieldCodes,
    fieldNameMap,
    formatDateTime,
    manualMainProcessStatusOptions,
    manualEvaluationFieldOptions,
    manualIdentifyOwnerOptions,
  } from '@/config/evaluation';
  import { storage } from '@/utils/storage';
  import { useUserStore } from '@s/modules/user';
  import { PERMISSION_CODE } from '@/utils/constant/permission';
  import type {
    EvaluationSet,
    EvaluationType,
    ManualEvaluationSetCreateRequest,
    ManualEvaluationSetRetryRequest,
    MallSimple,
    ModelEngineVersion,
    OnlineEvaluationSetCreateRequest,
    OnlineEvaluationSetRetryRequest,
    ResourceId,
  } from '@/types/evaluation';

  defineOptions({ name: 'EvaluationSetList' });
  definePage({
    name: 'EvaluationSetList',
    path: '/evaluation/sets',
    meta: { title: '评测集' },
  });

  const router = useRouter();
  const userStore = useUserStore();
  const loading = ref(false);
  const deletingSetId = ref<ResourceId | null>(null);
  const tableData = ref<EvaluationSet[]>([]);
  const total = ref(0);
  const filters = reactive({
    name: '',
  });
  const pagination = reactive({
    pageIndex: DEFAULT_PAGINATION.page,
    pageSize: DEFAULT_PAGINATION.pageSize,
    prePageIndex: 0,
  });

  const fetchList = async () => {
    loading.value = true;
    try {
      const result = await evaluationApi.getEvaluationSetList({
        pageIndex: pagination.pageIndex,
        pageSize: pagination.pageSize,
        prePageIndex: pagination.prePageIndex,
        name: filters.name.trim() || undefined,
      });
      tableData.value = result.data || [];
      total.value = Number(result.totalCount || 0);
      pagination.prePageIndex = pagination.pageIndex;
    } catch {
      ElMessage.error('评测集列表加载失败');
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
    handleQuery();
  };

  const handleSizeChange = () => {
    pagination.pageIndex = 1;
    pagination.prePageIndex = 0;
    fetchList();
  };

  const deleteSet = async (row: EvaluationSet) => {
    try {
      await ElMessageBox.confirm(
        `确定删除评测集“${row.name}”吗？删除后将从评测集列表和新建任务选项中隐藏。`,
        '删除评测集',
        { type: 'warning', confirmButtonText: '删除', cancelButtonText: '取消' }
      );
    } catch {
      return;
    }
    deletingSetId.value = row.id;
    try {
      await evaluationApi.deleteEvaluationSet(row.id);
      ElMessage.success('评测集已删除');
      await fetchList();
    } catch {
      ElMessage.error('评测集删除失败，请稍后再试');
    } finally {
      deletingSetId.value = null;
    }
  };

  const formatNumber = (value?: number) => Number(value || 0).toLocaleString('zh-CN');

  const viewTaskFromSet = (row: EvaluationSet) => {
    router.push({ path: '/evaluation/tasks', query: { evaluationSetId: String(row.id) } });
  };

  /** 使用浏览器原生下载，避免在前端把大 Excel 读取成 blob 后再复制一份。 */
  const downloadSourceFile = (row: EvaluationSet) => {
    if (!row.ossUrl) {
      ElMessage.warning('源文件尚未上传完成');
      return;
    }
    const link = document.createElement('a');
    link.href = evaluationApi.getEvaluationSetDownloadUrl(row.id);
    link.style.display = 'none';
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
  };

  /** 后台异步生成；结果不在列表轮询，后续正常刷新时由 ossUrl 决定按钮。 */
  const generateSourceFile = async (row: EvaluationSet) => {
    try {
      await evaluationApi.generateEvaluationSetSourceFile(row.id);
      ElMessage.success('后台努力生成中，请稍后刷新');
    } catch {
      // 生成失败由后端静默落库，前端不展示失败提示。
    }
  };

  const importDialogVisible = ref(false);
  const importing = ref(false);
  const importFormRef = ref<FormInstance>();
  const uploadFiles = ref<UploadUserFile[]>([]);
  type ImportMode = 'excel' | 'online' | 'manual';
  interface ImportFormState {
    name: string;
    description: string;
    evaluationType: EvaluationType | '';
    baselineModelId: ResourceId | '';
    fieldCodeList: number[];
    createTimeStart: string;
    createTimeEnd: string;
    sampleCount: number | undefined;
    mallIdList: ResourceId[];
    mainProcessStatus: number | '';
    manualIdentifyOwner: number | '';
    aiIdentifyStatus: number | '';
    consumeStatus: number | '';
  }
  const importMode = ref<ImportMode>('excel');
  const importForm = reactive<ImportFormState>({
    name: '',
    description: '',
    evaluationType: '',
    baselineModelId: '',
    fieldCodeList: [],
    createTimeStart: '',
    createTimeEnd: '',
    sampleCount: undefined,
    mallIdList: [],
    mainProcessStatus: '',
    manualIdentifyOwner: '',
    aiIdentifyStatus: '',
    consumeStatus: '',
  });
  const onlineDateRange = ref<[string, string] | null>(null);
  const mallOptions = ref<MallSimple[]>([]);
  const mallSearchLoading = ref(false);
  const mallSelectRef = ref<SelectInstance>();
  const modelVersions = ref<ModelEngineVersion[]>([]);
  const modelVersionLookup = ref<Record<string, ModelEngineVersion>>({});
  const modelVersionsLoading = ref(false);
  let modelVersionRequestSequence = 0;
  const defaultOnlineDateTime: [Date, Date] = [
    new Date(2000, 0, 1, 0, 0, 0),
    new Date(2000, 0, 1, 23, 59, 59),
  ];
  const onlineRequestStorageKey = 'evaluation-set-online-import-requests';
  const manualRequestStorageKey = 'evaluation-set-manual-import-requests';
  const importRules = computed<FormRules>(() => ({
    name: [
      { required: true, message: '请输入评测集名称', trigger: 'blur' },
      { max: 100, message: '名称不能超过 100 个字符', trigger: 'blur' },
    ],
    evaluationType: [{ required: true, message: '请选择评估类型', trigger: 'change' }],
    baselineModelId:
      importMode.value === 'online'
        ? [{ required: true, message: '请选择 Baseline 模型', trigger: 'change' }]
        : [],
    fieldCodeList:
      importMode.value === 'online' || importMode.value === 'manual'
        ? [
            {
              required: true,
              type: 'array',
              min: 1,
              message: importMode.value === 'manual' ? '请选择评测字段' : '请选择导入字段',
              trigger: 'change',
            },
          ]
        : [],
    manualIdentifyOwner:
      importMode.value === 'manual'
        ? [{ required: true, message: '请选择最终识别角色', trigger: 'change' }]
        : [],
  }));

  const formatModelVersion = (model: ModelEngineVersion) => `${model.modelName}[${model.version}]`;

  const formatModel = (modelId?: ResourceId) => {
    if (modelId === undefined || modelId === null || modelId === '') return '-';
    const model = modelVersionLookup.value[String(modelId)];
    return model ? formatModelVersion(model) : '-';
  };

  const cacheModelVersions = (models: ModelEngineVersion[]) => {
    const next = { ...modelVersionLookup.value };
    models.forEach(model => {
      next[String(model.id)] = model;
    });
    modelVersionLookup.value = next;
  };

  const loadModelVersionsForDisplay = async () => {
    try {
      cacheModelVersions((await evaluationApi.getModelEngineVersions()) || []);
    } catch {
      ElMessage.warning('Baseline 模型名称加载失败');
    }
  };

  const searchBaselineModels = async (modelName = '') => {
    if (!importForm.evaluationType) {
      modelVersions.value = [];
      return;
    }
    const requestSequence = ++modelVersionRequestSequence;
    modelVersionsLoading.value = true;
    try {
      const result = await evaluationApi.getModelEngineVersions(
        modelName.trim() || undefined,
        importForm.evaluationType
      );
      cacheModelVersions(result || []);
      if (requestSequence === modelVersionRequestSequence) modelVersions.value = result || [];
    } catch {
      if (requestSequence === modelVersionRequestSequence) {
        modelVersions.value = [];
        ElMessage.error('Baseline 模型列表加载失败');
      }
    } finally {
      if (requestSequence === modelVersionRequestSequence) modelVersionsLoading.value = false;
    }
  };

  const selectedBaselineModel = computed(() =>
    importForm.baselineModelId
      ? modelVersionLookup.value[String(importForm.baselineModelId)]
      : undefined
  );

  const baselineFieldOptions = computed(() => {
    const seen = new Set<number>();
    return (selectedBaselineModel.value?.fieldCodes || [])
      .filter(field => {
        if (
          !Number.isInteger(field.code) ||
          !extractionFieldCodes.has(field.code) ||
          seen.has(field.code)
        )
          return false;
        seen.add(field.code);
        return true;
      })
      .map(field => ({
        value: field.code,
        label: fieldNameMap[field.code] || field.outField || `字段 ${field.code}`,
      }));
  });

  const excelHeaderExample = computed(() => {
    const fieldCodes =
      importForm.evaluationType === 'CLASSIFICATION'
        ? classificationFieldCodes
        : importForm.evaluationType === 'EXTRACTION'
          ? extractionFieldCodes
          : undefined;
    if (!fieldCodes) return '';

    const fieldHeaders = [...fieldCodes]
      .sort((left, right) => left - right)
      .map(code => fieldNameMap[code])
      .filter(Boolean);
    return ['图片地址', ...fieldHeaders].join('、');
  });

  const handleBaselineModelChange = () => {
    importForm.fieldCodeList = [];
  };

  const openImportDialog = () => {
    resetImportForm();
    importDialogVisible.value = true;
  };

  const resetImportForm = () => {
    importMode.value = 'excel';
    importForm.name = '';
    importForm.description = '';
    importForm.evaluationType = '';
    importForm.baselineModelId = '';
    importForm.fieldCodeList = [];
    importForm.createTimeStart = '';
    importForm.createTimeEnd = '';
    importForm.sampleCount = undefined;
    importForm.mallIdList = [];
    importForm.mainProcessStatus = '';
    importForm.manualIdentifyOwner = '';
    importForm.aiIdentifyStatus = '';
    importForm.consumeStatus = '';
    onlineDateRange.value = null;
    mallOptions.value = [];
    uploadFiles.value = [];
    modelVersions.value = [];
    importFormRef.value?.clearValidate();
  };

  const handleFileExceed = () => {
    ElMessage.warning('每次只能导入一个 Excel 文件');
  };

  const searchMalls = async (searchKey = '') => {
    const keyword = searchKey.trim();
    if (!keyword) {
      const selectedIds = new Set(importForm.mallIdList.map(String));
      mallOptions.value = mallOptions.value.filter(mall => selectedIds.has(String(mall.mallId)));
      return;
    }
    mallSearchLoading.value = true;
    try {
      const result = await evaluationApi.getMallSimpleList(keyword);
      const selectedIds = new Set(importForm.mallIdList.map(String));
      const selectedOptions = mallOptions.value.filter(mall =>
        selectedIds.has(String(mall.mallId))
      );
      const merged = [...selectedOptions, ...(result || [])];
      const seen = new Set<string>();
      mallOptions.value = merged.filter(mall => {
        const key = String(mall.mallId);
        if (seen.has(key)) return false;
        seen.add(key);
        return true;
      });
    } catch {
      mallOptions.value = [];
      ElMessage.error('项目列表加载失败');
    } finally {
      mallSearchLoading.value = false;
    }
  };

  const handleMallChange = () => {
    nextTick(() => {
      const select = mallSelectRef.value;
      if (!select) return;
      select.states.inputValue = '';
      const input = select.inputRef as unknown as HTMLInputElement | undefined;
      if (input) input.value = '';
    });
  };

  type OnlineImportRequestCache = Record<string, OnlineEvaluationSetCreateRequest>;

  const getOnlineImportRequests = () =>
    storage.get<OnlineImportRequestCache>(onlineRequestStorageKey) || {};

  const saveOnlineImportRequest = (
    setId: ResourceId,
    request: OnlineEvaluationSetCreateRequest
  ) => {
    const requests = getOnlineImportRequests();
    requests[String(setId)] = request;
    storage.set(onlineRequestStorageKey, requests);
  };

  const hasOnlineImportRequest = (setId: ResourceId) =>
    Boolean(getOnlineImportRequests()[String(setId)]);

  type ManualImportRequestCache = Record<string, ManualEvaluationSetCreateRequest>;

  const getManualImportRequests = () =>
    storage.get<ManualImportRequestCache>(manualRequestStorageKey) || {};

  const saveManualImportRequest = (
    setId: ResourceId,
    request: ManualEvaluationSetCreateRequest
  ) => {
    const requests = getManualImportRequests();
    requests[String(setId)] = request;
    storage.set(manualRequestStorageKey, requests);
  };

  const hasManualImportRequest = (setId: ResourceId) =>
    Boolean(getManualImportRequests()[String(setId)]);

  const retryOnlineImport = async (row: EvaluationSet) => {
    const request = getOnlineImportRequests()[String(row.id)];
    if (!request) {
      ElMessage.warning('找不到在线评测集的导入条件，请重新创建');
      return;
    }
    importing.value = true;
    try {
      const retryRequest: OnlineEvaluationSetRetryRequest = { setId: row.id, ...request };
      await evaluationApi.retryOnlineEvaluationSet(retryRequest);
      ElMessage.success('已重新开始导入');
      await fetchList();
    } catch {
      ElMessage.error('重试失败，请稍后再试');
    } finally {
      importing.value = false;
    }
  };

  const retryManualImport = async (row: EvaluationSet) => {
    const request = getManualImportRequests()[String(row.id)];
    if (!request) {
      ElMessage.warning('找不到线上人工识别的导入条件，请重新创建');
      return;
    }
    importing.value = true;
    try {
      const retryRequest: ManualEvaluationSetRetryRequest = { setId: row.id, ...request };
      await evaluationApi.retryManualEvaluationSet(retryRequest);
      ElMessage.success('已重新开始导入');
      await fetchList();
    } catch {
      ElMessage.error('重试失败，请稍后再试');
    } finally {
      importing.value = false;
    }
  };

  const submitImport = async () => {
    const valid = await importFormRef.value?.validate().catch(() => false);
    if (!valid) return;
    if (!importForm.evaluationType) {
      ElMessage.warning('请选择评估类型');
      return;
    }
    if (importMode.value === 'online' || importMode.value === 'manual') {
      if (importForm.fieldCodeList.length === 0) {
        ElMessage.warning(importMode.value === 'manual' ? '请选择评测字段' : '请选择导入字段');
        return;
      }
      if (!onlineDateRange.value || onlineDateRange.value.length !== 2) {
        ElMessage.warning('请选择单据创建时间范围');
        return;
      }
      if (
        importForm.sampleCount === undefined ||
        !Number.isInteger(importForm.sampleCount) ||
        importForm.sampleCount < 1 ||
        importForm.sampleCount > 200000
      ) {
        ElMessage.warning('抽样数量必须是1到200000之间的整数');
        return;
      }
    }
    if (importMode.value === 'manual') {
      if (importForm.manualIdentifyOwner === '') {
        ElMessage.warning('请选择最终识别角色');
        return;
      }
      const [createTimeStart, createTimeEnd] = onlineDateRange.value!;
      const request: ManualEvaluationSetCreateRequest = {
        name: importForm.name.trim(),
        description: importForm.description?.trim() || undefined,
        evaluationType: importForm.evaluationType,
        fieldCodeList: [...importForm.fieldCodeList],
        createTimeStart,
        createTimeEnd,
        sampleCount: importForm.sampleCount!,
        ...(importForm.mainProcessStatus !== ''
          ? { mainProcessStatus: importForm.mainProcessStatus }
          : {}),
        manualIdentifyOwner: [importForm.manualIdentifyOwner],
        ...(importForm.aiIdentifyStatus !== ''
          ? { aiIdentifyStatus: importForm.aiIdentifyStatus }
          : {}),
        ...(importForm.consumeStatus !== '' ? { consumeStatus: importForm.consumeStatus } : {}),
        ...(importForm.mallIdList.length ? { mallIdList: [...importForm.mallIdList] } : {}),
      };
      importing.value = true;
      try {
        const setId = await evaluationApi.createManualEvaluationSet(request);
        saveManualImportRequest(setId, request);
        ElMessage.success(`线上人工识别评测集 ${setId} 已开始导入`);
        importDialogVisible.value = false;
        handleQuery();
      } catch {
        ElMessage.error('线上人工识别评测集导入失败，请稍后再试');
      } finally {
        importing.value = false;
      }
      return;
    }
    if (importMode.value === 'online') {
      if (!importForm.baselineModelId) {
        ElMessage.warning('请选择 Baseline 模型');
        return;
      }
      const [createTimeStart, createTimeEnd] = onlineDateRange.value!;
      const request: OnlineEvaluationSetCreateRequest = {
        name: importForm.name.trim(),
        description: importForm.description?.trim() || undefined,
        evaluationType: importForm.evaluationType,
        baselineModelId: importForm.baselineModelId,
        fieldCodeList: [...importForm.fieldCodeList],
        createTimeStart,
        createTimeEnd,
        sampleCount: importForm.sampleCount!,
        ...(importForm.mallIdList.length ? { mallIdList: [...importForm.mallIdList] } : {}),
      };
      importing.value = true;
      try {
        const setId = await evaluationApi.createOnlineEvaluationSet(request);
        saveOnlineImportRequest(setId, request);
        ElMessage.success(`在线评测集 ${setId} 已开始导入`);
        importDialogVisible.value = false;
        handleQuery();
      } catch {
        ElMessage.error('在线评测集导入失败，请稍后再试');
      } finally {
        importing.value = false;
      }
      return;
    }
    const rawFile = uploadFiles.value[0]?.raw;
    if (!rawFile) {
      ElMessage.warning('请选择 Excel 文件');
      return;
    }
    const fileName = rawFile.name.toLowerCase();
    if (!fileName.endsWith('.xls') && !fileName.endsWith('.xlsx')) {
      ElMessage.warning('仅支持 .xls 或 .xlsx 文件');
      return;
    }
    importing.value = true;
    try {
      const setId = await evaluationApi.createEvaluationSet(
        {
          name: importForm.name.trim(),
          description: importForm.description?.trim() || undefined,
          evaluationType: importForm.evaluationType,
          baselineModelId: importForm.baselineModelId || undefined,
        },
        rawFile
      );
      ElMessage.success(`评测集 ${setId} 已开始导入`);
      importDialogVisible.value = false;
      handleQuery();
    } catch {
      ElMessage.error('评测集导入失败，请检查文件内容');
    } finally {
      importing.value = false;
    }
  };

  watch(
    () => importForm.evaluationType,
    evaluationType => {
      importForm.baselineModelId = '';
      importForm.fieldCodeList = [];
      modelVersions.value = [];
      if (evaluationType && importMode.value !== 'manual') searchBaselineModels();
    }
  );

  watch(importMode, mode => {
    importForm.baselineModelId = '';
    importForm.fieldCodeList = [];
    if (mode !== 'excel' && importForm.evaluationType === 'CLASSIFICATION') {
      importForm.evaluationType = '';
    } else if (mode !== 'manual' && importForm.evaluationType) {
      searchBaselineModels();
    }
    nextTick(() => importFormRef.value?.clearValidate());
  });

  onMounted(() => {
    Promise.all([fetchList(), loadModelVersionsForDisplay()]);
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

    p {
      margin: 5px 0 0;
      color: #909399;
      font-size: 13px;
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

    :deep(.el-input) {
      width: 240px;
    }

    :deep(.el-select) {
      width: 180px;
    }
  }

  .filter-actions {
    float: right;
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

  .dialog-alert {
    margin-bottom: 20px;
  }

  .form-tip {
    margin-top: 6px;
    color: #909399;
    font-size: 12px;
    line-height: 1.5;
  }

  .excel-header-example {
    max-width: 100%;
    white-space: normal;
    overflow-wrap: anywhere;
  }

  .upload-icon {
    font-size: 48px;
    color: #a8abb2;
  }

  @media (max-width: 768px) {
    .evaluation-page {
      padding: 16px;
    }

    .page-heading {
      align-items: flex-start;
      gap: 12px;
    }
  }
</style>
