/*
 * 识别方案编排 API
 */
import { modelPost } from './index';
import type { PlanRoute, PlanVo, PageReq, Pager } from './types';

export interface PlanPageReq extends PageReq {
  status?: number;
  type?: number;
}

export interface PlanSaveReq {
  id?: number;
  name: string;
  version: string;
  description?: string;
  routes: PlanRoute[];
  type: number;
}

export const planPageList = (req: PlanPageReq): Promise<Pager<PlanVo>> =>
  modelPost<Pager<PlanVo>>('/model/plan/pageList', req);

export const planSave = (req: PlanSaveReq): Promise<void> =>
  modelPost<void>('/model/plan/save', req);

export const planOnline = (id: number): Promise<void> =>
  modelPost<void>('/model/plan/online', { id });

export const planDisable = (id: number): Promise<void> =>
  modelPost<void>('/model/plan/disable', { id });

export const planSetDefault = (id: number): Promise<void> =>
  modelPost<void>('/model/plan/setDefault', { id });

export const planDelete = (id: number): Promise<void> =>
  modelPost<void>('/model/plan/delete', { id });
