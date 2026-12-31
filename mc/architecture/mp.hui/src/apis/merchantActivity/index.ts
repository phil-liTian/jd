/*
 * @Author: phil
 * @Date: 2026-02-27
 * @Description: 商户活动审核API
 */
import { defHttp } from '@/apis/index';

export interface MerchantActivityListQuery {
  MallID: number;
  CategoryID?: number;
  SubCategoryID?: number;
  ShopName?: string;
  StartTime?: string;
  EndTime?: string;
  Name?: string;
  ID?: number;
  ExamineStatus?: number;
  ActType?: number;
  SessionType?: number;
  PageIndex: number;
  PageSize: number;
}

export interface MerchantActivityListResponse {
  list: MerchantActivityItem[];
  total: number;
  pageIndex: number;
  pageSize: number;
}

export interface MerchantActivityItem {
  ID: number;
  Name: string;
  MallID: number;
  CategoryID: number;
  SubCategoryID?: number;
  ShopName: string;
  ExamineStatus: number;
  StartTime: string;
  EndTime: string;
  SessionType: number;
  ActType: number;
  RejectReason?: string;
  UpdateTime: string;
}

export interface ApproveActivityParams {
  id: number;
  mallID: number;
}

export interface RejectActivityParams {
  id: number;
  mallID: number;
  rejectReason: string;
}

/**
 * 获取商户活动列表
 */
const getMerchantActivityList = (params: MerchantActivityListQuery) => {
  return defHttp.post({
    url: '/a/hui/MerchantActivity/MerchantActivityListView',
    data: params,
  });
};

/**
 * 审核通过商户活动
 */
const approveMerchantActivity = (params: ApproveActivityParams) => {
  return defHttp.post({
    url: '/a/hui/MerchantActivity/ApproveMerchantActivity',
    data: params,
  });
};

/**
 * 驳回商户活动
 */
const rejectMerchantActivity = (params: RejectActivityParams) => {
  return defHttp.post({
    url: '/a/hui/MerchantActivity/RejectMerchantActivity',
    data: params,
  });
};

/**
 * 修改驳回理由
 */
const modifyRejectReason = (params: RejectActivityParams) => {
  return defHttp.post({
    url: '/a/hui/MerchantActivity/ModifyRejectReason',
    data: params,
  });
};

export default {
  name: 'merchantActivityReq',
  getMerchantActivityList,
  approveMerchantActivity,
  rejectMerchantActivity,
  modifyRejectReason,
};
