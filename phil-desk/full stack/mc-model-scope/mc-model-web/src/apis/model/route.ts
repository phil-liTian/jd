/*
 * 路由模板管理 API
 */
import { modelPost } from './index';
import type { RouteField, RouteVo, PageReq, Pager } from './types';

export interface RoutePageReq extends PageReq {
  capabilityId?: number;
  status?: number;
}

export interface RouteSaveReq {
  id?: number;
  capabilityId?: number;
  name: string;
  version: string;
  description?: string;
  fields: RouteField[];
}

export const routePageList = (req: RoutePageReq): Promise<Pager<RouteVo>> =>
  modelPost<Pager<RouteVo>>('/model/route/pageList', req);

export const routeSave = (req: RouteSaveReq): Promise<void> =>
  modelPost<void>('/model/route/save', req);

export const routeOnline = (id: number): Promise<void> =>
  modelPost<void>('/model/route/online', { id });

export const routeDisable = (id: number): Promise<void> =>
  modelPost<void>('/model/route/disable', { id });

export const routeDelete = (id: number): Promise<void> =>
  modelPost<void>('/model/route/delete', { id });
