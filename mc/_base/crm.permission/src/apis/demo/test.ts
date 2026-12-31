/*
 * @Author: phil
 * @Date: 2025-12-23 21:16:03
 */
/**
 * 角色管理V2 - 元数据接口
 * 基于CRM元数据接口生成的TypeScript类型定义
 */
// @/src/apis/demo/test.ts 创建元数据接口 接口标签是角色管理V2, 并且根据返回的properties给当前入参增加ts类型
// https://paascrm.mallcoo.cn/api/pmsn/doc.html#/home

import { defHttp } from '@/apis/index';

// ==================== 类型定义 ====================

/**
 * 角色ID参数
 */
export interface RoleIdParam {
  /** 角色ID */
  roleId: number;
}

/**
 * 角色基本信息
 */
export interface RoleBasicInfo {
  /** 角色编码 - 不允许包含中文字符 */
  code: string;
  /** 角色描述 */
  desc: string;
  /** 角色名称 */
  name: string;
  /** 角色来源 */
  roleSource: number;
}

/**
 * 角色查询参数
 */
export interface RoleQueryParams {
  /** 创建时间结束 */
  createTimeEnd?: string;
  /** 创建时间开始 */
  createTimeStart?: string;
  /** 创建人 */
  creator?: string;
  /** 关键词搜索 */
  keyword?: string;
  /** 页码 - 从1开始 */
  pageIndex?: number;
  /** 每页条数 */
  pageSize?: number;
  /** 角色来源 */
  roleSource?: number;
  /** 更新时间结束 */
  updateTimeEnd?: string;
  /** 更新时间开始 */
  updateTimeStart?: string;
  /** 更新人 */
  updator?: string;
}

/**
 * 角色更新信息
 */
export interface RoleUpdateInfo {
  /** 角色描述 */
  desc?: string;
  /** 角色名称 */
  name?: string;
  /** 角色ID */
  roleId: number;
}

/**
 * 角色分页响应
 */
export interface RolePageResponse {
  /** 数据列表 */
  list: RoleItem[];
  /** 总条数 */
  total: number;
  /** 当前页码 */
  pageIndex: number;
  /** 每页条数 */
  pageSize: number;
}

/**
 * 角色项
 */
export interface RoleItem {
  /** 角色编码 */
  code: string;
  /** 创建时间 */
  createTime: string;
  /** 创建人 */
  creator: string;
  /** 角色描述 */
  desc: string;
  /** 角色ID */
  roleId: number;
  /** 角色名称 */
  name: string;
  /** 角色来源 */
  roleSource: number;
  /** 更新时间 */
  updateTime: string;
  /** 更新人 */
  updator: string;
}

/**
 * 角色来源常量
 */
export const RoleSourceEnum = {
  /** 系统内置 */
  SYSTEM: 1,
  /** 用户自定义 */
  CUSTOM: 2,
  /** 第三方同步 */
  THIRD_PARTY: 3,
} as const;

export type RoleSourceEnumType = (typeof RoleSourceEnum)[keyof typeof RoleSourceEnum];

// ==================== 接口定义 ====================

/**
 * 检查角色是否被引用
 */
export const requestPostRoleV2CheckReferenced = (data: RoleIdParam) => {
  return defHttp.post({
    url: '/api/pmsn/role/v2/checkReferenced',
    data,
  });
};

/**
 * 删除角色
 */
export const requestPostRoleV2Delete = (data: RoleIdParam) => {
  return defHttp.post({
    url: '/api/pmsn/role/v2/delete',
    data,
  });
};

/**
 * 生成角色编码
 */
export const requestPostRoleV2GenerateCode = () => {
  return defHttp.post({
    url: '/api/pmsn/role/v2/generateCode',
    data: {},
  });
};

/**
 * 新增角色
 */
export const requestPostRoleV2Insert = (data: RoleBasicInfo) => {
  return defHttp.post({
    url: '/api/pmsn/role/v2/insert',
    data,
  });
};

/**
 * 分页查询角色
 */
export const requestPostRoleV2Query = (data: RoleQueryParams) => {
  return defHttp.post({
    url: '/api/pmsn/role/v2/query',
    data,
  });
};

/**
 * 更新角色基本信息
 */
export const requestPostRoleV2UpdateBasic = (data: RoleUpdateInfo) => {
  return defHttp.post({
    url: '/api/pmsn/role/v2/updateBasic',
    data,
  });
};

// ==================== 默认导出 ====================

export default {
  name: 'RoleManagementV2',
  requestPostRoleV2CheckReferenced,
  requestPostRoleV2Delete,
  requestPostRoleV2GenerateCode,
  requestPostRoleV2Insert,
  requestPostRoleV2Query,
  requestPostRoleV2UpdateBasic,
};
