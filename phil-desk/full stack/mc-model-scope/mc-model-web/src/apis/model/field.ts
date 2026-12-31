/*
 * 字段管理 API
 */
import { modelPost } from './index';
import type { FieldVo, PageReq, Pager } from './types';

export interface FieldPageReq extends PageReq {
  code?: number;
  name?: string;
  dataType?: string;
}

export interface FieldSaveReq {
  id?: number;
  code?: number;
  name: string;
  dataType: string;
  outField: string;
  /** 映射字段名（模型返回 JSON 中的 key，可空表示取整个 content） */
  mappingField?: string;
  description?: string;
  /** 是否只保存不输出：true=落库但不返回给调用方，默认false */
  saveOnly?: boolean;
}

export const fieldPageList = (req: FieldPageReq): Promise<Pager<FieldVo>> =>
  modelPost<Pager<FieldVo>>('/model/field/pageList', req);

export const fieldSave = (req: FieldSaveReq): Promise<void> =>
  modelPost<void>('/model/field/save', req);
