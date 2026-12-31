/**
 * CRM业务池管理相关API
 * 用户业务池控制器接口
 */

import { defHttp } from '../mp/index';

// ==================== 类型定义 ====================

/**
 * 业务类型枚举
 * 0: 未配置 | 1: 会员池 | 2: 积分池 | 3: 会员积分池
 */
export enum BusinessType {
  UNCONFIGURED = 0,
  MEMBER_POOL = 1,
  POINTS_POOL = 2,
  MEMBER_POINTS_POOL = 3
}

/**
 * 业务池基本信息
 */
export interface BusinessPool {
  /** 业务池ID，有则修改无则新加 */
  id?: number;
  /** 业务池编码 */
  code: string;
  /** 项目组名称 */
  name: string;
  /** 关联业务：0:未配置|1:会员池|2:积分池|3:会员积分池 */
  businessType: BusinessType;
  /** 描述 */
  description?: string;
  /** 使用情况 */
  usageDescription?: string;
  /** 关联项目ID列表 */
  projectIdList?: number[];
}

/**
 * 业务池详情
 */
export interface BusinessPoolDetail extends BusinessPool {
  /** 业务池ID */
  id: number;
}

/**
 * 业务池分页查询参数
 */
export interface BusinessPoolQueryParams {
  /** 业务类型：0:未配置|1:会员池|2:积分池|3:会员积分池 */
  businessType?: BusinessType;
  /** 所属集团ID */
  groupId?: number;
  /** 关键字 */
  keyword?: string;
  /** 页码 */
  pageIndex?: number;
  /** 每页条数 */
  pageSize?: number;
  /** 包含的项目ID列表 */
  projectIdList?: number[];
}

interface OrganizationData {
  ids: number[];
  type: 1 | 3;
}

/**
 * 分页响应数据
 */
export interface PageResponse<T> {
  /** 数据列表 */
  records: T[];
  /** 总条数 */
  total: number;
  /** 当前页码 */
  current: number;
  /** 每页条数 */
  size: number;
}
/**
 * 分页查询业务池列表
 * @param params 查询参数
 * @returns 分页数据
 */
// export function getBusinessPoolPage(): Promise<PageResponse<BusinessPoolDetail>> {
  export function getBusinessPoolPage(params: BusinessPoolQueryParams): Promise<PageResponse<BusinessPoolDetail>> {
  return defHttp.post({ url: '/api/pmsn/app/userBusinessPool/getPage', data: params });
  // return { data: {data: [{ name: "鑫鑫集团", code: 100196, id: 100196 }] } } as any
}


/**
 * 根据父级ID查询组织列表
 * @param parentId 父级组织ID
 * @returns 组织列表数据
 */
export const requestGetOrganizationListByParentId = (
  parentId: number,
  keyword?: string,
  queryProject: boolean = false,
  // 区分 parentId 类型：'id' 组织架构主键ID（默认），'businessId' 业务ID（如集团 groupId）
  idType: 'id' | 'businessId' = 'id'
) => {
  return defHttp.post({
    url: '/api/pmsn/organization/v2/getListByParentId',
    data: { id: parentId, keyword, queryProject, idType },
  });
};

export const requestGetOrganizationPath = (data: OrganizationData) => {
  return defHttp.post({
    url: '/api/pmsn/organization/v2/getOrganizationPath',
    data,
  })
}

/**
 * 根据组织ID或业务ID列表批量查询组织名称
 * ids 与 businessIds 二选一，不可同时传或同时不传
 * @param params - { ids: number[] } 或 { businessIds: number[] }
 * @returns id, name, businessId, organizationStr 的列表
 */
export const requestGetNamesByIds = (params: { ids: number[] } | { businessIds: number[] }) => {
  return defHttp.post({
    url: '/api/pmsn/organization/v2/getNamesByIds',
    data: params,
  });
};

/**
 * 获取所有正常状态的集团（无入参）
 * @returns 集团列表数据
 */
export const requestGetAllNormalMallGroup = () => {
  return defHttp.post({
    url: '/api/pmsn/mallGroup/getAllNormal',
  });
};

export default {
  name: 'crmOrganizationApi',
  getBusinessPoolPage,
  requestGetOrganizationListByParentId,
  requestGetOrganizationPath,
  requestGetAllNormalMallGroup,
  requestGetNamesByIds
}