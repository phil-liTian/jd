/*
 * 能力域管理 API
 */
import { modelPost } from './index';
import type { CapabilityVo, PageReq, Pager } from './types';

export interface CapabilityPageReq extends PageReq {
  code?: string;
  status?: number;
}

export interface CapabilitySaveReq {
  id?: number;
  code: string;
  name: string;
  description?: string;
  fieldCodes: number[];
  status?: number;
}

export const capabilityPageList = (req: CapabilityPageReq): Promise<Pager<CapabilityVo>> =>
  modelPost<Pager<CapabilityVo>>('/model/capability/pageList', req);

export const capabilitySave = (req: CapabilitySaveReq): Promise<void> =>
  modelPost<void>('/model/capability/save', req);

export const capabilityDisable = (id: number): Promise<void> =>
  modelPost<void>('/model/capability/disable', { id });

export const capabilityDelete = (id: number): Promise<void> =>
  modelPost<void>('/model/capability/delete', { id });
