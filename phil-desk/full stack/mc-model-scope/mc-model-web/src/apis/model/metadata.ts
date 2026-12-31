/*
 * 识别元数据查询 API
 */
import { modelPost } from './index';
import type { PageReq, Pager } from './types';

export interface MetadataPageReq extends PageReq {
  orderNo?: string;
  mallId?: number;
  status?: number;
  planId?: number;
  routeId?: number;
  startTime?: string;
  endTime?: string;
}

/** 能力域快照（一订单一主表，聚合该订单调用的全部能力域） */
export interface CapabilitySnapshot {
  capabilityId: number;
  routeId: number;
  routeVersion: string;
}

export interface MetadataVo {
  id: number;
  orderNo: string;
  mallId: number;
  sourceType: number;
  imageUrl: string;
  planId: number;
  planVersion: string;
  capabilitySnapshots: CapabilitySnapshot[];
  status: number;
  errorCode?: string;
  createTime: string;
}

export interface MetadataFieldVo {
  id: number;
  metadataId: number;
  orderNo: string;
  planId: number;
  routeId: number;
  modelVersionId: number;
  fieldCode: number;
  value?: string;
  /** 清洗后的值（如有清洗） */
  cleanValue?: string;
  status: number;
  errorCode?: string;
  /** 识别时间（取自 Mongo 实体 BaseEntity.createTime） */
  createTime?: string;
}

export const metadataPageList = (req: MetadataPageReq): Promise<Pager<MetadataVo>> =>
  modelPost<Pager<MetadataVo>>('/model/metadata/pageList', req);

export const metadataFieldDetail = (metadataId: number): Promise<MetadataFieldVo[]> =>
  modelPost<MetadataFieldVo[]>('/model/metadata/fieldDetail', { metadataId });