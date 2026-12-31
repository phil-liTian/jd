/*
 * 公用 API
 */
import { modelPost } from './index';
import type { MallSimple } from './types';

/** 项目列表搜索请求 */
export interface MallSimpleListReq {
  searchKey?: string;
}

/** 获取项目列表（用于搜索框） */
export const mallSimpleList = (req: MallSimpleListReq = {}): Promise<MallSimple[]> =>
  modelPost<MallSimple[]>('/model/public/mall/simpleList', req);
