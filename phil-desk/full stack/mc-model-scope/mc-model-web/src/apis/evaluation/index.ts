import { post, postForm } from '@/apis/request';
import type {
  EvaluationSet,
  EvaluationSetCreateRequest,
  EvaluationSetDeriveRequest,
  EvaluationSetItem,
  EvaluationSetListRequest,
  OnlineEvaluationSetCreateRequest,
  OnlineEvaluationSetRetryRequest,
  ManualEvaluationSetCreateRequest,
  ManualEvaluationSetRetryRequest,
  EvaluationReport,
  EvaluationTask,
  EvaluationTaskCreateRequest,
  EvaluationTaskListRequest,
  EvaluationTaskSample,
  EvaluationTaskSampleListRequest,
  InferenceSummary,
  ModelEngineVersion,
  MallSimple,
  PageRequest,
  Pager,
  ResourceId,
  EvaluationType,
} from '@/types/evaluation';

// 评估系统使用独立网关前缀，避免影响其他业务模块的请求地址。
// 本地开发未配置该变量，仍请求 /model-eval；测试、生产环境请求
// /api/modeleval/model-eval，由网关转发到评估后端。
const EVALUATION_API = `${import.meta.env.VITE_MODEL_EVAL_API_PREFIX || ''}/model-eval`;
const SET_API = `${EVALUATION_API}/evaluation-sets`;
const TASK_API = `${EVALUATION_API}/evaluation-tasks`;
const MODEL_VERSION_API = `${EVALUATION_API}/model-engine-versions`;
const PHOTOBONUS_API = '/api/photobonus';

const getModelEngineVersions = (modelName?: string, evaluationType?: EvaluationType) =>
  post<ModelEngineVersion[]>(`${MODEL_VERSION_API}/all`, { modelName, evaluationType });

const getMallSimpleList = (searchKey?: string) =>
  post<MallSimple[]>(`${PHOTOBONUS_API}/public/getMallSimpleList`, {
    searchKey: searchKey?.trim() || '',
  });

const getEvaluationSetList = (data: EvaluationSetListRequest) =>
  post<Pager<EvaluationSet>>(`${SET_API}/list`, data);

const getAllEvaluationSets = () => post<EvaluationSet[]>(`${SET_API}/all`, {});

const getEvaluationSet = (setId: ResourceId) =>
  post<EvaluationSet>(`${SET_API}/getById`, { setId });

const getEvaluationSetDownloadUrl = (setId: ResourceId) =>
  `${SET_API}/download?setId=${encodeURIComponent(String(setId))}`;

const generateEvaluationSetSourceFile = (setId: ResourceId) =>
  post<void>(`${SET_API}/generateSourceFile`, { setId });

const getEvaluationSetItems = (data: { setId: ResourceId } & PageRequest) =>
  post<Pager<EvaluationSetItem>>(`${SET_API}/itemList`, data);

const createEvaluationSet = (request: EvaluationSetCreateRequest, file: File) => {
  const formData = new FormData();
  formData.append('request', new Blob([JSON.stringify(request)], { type: 'application/json' }));
  formData.append('file', file);
  return postForm<ResourceId>(`${SET_API}/create`, formData);
};

const createOnlineEvaluationSet = (request: OnlineEvaluationSetCreateRequest) =>
  post<ResourceId>(`${SET_API}/createOnline`, request);

const retryOnlineEvaluationSet = (request: OnlineEvaluationSetRetryRequest) =>
  post<void>(`${SET_API}/retryOnline`, request);

const createManualEvaluationSet = (request: ManualEvaluationSetCreateRequest) =>
  post<ResourceId>(`${SET_API}/createManualOnline`, request);

const retryManualEvaluationSet = (request: ManualEvaluationSetRetryRequest) =>
  post<void>(`${SET_API}/retryManualOnline`, request);

const deleteEvaluationSet = (setId: ResourceId) => post<void>(`${SET_API}/delete`, { setId });

const deriveEvaluationSet = (data: EvaluationSetDeriveRequest) =>
  post<ResourceId>(`${SET_API}/derive`, data);

const getEvaluationTaskList = (data: EvaluationTaskListRequest) =>
  post<Pager<EvaluationTask>>(`${TASK_API}/list`, data);

const getEvaluationTask = (taskId: ResourceId) =>
  post<EvaluationTask>(`${TASK_API}/getById`, { taskId });

const getEvaluationTaskSamples = (data: EvaluationTaskSampleListRequest) =>
  post<Pager<EvaluationTaskSample>>(`${TASK_API}/sampleList`, data);

const createEvaluationTask = (data: EvaluationTaskCreateRequest) =>
  post<ResourceId>(`${TASK_API}/create`, data);

const startInference = (taskId: ResourceId) =>
  post<ResourceId>(`${TASK_API}/startInference`, { taskId });

const refreshInferenceSummary = (taskId: ResourceId) =>
  post<InferenceSummary>(`${TASK_API}/refreshInferenceSummary`, { taskId });

const createAnnotation = (taskId: ResourceId, sampleCount: number) =>
  post<number>(`${TASK_API}/createAnnotation`, { taskId, sampleCount });

const generateReport = (taskId: ResourceId) =>
  post<ResourceId>(`${TASK_API}/generateReport`, { taskId });

const getEvaluationReport = (taskId: ResourceId) =>
  post<EvaluationReport>(`${TASK_API}/getReport`, { taskId });

export default {
  getModelEngineVersions,
  getMallSimpleList,
  getEvaluationSetList,
  getAllEvaluationSets,
  getEvaluationSet,
  getEvaluationSetDownloadUrl,
  generateEvaluationSetSourceFile,
  getEvaluationSetItems,
  createEvaluationSet,
  createOnlineEvaluationSet,
  retryOnlineEvaluationSet,
  createManualEvaluationSet,
  retryManualEvaluationSet,
  deleteEvaluationSet,
  deriveEvaluationSet,
  getEvaluationTaskList,
  getEvaluationTask,
  getEvaluationTaskSamples,
  createEvaluationTask,
  startInference,
  refreshInferenceSummary,
  createAnnotation,
  generateReport,
  getEvaluationReport,
};
