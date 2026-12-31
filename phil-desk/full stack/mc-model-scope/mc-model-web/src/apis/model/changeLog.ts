/*
 * 变更日志 API
 */
import { modelPost } from './index';
import type { ChangeLogVo, PageReq, Pager } from './types';

export interface ChangeLogPageReq extends PageReq {
  entityType?: number;
  entityId?: number;
  changeType?: number;
  startTime?: string;
  endTime?: string;
}

export const changeLogPageList = (req: ChangeLogPageReq): Promise<Pager<ChangeLogVo>> =>
  modelPost<Pager<ChangeLogVo>>('/model/change-log/pageList', req);
