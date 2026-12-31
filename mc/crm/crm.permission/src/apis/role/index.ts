/*
 * @Author: phil
 * @Date: 2025-12-23 13:00:00
 */
import { defHttp } from '../index';
import * as dataPermission from './dataPermission';
import * as tableStructure from './tableStructure';
import * as functionPermission from './function';
export type { RoleDataPermissionUpdateParams } from './dataPermission';

// 角色查询参数类型
export interface QueryRoleParams {
  /** 创建时间结束 */
  createTimeEnd?: string;
  /** 创建时间开始 */
  createTimeStart?: string;
  /** 创建人 */
  creator?: string;
  /** 关键词 */
  keyword?: string;
  /** 页码 */
  pageIndex?: number;
  /** 每页条数 */
  pageSize?: number;
  /** 角色来源 1.预置角色 2.自定义角色 */
  roleSource?: 1 | 2;
  /** 更新时间结束 */
  updateTimeEnd?: string;
  /** 更新时间开始 */
  updateTimeStart?: string;
  /** 更新人 */
  updator?: string;
}

// 角色新增参数类型
export interface InsertRoleParams {
  /** 角色编码（不能包含中文） */
  code: string;
  /** 角色描述 */
  desc?: string;
  /** 角色名称 */
  name: string;
  /** 角色来源 */
  roleSource?: number;
}

// 角色删除参数类型
export interface DeleteRoleParams {
  /** 角色ID */
  roleId: number;
}

// 角色引用检查参数类型
export interface CheckReferencedParams {
  /** 角色ID */
  roleId: number;
}

// 角色更新基本信息参数类型
export interface UpdateBasicRoleParams {
  /** 角色描述 */
  desc?: string;
  /** 角色名称 */
  name?: string;
  /** 角色ID */
  roleId: number;
}

// 角色生成编码参数类型
export interface GenerateCodeParams {
  /** 空对象 */
}

// 角色列表项类型
export interface RoleListItem {
  /** 角色编码 */
  code: string;
  /** 创建时间 */
  createTime: string;
  /** 创建人 */
  creator: string;
  /** 角色描述 */
  desc?: string;
  /** 角色ID */
  roleId: number;
  /** 角色名称 */
  name: string;
  /** 角色来源 1.预置角色 2.自定义角色 */
  roleSource: 1 | 2;
  /** 更新时间 */
  updateTime: string;
  /** 更新人 */
  updator: string;
}

// 角色查询响应类型
export interface QueryRoleResponse {
  /** 列表数据 */
  list: RoleListItem[];
  /** 总条数 */
  total: number;
}

// 角色查询接口
export const requestPostRoleQuery = (data: QueryRoleParams): Promise<QueryRoleResponse> => {
  return defHttp.post({
    url: '/api/pmsn/role/v2/query',
    data,
  });
};

// 角色新增接口
export const requestPostRoleInsert = (data: InsertRoleParams) => {
  return defHttp.post({
    url: '/api/pmsn/role/v2/insert',
    data,
  });
};

// 角色删除接口
export const requestPostRoleDelete = (data: DeleteRoleParams) => {
  return defHttp.post({
    url: '/api/pmsn/role/v2/delete',
    data,
  });
};

// 角色引用检查接口
export const requestPostRoleCheckReferenced = (data: CheckReferencedParams) => {
  return defHttp.post({
    url: '/api/pmsn/role/v2/checkReferenced',
    data,
  });
};

// 角色更新基本信息接口
export const requestPostRoleUpdateBasic = (data: UpdateBasicRoleParams) => {
  return defHttp.post({
    url: '/api/pmsn/role/v2/updateBasic',
    data,
  });
};

// 角色生成编码接口
export const requestPostRoleGenerateCode = (data: GenerateCodeParams = {}) => {
  return defHttp.post({
    url: '/api/pmsn/role/v2/generateCode',
    data,
  });
};

// 角色绑定用户参数类型
export interface BindUsersParams {
  /** 角色ID */
  roleId: number;
  /** 用户ID列表 */
  userIds: number[];
}

// 角色获取基本信息参数类型
export interface GetBasicRoleParams {
  /** 角色ID */
  roleId: number;
}

// 角色绑定用户接口
export const requestPostRoleBindUsers = (data: BindUsersParams) => {
  return defHttp.post({
    url: '/api/pmsn/role/v2/bindUsers',
    data,
  });
};

// 角色获取基本信息接口
export const requestPostRoleGetBasic = (data: GetBasicRoleParams) => {
  return defHttp.post({
    url: '/api/pmsn/role/v2/getBasic',
    data,
  });
};

export default {
  name: 'RoleReq',
  requestPostRoleQuery,
  requestPostRoleInsert,
  requestPostRoleDelete,
  requestPostRoleCheckReferenced,
  requestPostRoleUpdateBasic,
  requestPostRoleGenerateCode,
  requestPostRoleBindUsers,
  requestPostRoleGetBasic,
  ...dataPermission,
  ...tableStructure,
  ...functionPermission,
};
