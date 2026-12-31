/*
 * 模型版本管理 API
 */
import { modelPost } from './index';
import type { VersionVo, VersionField, InvokeConfig, PageReq, Pager } from './types';

export interface VersionPageReq extends PageReq {
  status?: number;
  modelName?: string;
  capabilityId?: number;
}

export interface VersionSaveReq {
  id?: number;
  capabilityIds: number[];
  fieldCodes: VersionField[];
  version: string;
  externalVersion?: string;
  modelName: string;
  modelKey?: string;
  apiUrl: string;
  apiKey?: string;
  /** 调用参数配置 */
  invokeConfig?: InvokeConfig;
  /** 接口协议类型 */
  apiClientType?: number;
  /** 用户消息（prompt） */
  userMessage?: string;
  /** 系统消息（prompt） */
  systemMessage?: string;
  /** 字段提取类型 */
  valueExtractType?: number;
  description?: string;
}

/** 版本测试请求 */
export interface VersionTestReq {
  modelVersionId: number;
  imageUrl: string;
}

/** 字段级识别结果 */
export interface VersionTestField {
  fieldName: string;
  value: unknown;
  fieldStatus: number;
  errorCode?: string;
}

/** 版本测试响应 */
export interface VersionTestVo {
  status: number;
  orderNo: string;
  message?: string;
  fields: VersionTestField[];
}

export const versionPageList = (req: VersionPageReq): Promise<Pager<VersionVo>> =>
  modelPost<Pager<VersionVo>>('/model/version/pageList', req);

export const versionSave = (req: VersionSaveReq): Promise<void> =>
  modelPost<void>('/model/version/save', req);

export const versionOnline = (id: number): Promise<void> =>
  modelPost<void>('/model/version/online', { id });

export const versionDisable = (id: number): Promise<void> =>
  modelPost<void>('/model/version/disable', { id });

export const versionDelete = (id: number): Promise<void> =>
  modelPost<void>('/model/version/delete', { id });

/** 测试模型版本连通性与识别效果 */
export const versionTest = (req: VersionTestReq): Promise<VersionTestVo> =>
  modelPost<VersionTestVo>('/model/version/test', req);