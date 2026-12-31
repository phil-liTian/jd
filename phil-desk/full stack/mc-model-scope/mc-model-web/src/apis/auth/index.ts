import { modelPost } from '@/apis/model';
import type { Pager, PageReq } from '@/apis/model/types';

export const MODEL_SCOPE_PERMISSION = {
  READ: 'READ',
  WRITE: 'WRITE',
  EXPORT: 'EXPORT',
} as const;

export type ModelScopePermission =
  (typeof MODEL_SCOPE_PERMISSION)[keyof typeof MODEL_SCOPE_PERMISSION];

export interface CurrentModelScopeAuth {
  username: string;
  superAdmin: boolean;
  permissions: ModelScopePermission[];
}

export interface ModelScopeAuthRecord {
  id: number;
  username: string;
  permissions: ModelScopePermission[];
  updator?: string;
  updateTime?: string;
}

export interface ModelScopeAuthPageRequest extends PageReq {
  username?: string;
}

export interface ModelScopeAuthSaveRequest {
  usernames: string[];
  permissions: ModelScopePermission[];
}

export interface ModelScopeAuthSnapshot {
  permissions: ModelScopePermission[];
}

export interface ModelScopeAuthChangeLog {
  id: number;
  targetUsername: string;
  operationType: number;
  operatorUsername?: string;
  beforeSnapshot?: ModelScopeAuthSnapshot;
  afterSnapshot?: ModelScopeAuthSnapshot;
  creator?: string;
  createTime?: string;
}

export const getCurrentModelScopeAuth = (): Promise<CurrentModelScopeAuth> =>
  modelPost<CurrentModelScopeAuth>('/model-scope/auth/current', {});

export const getModelScopeAuthPage = (
  request: ModelScopeAuthPageRequest,
): Promise<Pager<ModelScopeAuthRecord>> =>
  modelPost<Pager<ModelScopeAuthRecord>>('/model-scope/auth/pageList', request);

export const saveModelScopeAuth = (request: ModelScopeAuthSaveRequest): Promise<void> =>
  modelPost<void>('/model-scope/auth/save', request);

export const deleteModelScopeAuth = (usernames: string[]): Promise<void> =>
  modelPost<void>('/model-scope/auth/delete', { usernames });

export const getModelScopeAuthChangeLogPage = (
  request: ModelScopeAuthPageRequest,
): Promise<Pager<ModelScopeAuthChangeLog>> =>
  modelPost<Pager<ModelScopeAuthChangeLog>>('/model-scope/auth/changeLogPageList', request);
