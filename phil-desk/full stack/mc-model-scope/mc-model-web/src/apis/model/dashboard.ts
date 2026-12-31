/*
 * 引擎看板 API
 */
import { modelPost } from './index';

/** 通用 key-count 对 */
export interface KeyCountVo {
  key: string;
  keyDesc?: string;
  count: number;
}

/** Top 榜单单条 */
export interface TopItemVo {
  id: number;
  name?: string;
  count: number;
}

/** 趋势图单个数据点 */
export interface TrendPointVo {
  date: string;
  total: number;
  success: number;
  partial: number;
  failed: number;
}

/** 状态占比 */
export interface StatusRatioVo {
  total: number;
  success: number;
  partial: number;
  failed: number;
}

/** ① 配置概览 */
export interface ConfigOverviewVo {
  capabilityTotal: number;
  capabilityOnline: number;
  planFormalOnline: number;
  planFormalDraft: number;
  planFormalOffline: number;
  planTestTotal: number;
  defaultPlanId?: number;
  defaultPlanName?: string;
  routeTotal: number;
  routeOnline: number;
  routeEmptyFields: number;
  versionTotal: number;
  versionByApiClientType: KeyCountVo[];
  fieldTotal: number;
  subscriptionActive: number;
}

/** ② 识别观测 */
export interface RecognitionStatVo {
  trend: TrendPointVo[];
  statusRatio: StatusRatioVo;
  errorCodeTop10: KeyCountVo[];
  planTop10: TopItemVo[];
  capabilityDistribution: TopItemVo[];
  defaultPlanCallRatio: number;
}

/** ③ 单模型版本使用详情 */
export interface ModelUsageVo {
  versionId: number;
  modelName?: string;
  version?: string;
  apiClientTypeDesc?: string;
  callCount: number;
  failCount: number;
  failRatio: number;
  errorCodeTop5?: KeyCountVo[];
  routeRefCount: number;
  planRefCount: number;
}

/** ③ 模型维度 */
export interface ModelStatVo {
  topByCalls: ModelUsageVo[];
}

/** ④ 单条变更记录 */
export interface ChangeItemVo {
  entityType: number;
  entityTypeDesc?: string;
  entityId: number;
  entityName?: string;
  changeType: number;
  changeTypeDesc?: string;
  operator?: string;
  createTime?: string;
}

/** ④ 变更时间线 */
export interface ChangeTimelineVo {
  items: ChangeItemVo[];
}

/** ⑤ 商场覆盖 */
export interface MallCoverageVo {
  subscribedMallCount: number;
  planCoverageTop10: TopItemVo[];
  activeMall7d: number;
}

/** ⑥ 最近调用流水单条 */
export interface RecognitionCallVo {
  id?: number;
  orderNo?: string;
  mallId?: number;
  mallName?: string;
  planId?: number;
  planName?: string;
  status?: number;
  statusDesc?: string;
  errorCode?: string;
  /** 订单来源类型：1-photobonus 2-评估 */
  sourceType?: number;
  /** 原始图片地址 */
  imageUrl?: string;
  createTime?: string;
}

export const dashboardConfigOverview = (): Promise<ConfigOverviewVo> =>
  modelPost<ConfigOverviewVo>('/model/dashboard/config-overview');

export const dashboardRecognitionStat = (days: number): Promise<RecognitionStatVo> =>
  modelPost<RecognitionStatVo>('/model/dashboard/recognition-stat', { days });

export const dashboardModelStat = (): Promise<ModelStatVo> =>
  modelPost<ModelStatVo>('/model/dashboard/model-stat');

export const dashboardChangeTimeline = (): Promise<ChangeTimelineVo> =>
  modelPost<ChangeTimelineVo>('/model/dashboard/change-timeline');

export const dashboardMallCoverage = (): Promise<MallCoverageVo> =>
  modelPost<MallCoverageVo>('/model/dashboard/mall-coverage');

export const dashboardRecentCalls = (): Promise<RecognitionCallVo[]> =>
  modelPost<RecognitionCallVo[]>('/model/dashboard/recent-calls');
