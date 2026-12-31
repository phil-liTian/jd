/*
 * @Author: phil
 * @Date: 2026-01-26 17:00:00
 * @Description: 业务池管理接口
 */
import { defHttp } from '@/apis/index';

// 业务类型枚举
export enum BusinessType {
  UNCONFIGURED = 0, // 未配置
  MEMBER_POOL = 1, // 会员池
  POINT_POOL = 2, // 积分池
  MEMBER_POINT_POOL = 3, // 会员积分池
}

// 业务池基础信息 - 根据元数据接口优化
export interface BusinessPoolBase {
  // 业务池ID，有则修改无则新加
  id?: number;
  // 项目组名称
  name: string;
  // 业务池编码
  code?: string;
  // 归属集团ID
  groupId: number;
  // 关联业务：0:未配置|1:会员池|2:积分池|3:会员积分池
  businessType: BusinessType;
  // 描述
  description?: string;
  // 使用情况
  usageDescription?: string;
  // 关联项目ID列表
  projectIdList?: number[];
}

// 业务池详情
export interface BusinessPoolDetail extends BusinessPoolBase {
  // 创建时间
  createTime?: string;
  // 更新时间
  updateTime?: string;
}

// 分页查询参数
export interface BusinessPoolPageParams {
  // 当前页码
  pageIndex?: number;
  // 每页条数
  pageSize?: number;
  // 所属集团ID
  groupId?: number;
  // 业务类型：0:未配置|1:会员池|2:积分池|3:会员积分池
  businessType?: BusinessType;
  // 包含的项目ID列表
  projectIdList?: number[];
  // 关键字
  keyword?: string;
}

// 分页响应
export interface BusinessPoolPageResponse {
  // 数据列表
  list: BusinessPoolDetail[];
  // 总条数
  total: number;
  // 当前页码
  pageIndex: number;
  // 每页条数
  pageSize: number;
}

/**
 * 新增或更新业务池
 * @param data 业务池数据
 * @returns 操作结果
 */
export const requestPostBusinessPoolAddOrUpdate = (data: BusinessPoolBase) => {
  return defHttp.post({
    url: '/api/pmsn/app/userBusinessPool/addOrUpdate',
    data,
  });
};

/**
 * 获取业务池详情
 * @param id 业务池ID
 * @returns 业务池详情
 */
export const requestGetBusinessPoolDetail = (id: number) => {
  return defHttp.post({
    url: '/api/pmsn/app/userBusinessPool/getDetail',
    data: { id },
  });
};

/**
 * 分页查询业务池列表
 * @param params 查询参数
 * @returns 分页数据
 */
export const requestPostBusinessPoolPage = (params: BusinessPoolPageParams) => {
  return defHttp.post({
    url: '/api/pmsn/app/userBusinessPool/getPage',
    data: params,
  });
};

/**
 * 获取业务池使用情况描述
 * @param id 业务池ID
 * @returns 使用情况描述
 */
export const requestGetBusinessPoolUsageDescription = (id: number) => {
  return defHttp.post({
    url: '/api/pmsn/app/userBusinessPool/getUsageDescription',
    data: { id },
  });
};

/**
 * 获取业务池使用情况描述列表
 * @param id 业务池ID
 * @returns 使用情况描述列表
 */
export const requestGetBusinessPoolUsageDescriptions = (id: number) => {
  return defHttp.post({
    url: '/api/pmsn/app/userBusinessPool/getUsageDescriptions',
    data: { id },
  });
};

// 默认导出
export default {
  name: 'BusinessPoolReq',
  requestPostBusinessPoolAddOrUpdate,
  requestGetBusinessPoolDetail,
  requestPostBusinessPoolPage,
  requestGetBusinessPoolUsageDescription,
  requestGetBusinessPoolUsageDescriptions,
};
