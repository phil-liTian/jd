export type ResourceId = number | string;

export interface PageRequest {
  lastId?: ResourceId;
  prePageIndex: number;
  pageIndex: number;
  pageSize: number;
}

export interface Pager<T> {
  pageIndex: number;
  pageSize: number;
  totalCount: number;
  data: T[];
}

export interface BaseResource {
  creatorId: ResourceId;
  creator: string;
  updatorId: ResourceId;
  updator: string;
  createTime: string;
  updateTime: string;
}

export interface FieldValue {
  code: number;
  value: string;
}

export interface ModelEngineVersion extends BaseResource {
  id: ResourceId;
  modelName: string;
  version: string;
  fieldCodes: ModelEngineVersionField[];
}

export interface ModelEngineVersionField {
  code: number;
  mappingField?: string;
  outField?: string;
  saveOnly?: boolean;
}

export interface MallSimple {
  mallId: ResourceId;
  mallName: string;
}

export type EvaluationSetSource = 'ONLINE_MODEL' | 'EXCEL' | 'DERIVE' | 'ONLINE_MANUAL';
export type EvaluationSetStatus = 1 | 2 | 3;

export interface EvaluationSet extends BaseResource {
  id: ResourceId;
  name: string;
  description?: string;
  evaluationType: EvaluationTypeCode;
  sourceType: number;
  ossUrl?: string;
  sampleCount: number;
  importStatus: EvaluationSetStatus;
  importError?: string;
  sourceTaskId?: ResourceId;
  sourceSetId?: ResourceId;
  baselineDerivationType?: number;
  baselineModelId?: ResourceId;
  fieldCodeList?: number[];
}

export interface EvaluationSetItem extends BaseResource {
  id: ResourceId;
  setId: ResourceId;
  imageUrl: string;
  baselineValues: FieldValue[];
}

export interface EvaluationSetListRequest extends PageRequest {
  name?: string;
  sourceType?: EvaluationSetSource;
}

export interface EvaluationSetCreateRequest {
  name: string;
  description?: string;
  evaluationType: EvaluationType;
  baselineModelId?: ResourceId;
}

/** 在线评测集筛选与导入参数。时间格式为 yyyy-MM-dd HH:mm:ss。 */
export interface OnlineEvaluationSetCreateRequest extends EvaluationSetCreateRequest {
  baselineModelId: ResourceId;
  fieldCodeList: number[];
  createTimeStart: string;
  createTimeEnd: string;
  sampleCount: number;
  mallIdList?: ResourceId[];
}

export interface OnlineEvaluationSetRetryRequest extends OnlineEvaluationSetCreateRequest {
  setId: ResourceId;
}

/** Doris 最终人工识别结果评测集筛选与导入参数。 */
export interface ManualEvaluationSetCreateRequest {
  name: string;
  description?: string;
  evaluationType: EvaluationType;
  fieldCodeList: number[];
  createTimeStart: string;
  createTimeEnd: string;
  mainProcessStatus?: number;
  manualIdentifyOwner: number[];
  aiIdentifyStatus?: number;
  consumeStatus?: number;
  sampleCount: number;
  mallIdList?: ResourceId[];
}

export interface ManualEvaluationSetRetryRequest extends ManualEvaluationSetCreateRequest {
  setId: ResourceId;
}

export type EvaluationTaskStatus = 1 | 2 | 5 | 6 | 7 | 8;
export type EvaluationTaskStatusName =
  'DRAFT' | 'INFERENCING' | 'DIFF_CALCULATED' | 'LABELING' | 'LABEL_FINISHED' | 'REPORT_GENERATED';
export type EvaluationType = 'EXTRACTION' | 'CLASSIFICATION' | 'FULL_TEXT';
export type EvaluationTypeCode = 1 | 2 | 3;
export type InferenceStatusName = 'PENDING' | 'PROCESSING' | 'SUCCEEDED';
export type AnnotationSampleStatusName = 'NOT_REQUIRED' | 'DISPATCHED' | 'VALID' | 'INVALID';
export type BaselineDerivationType =
  'ORIGINAL_WITH_GROUND_TRUTH' | 'CANDIDATE_WITH_GROUND_TRUTH' | 'CANDIDATE_ONLY';

export interface TaskConfig {
  evaluationType: number;
  candidateModelId: ResourceId;
}

export interface InferenceSummary {
  totalCount: number;
  terminalCount: number;
  normalSuccessCount: number;
  degradedCount: number;
}

export interface AnnotationInfo {
  status: number;
  externalTaskId?: number;
  sampleCount: number;
  attemptNo?: number;
  lastError?: string;
  validCount: number;
  invalidCount: number;
  createdAt?: string;
  finishedAt?: string;
}

export interface EvaluationMetrics {
  totalCount: number;
  comparableCount: number;
  degradedCount: number;
  modelDiffCount: number;
  labeledCount: number;
  baselineExactMatchCount: number;
  candidateExactMatchCount: number;
  changedCodeCounts: Record<string, number>;
  baselineFieldErrorCounts: Record<string, number>;
  candidateFieldErrorCounts: Record<string, number>;
  globalAccuracy?: AccuracyScopeMetrics;
  localAccuracy?: AccuracyScopeMetrics;
}

export interface FieldAccuracyMetrics {
  fieldCode: number;
  sampleCount: number;
  correctCount: number;
  errorCount: number;
  accuracy: number;
}

export interface ModelAccuracyMetrics {
  correctCount: number;
  errorCount: number;
  accuracy: number;
  fieldMetrics: Record<string, FieldAccuracyMetrics>;
}

export interface AccuracyScopeMetrics {
  sampleCount: number;
  groundTruthCount: number;
  baseline: ModelAccuracyMetrics;
  candidate: ModelAccuracyMetrics;
}

export interface EvaluationReport {
  reportId: ResourceId;
  reportType: number;
  evaluationType: number;
  schemaVersion: string;
  setId: ResourceId;
  candidateModelId: ResourceId;
  metrics: EvaluationMetrics;
  generatedAt: string;
}

export interface EvaluationTask extends BaseResource {
  id: ResourceId;
  setId: ResourceId;
  evaluationSetName?: string;
  name: string;
  fieldCodeList: number[];
  requestId: string;
  status: EvaluationTaskStatus;
  taskConfig: TaskConfig;
  inferenceSummary?: InferenceSummary;
  annotation?: AnnotationInfo;
  reportGenerating?: boolean;
  report?: EvaluationReport;
}

export interface ModelDiff {
  comparable: boolean;
  hasDiff?: boolean;
  changedCount: number;
  changedCodes: number[];
}

export interface LabelDiff {
  baselineChangedCodes: number[];
  candidateChangedCodes?: number[];
}

export interface EvaluationTaskSample extends BaseResource {
  id: ResourceId;
  taskId: ResourceId;
  setItemId: ResourceId;
  imageUrl: string;
  inferenceStatus: number;
  inferenceRetryCount: number;
  inferenceStartedAt?: string;
  inferenceFinishedAt?: string;
  inferenceRequestId?: string;
  inferenceLastError?: string;
  baselineValues?: FieldValue[];
  candidateValues?: FieldValue[];
  candidateMeta?: { modelId: ResourceId; requestId: string };
  modelDiff?: ModelDiff;
  annotationStatus: number;
  annotationCallbackId?: string;
  groundTruthValues?: FieldValue[];
  annotationLabel?: { code: number; name: string };
  labelDiff?: LabelDiff;
}

export interface EvaluationTaskListRequest extends PageRequest {
  name?: string;
  evaluationSetId?: ResourceId;
  evaluationSetName?: string;
  candidateModelId?: ResourceId;
  status?: EvaluationTaskStatusName;
}

export interface EvaluationTaskSampleListRequest extends PageRequest {
  taskId: ResourceId;
  inferenceStatus?: InferenceStatusName;
  annotationStatus?: AnnotationSampleStatusName;
  hasModelDiff?: boolean;
  candidateBadcaseFieldCode?: number;
}

export interface EvaluationTaskCreateRequest {
  setId: ResourceId;
  name: string;
  fieldCodeList: number[];
  requestId: string;
  candidateModelId: ResourceId;
}

export interface EvaluationSetDeriveRequest {
  taskId: ResourceId;
  name: string;
  description?: string;
  baselineDerivationType: BaselineDerivationType;
}
