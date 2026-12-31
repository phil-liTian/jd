/*
 * @Author: phil
 * @Date: 2026-01-22 16:00:00
 * @Description: 组织架构管理V2接口
 */

import { defHttp } from '@/apis/index';

/**
 * 组织类型枚举
 */
export enum OrganizationType {
  GROUP = 1, // 集团
  PROJECT_GROUP = 2, // 项目组
  PROJECT = 3, // 项目
  MERCHANT = 4, // 商户
}

/**
 * 组织信息接口
 */
export interface Organization {
  /** 组织ID，有则修改无则新加 */
  id?: number;
  /** 组织名称 */
  name: string;
  /** 组织描述 */
  desc?: string;
  /** 标识码 */
  identifier?: string;
  /** 父级ID */
  parentId?: number;
  /** 排序值 */
  sortNum?: number;
  /** 组织类别：1.集团，2.项目组，3.项目，4.商户 */
  type?: OrganizationType;
}

/**
 * 组织列表查询参数
 */
export interface OrganizationListParams {
  /** 父级ID */
  parentId?: number;
}

/**
 * 用户绑定参数
 */
export interface BindUsersParams {
  /** 组织ID */
  organizationId: number;
  /** 用户ID列表 */
  userIds: number[];
}

/**
 * 获取绑定用户列表参数
 */
export interface GetBindUsersParams {
  /** 组织ID */
  id: number;
  /** 页码 */
  pageIndex?: number;
  /** 每页条数 */
  pageSize?: number;
}

/**
 * 从组织移除用户参数
 */
export interface RemoveUserFromOrganizationParams {
  /** 组织ID */
  organizationId: number;
  /** 用户ID */
  userId: number;
}

/**
 * 添加或更新组织信息
 */
export const requestPostOrganizationAddOrUpdate = (data: Organization) => {
  return defHttp.post({
    url: '/api/pmsn/organization/v2/addOrUpdate',
    data,
  });
};

/**
 * 删除组织
 */
export const requestPostOrganizationDelete = (id: number) => {
  return defHttp.post({
    url: '/api/pmsn/organization/v2/delete',
    data: { id },
  });
};

/**
 * 获取组织列表
 */
export const requestGetOrganizationList = (keyword: string = '') => {
  return defHttp.post({
    url: '/api/pmsn/organization/v2/getList',
    data: { keyword },
  });
};

/**
 * 根据父级ID获取组织列表
 */
export const requestGetOrganizationListByParentId = (parentId: number) => {
  return defHttp.post({
    url: '/api/pmsn/organization/v2/getListByParentId',
    data: { id: parentId },
  });
};

/**
 * 绑定用户到组织
 */
export const requestPostOrganizationBindUsers = (data: BindUsersParams) => {
  return defHttp.post({
    url: '/api/pmsn/organization/v2/bindUsers',
    data,
  });
};

/**
 * 获取绑定用户列表
 */
export const requestPostOrganizationGetBindUsers = (data: GetBindUsersParams) => {
  return defHttp.post({
    url: '/api/pmsn/organization/v2/getBindUsers',
    data,
  });
};

/**
 * 获取组织数量
 */
export const requestPostOrganizationGetCount = () => {
  return defHttp.post({
    url: '/api/pmsn/organization/v2/getCount',
    data: {},
  });
};

/**
 * 从组织移除用户
 */
export const requestPostOrganizationRemoveUserFromOrganization = (
  data: RemoveUserFromOrganizationParams
) => {
  return defHttp.post({
    url: '/api/pmsn/organization/v2/removeUserFromOrganization',
    data,
  });
};

/**
 * 组织架构管理API
 */
const OrganizationAPI = {
  name: 'OrganizationAPI',
  requestPostOrganizationAddOrUpdate,
  requestPostOrganizationDelete,
  requestGetOrganizationList,
  requestGetOrganizationListByParentId,
  requestPostOrganizationBindUsers,
  requestPostOrganizationGetBindUsers,
  requestPostOrganizationGetCount,
  requestPostOrganizationRemoveUserFromOrganization,
};

export default OrganizationAPI;
