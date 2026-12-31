import type { ExportStatus, ExportTaskType } from './types';

export type TagType = 'success' | 'info' | 'warning' | 'danger' | 'primary';

export const EXPORT_STATUS_SUCCESS = 3 as const;

export const EXPORT_STATUS_LABEL: Record<number, string> = {
  1: '排队中',
  2: '导出中',
  3: '导出成功',
  4: '失败',
  5: '已失效',
};

export const EXPORT_STATUS_TAG: Record<number, TagType> = {
  1: 'info',
  2: 'warning',
  3: 'success',
  4: 'danger',
  5: 'info',
};

export const EXPORT_STATUS_OPTIONS: { label: string; value: ExportStatus }[] = (
  Object.entries(EXPORT_STATUS_LABEL) as [string, string][]
).map(([value, label]) => ({ label, value: Number(value) as ExportStatus }));

export const EXPORT_TASK_TYPE_LABEL: Record<number, string> = {
  1: '券详细',
  2: '第三方券',
  3: '渠道领取详细',
  5: '猫管家发券',
  6: '线下主动发券操作记录',
  7: '导出投放点数据',
  9: '导出发券详情数据',
  10: '猫管家发券列表',
  11: '猫管家券操作列表',
  12: '猫管家发券记录列表',
  13: '撤销核销记录列表',
  14: '券库存投放渠道记录列表',
  15: '券码导出-纯券码',
  16: '券码导出-可扫券码',
  17: '券转赠记录列表',
  18: '猫管家券核销明细',
};

export const EXPORT_TASK_TYPE_OPTIONS: { label: string; value: ExportTaskType }[] = (
  Object.entries(EXPORT_TASK_TYPE_LABEL) as [string, string][]
).map(([value, label]) => ({ label, value: Number(value) as ExportTaskType }));
