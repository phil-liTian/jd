/*
 * @Author: phil
 * @Date: 2026-02-06
 * @Description: 促销活动API
 */
import { defHttp } from '@/apis/index';

// 查询参数类型
export interface PromotionListQuery {
  usedForType: number; // 使用类型: 1=活动, 2=优惠
  MallId: number;
  Status?: number;
  StartTime?: string;
  EndTime?: string;
  Name?: string;
  ID?: number;
  CategoryID?: number;
  SubCategoryID?: number;
  NotShowInList?: boolean;
  Plane?: number; // 活动阶段: 0=即将开始, 1=进行中, 2=已结束
  SessionType?: number; // 场次类型: 1=单场次, 2=多场次, 3=周期场次
  sf?: string; // 排序字段
  sd?: string; // 排序方向
  pageIndex: number;
  pageSize: number;
  groupID?: number;
}

// 促销列表响应类型
export interface PromotionListResponse {
  list: PromotionItem[];
  total: number;
  pageIndex: number;
  pageSize: number;
}

// 促销项类型
export interface PromotionItem {
  ID: number;
  Name: string;
  MallID: number;
  CategoryID: number;
  SubCategoryID?: number;
  UsedForType: number;
  Status: number;
  StartTime: string;
  EndTime: string;
  ShowStartTime?: string;
  ShowEndTime?: string;
  NotShowInList: boolean;
  NeedSignup: boolean;
  SessionType: number;
  NeedAudit: boolean;
  Rank: number;
  Photo: string;
  Plane: number;
  Version: number;
  CreateTime: string;
  UpdateTime: string;
}

// 分类类型
export interface PromotionCategory {
  ID: number;
  Name: string;
  ParentID: number;
  Level: number;
  Rank: number;
  UsedForType: number;
  NotShowInList: boolean;
  MallID: number;
}

// 排序权重修改参数
export interface ChangeRankParams {
  id: number;
  rank: number;
}

// 状态修改参数
export interface ChangeStatusParams {
  id: number;
  mallID: number;
}

// 积分换算比例参数
export interface BonusScalerParams {
  mallId: number;
  scaler: number; // 积分数
  amount: number; // 金额(分)
}

/**
 * 获取促销/活动列表
 */
const getPromotionList = (params: PromotionListQuery) => {
  return defHttp.post({
    url: '/a/hui/Promotion/MallPromListView',
    data: params,
  });
};

/**
 * 获取二级分类列表
 */
const getPromotionCategoryBySubID = (mallid: number, categoryID: number, usedForType: number) => {
  return defHttp.post({
    url: '/a/hui/Promotion/GetPromotionCategoryBySubID',
    data: {
      mallid,
      categoryID,
      usedForType,
    },
  });
};

/**
 * 修改排序权重
 */
const changeRank = (params: ChangeRankParams) => {
  return defHttp.post({
    url: '/a/hui/Promotion/ChangeRank',
    data: params,
  });
};

/**
 * 启用
 */
const changeEnabledStatus = (params: ChangeStatusParams) => {
  return defHttp.post({
    url: '/a/hui/Promotion/ChangeEnabledStatus',
    data: params,
  });
};

/**
 * 禁用
 */
const changeDisabledStatus = (params: ChangeStatusParams) => {
  return defHttp.post({
    url: '/a/hui/Promotion/ChangeDisabledStatus',
    data: params,
  });
};

/**
 * 删除促销
 */
const deletePromotion = (params: ChangeStatusParams) => {
  return defHttp.post({
    url: '/a/hui/Promotion/DeletePromotion',
    data: params,
  });
};

/**
 * 配置积分金额换算比例
 */
const bonusScalerEdit = (params: BonusScalerParams) => {
  return defHttp.post({
    url: '/a/hui/Activity/BonusScalerEdit',
    data: params,
  });
};

/**
 * 导出活动列表
 */
const exportActivityList = (params: PromotionListQuery, groupID?: number) => {
  return defHttp.post({
    url: `/a/hui/Activity/ExportActivityList?groupID=${groupID || ''}`,
    data: params,
  });
};

export default {
  name: 'promotionReq',
  getPromotionList,
  getPromotionCategoryBySubID,
  changeRank,
  changeEnabledStatus,
  changeDisabledStatus,
  deletePromotion,
  bonusScalerEdit,
  exportActivityList,
};
