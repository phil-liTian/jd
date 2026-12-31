import type { TagProps } from 'element-plus';
import type {
  AnnotationSampleStatusName,
  BaselineDerivationType,
  EvaluationSetSource,
  EvaluationTaskStatusName,
  InferenceStatusName,
} from '@/types/evaluation';

export interface SelectOption<T> {
  label: string;
  value: T;
}

export const evaluationSetSourceOptions: SelectOption<EvaluationSetSource>[] = [
  { value: 'ONLINE_MODEL', label: '线上模型识别' },
  { value: 'EXCEL', label: '离线导入' },
  { value: 'DERIVE', label: '评测集迭代' },
  { value: 'ONLINE_MANUAL', label: '线上人工识别' },
];

export const evaluationSetSourceMap: Record<number, string> = {
  1: '线上模型识别',
  2: '离线导入',
  3: '评测集迭代',
  4: '线上人工识别',
};

export const manualEvaluationFieldOptions: SelectOption<number>[] = [
  { value: 101, label: '商户名称' },
  { value: 102, label: '商场名称' },
  { value: 103, label: '交易单号' },
  { value: 104, label: '支付方式' },
  { value: 201, label: '应付金额' },
  { value: 202, label: '实付金额' },
  { value: 204, label: '交易日期' },
  { value: 205, label: '交易时间' },
];

export const mainProcessStatusOptions: SelectOption<number>[] = [
  { value: 0, label: '待识别' },
  { value: 1, label: '识别通过' },
  { value: 2, label: '识别中' },
  { value: 3, label: '识别驳回' },
  { value: 4, label: '未提交' },
  { value: 5, label: '待提交' },
  { value: 6, label: '已提交处理中' },
  { value: 7, label: '禁止提交' },
  { value: 8, label: '识别终止' },
];

export const manualMainProcessStatusOptions: SelectOption<number>[] = [
  { value: 1, label: '识别通过' },
  { value: 3, label: '识别驳回' },
];

export const manualIdentifyOwnerOptions: SelectOption<number>[] = [
  { value: 2, label: '平台人工' },
  { value: 3, label: '商场人工' },
];

export const aiIdentifyStatusOptions: SelectOption<number>[] = [
  { value: 1, label: '识别通过' },
  { value: 3, label: '识别驳回' },
];

export const consumeStatusOptions: SelectOption<number>[] = [
  { value: 2, label: '积分成功' },
  { value: 3, label: '积分失败' },
];

export const evaluationSetStatusMap: Record<number, string> = {
  1: '导入中',
  2: '导入成功',
  3: '导入失败',
};

export const evaluationTaskStatusOptions: SelectOption<EvaluationTaskStatusName>[] = [
  { value: 'DRAFT', label: '草稿' },
  { value: 'INFERENCING', label: '推理中' },
  { value: 'DIFF_CALCULATED', label: '模型推理完成' },
  { value: 'LABELING', label: '标注中' },
  { value: 'LABEL_FINISHED', label: '标注完成' },
  { value: 'REPORT_GENERATED', label: '报告已生成' },
];

export const evaluationTaskStatusMap: Record<number, string> = {
  1: '草稿',
  2: '推理中',
  5: '模型推理完成',
  6: '标注中',
  7: '标注完成',
  8: '报告已生成',
};

export const inferenceStatusOptions: SelectOption<InferenceStatusName>[] = [
  { value: 'PENDING', label: '待处理' },
  { value: 'PROCESSING', label: '处理中' },
  { value: 'SUCCEEDED', label: '已完成' },
];

export const inferenceStatusMap: Record<number, string> = {
  1: '待处理',
  2: '处理中',
  3: '已完成',
};

export const annotationStatusOptions: SelectOption<AnnotationSampleStatusName>[] = [
  { value: 'NOT_REQUIRED', label: '无需标注' },
  { value: 'DISPATCHED', label: '已派发标注' },
  { value: 'VALID', label: '标注完成' },
  { value: 'INVALID', label: '已打标签并排除' },
];

export const annotationStatusMap: Record<number, string> = {
  1: '无需标注',
  2: '已派发标注',
  3: '标注完成',
  4: '已打标签并排除',
};

export const annotationTaskStatusMap: Record<number, string> = {
  1: '未创建',
  2: '创建中',
  3: '已派发',
  4: '回流中',
  5: '已完成',
  6: '失败',
};

export const derivationTypeOptions: SelectOption<BaselineDerivationType>[] = [
  { value: 'ORIGINAL_WITH_GROUND_TRUTH', label: '原评测集 + 人工真值' },
  { value: 'CANDIDATE_WITH_GROUND_TRUTH', label: '推理模型识别结果 + 人工真值' },
  { value: 'CANDIDATE_ONLY', label: '直接使用推理模型识别结果' },
];

export const fieldNameMap: Record<number, string> = {
  101: '商户名称',
  102: '商场名称',
  103: '交易单号',
  104: '支付方式',
  201: '应付金额',
  202: '实付金额',
  203: '发票金额',
  204: '交易日期',
  205: '交易时间',
  206: '打印日期',
  207: '打印时间',
  301: '票据类型',
  401: '电子篡改',
  402: '翻拍屏幕',
  403: '手写篡改',
  404: '打印伪造',
  405: '拼接小票',
  406: '遮挡小票',
  501: '全文本',
  601: '票样伪造',
  701: '票据向量',
};

export const extractionFieldCodes = new Set([
  101, 102, 103, 104, 201, 202, 203, 204, 205, 206, 207,
]);

export const classificationFieldCodes = new Set([301, 401, 402, 403, 404, 405, 406]);

export const taskStatusTagType = (status: number): TagProps['type'] => {
  if (status === 8) return 'success';
  if (status === 2 || status === 6) return 'warning';
  if (status === 5 || status === 7) return 'primary';
  return 'info';
};

export const setStatusTagType = (status: number): TagProps['type'] => {
  if (status === 2) return 'success';
  if (status === 3) return 'danger';
  return 'warning';
};

export const formatDateTime = (value?: string): string => {
  if (!value) return '-';
  return value.replace('T', ' ').slice(0, 19);
};
