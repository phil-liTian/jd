/*
 * 商场订阅管理 API
 */
import { modelPost } from './index';
import type { SubscriptionVo, PageReq, Pager } from './types';

export interface SubscriptionPageReq extends PageReq {
  mallId?: number;
  planId?: number;
  status?: number;
}

export interface SubscriptionSaveReq {
  mallId?: number;
  mallName?: string;
  planId?: number;
  description?: string;
}

export interface SubscriptionSwitchReq {
  mallId: number;
  mallName: string;
  planId: number;
  description?: string;
}

export const subscriptionPageList = (req: SubscriptionPageReq): Promise<Pager<SubscriptionVo>> =>
  modelPost<Pager<SubscriptionVo>>('/model/subscription/pageList', req);

export const subscriptionSubscribe = (req: SubscriptionSaveReq): Promise<void> =>
  modelPost<void>('/model/subscription/subscribe', req);

export const subscriptionUnsubscribe = (mallId: number): Promise<void> =>
  modelPost<void>('/model/subscription/unsubscribe', { mallId });

export const subscriptionSwitch = (req: SubscriptionSwitchReq): Promise<void> =>
  modelPost<void>('/model/subscription/switch', req);

export const subscriptionDelete = (id: number): Promise<void> =>
  modelPost<void>('/model/subscription/delete', { id });
