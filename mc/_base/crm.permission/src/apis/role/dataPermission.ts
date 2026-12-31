/*
 * @Author: phil
 * @Date: 2026-01-04 10:00:00
 */
import { defHttp } from '../index';

// 角色数据权限配置管理相关接口

// 字段条件配置创建或更新请求
interface FieldConditionDTO {
  // 根据实际字段补充，具体字段需要参考业务需求
  [key: string]: any;
}

// 字段权限配置创建或更新请求
interface FieldPermissionDTO {
  // 根据实际字段补充，具体字段需要参考业务需求
  [key: string]: any;
}

// 批量表请求
interface BatchTableRequest {
  /** 操作类型 1:全部可见2:均不可见3:部分可见 */
  actionType?: number;
  /** 应用类型 */
  appType?: number;
  /** 数据库名称 */
  databaseName?: string;
  /** 字段条件配置列表 */
  fieldConditionDTOList?: FieldConditionDTO[];
  /** 字段权限配置列表 */
  fieldPermissionDTOList?: FieldPermissionDTO[];
  /** 物理表名称 */
  physicalTableName?: string;
  /** 表名称 */
  tableName?: string;
}

// 角色数据权限配置列表查询参数
interface RoleDataPermissionListParams {
  /** 应用类型 */
  appType?: string;
  /** 创建时间结束时间 */
  createTimeEnd?: string;
  /** 创建时间开始时间 */
  createTimeStart?: string;
  /** 创建人 */
  creator?: string;
  /** 创建人ID */
  creatorId?: number;
  /** 数据库名称 */
  databaseName?: string;
  /** 页码 */
  pageIndex?: number;
  /** 每页条数 */
  pageSize?: number;
  /** 角色ID */
  roleId?: number;
  /** 角色名称 */
  roleName?: string;
  /** 状态 */
  status?: number;
  /** 表名称 */
  tableName?: string;
  /** 更新时间结束时间 */
  updateTimeEnd?: string;
  /** 更新时间开始时间 */
  updateTimeStart?: string;
}

// 角色数据权限配置详情查询参数
interface RoleDataPermissionDetailParams {
  /** 角色数据权限配置ID */
  id: number;
}

// 角色数据权限配置保存参数
interface RoleDataPermissionSaveParams {
  /** 操作类型 1:全部可见2:均不可见3:部分可见 */
  actionType?: number;
  /** 应用类型 */
  appType?: number;
  /** 数据库名称 */
  databaseName?: string;
  /** 字段条件配置列表 */
  fieldConditionDTOList?: FieldConditionDTO[];
  /** 字段权限配置列表 */
  fieldPermissionDTOList?: FieldPermissionDTO[];
  /** 角色ID */
  roleId: number;
  /** 角色名称 */
  roleName?: string;
  /** 物理表名称 */
  physicalTableName?: string;
  /** 表名称 */
  tableName?: string;
}

// 角色数据权限配置更新参数
export interface RoleDataPermissionUpdateParams {
  /** 操作类型 1:全部可见2:均不可见3:部分可见 */
  actionType?: number;
  /** 应用类型 */
  appType?: number;
  /** 数据库名称 */
  databaseName?: string;
  /** 字段条件配置列表 */
  fieldConditionDTOList?: FieldConditionDTO[];
  /** 字段权限配置列表 */
  fieldPermissionDTOList?: FieldPermissionDTO[];
  /** 主键ID，更新时必填 */
  id: number;
  /** 物理表名称 */
  physicalTableName?: string;
  /** 角色ID */
  roleId?: number;
  /** 角色名称 */
  roleName?: string;
  /** 表名称 */
  tableName?: string;
}

// 角色数据权限配置删除参数
interface RoleDataPermissionDeleteParams {
  /** 角色数据权限配置ID */
  id: number;
}

// 角色数据权限新增或更新参数（基于CRM元数据）
interface RoleDataPermissionAddOrUpdateParams {
  /** 操作类型 1:全部可见2:均不可见3:部分可见 */
  actionType?: number;
  /** 应用类型 */
  appType?: number;
  /** 数据库名称 */
  databaseName?: string;
  /** 字段条件配置列表 */
  fieldConditionDTOList?: FieldConditionDTO[];
  /** 字段权限配置列表 */
  fieldPermissionDTOList?: FieldPermissionDTO[];
  /** 主键ID，更新时必填 */
  id?: number;
  /** 物理表名称 */
  physicalTableName?: string;
  /** 角色ID */
  roleId?: number;
  /** 角色名称 */
  roleName?: string;
  /** 表名称 */
  tableName?: string;
}

// 批量添加角色数据权限参数（基于CRM元数据）
interface RoleDataPermissionBatchAddParams {
  /** 操作类型 */
  actionType?: number;
  /** 应用类型 */
  appType?: number;
  /** 批量表请求列表 */
  batchTableRequests: BatchTableRequest[];
  /** 规则id有则更新没有创建 */
  id?: number;
  /** 角色ID */
  roleId: number;
  /** 角色名称 */
  roleName?: string;
}

// 获取字段权限参数（基于CRM元数据）
interface GetFieldPermissionParams {
  /** 物理表名 */
  physicalTableName?: string;
  /** 角色数据权限ID */
  roleDataPermissionId?: number;
  /** 角色数据权限表ID */
  roleDataPermissionTableId?: number;
}

/**
 * 获取角色数据权限配置列表
 * @param data 查询参数
 * @returns 角色数据权限配置列表
 */
export const requestGetRoleDataPermissionList = (data: RoleDataPermissionListParams) => {
  return defHttp.post({
    url: '/api/pmsn/roleDataPermission/list',
    data,
  });
};

/**
 * 获取角色数据权限配置详情
 * @param data 查询参数
 * @returns 角色数据权限配置详情
 */
export const requestGetRoleDataPermissionDetail = (data: RoleDataPermissionDetailParams) => {
  return defHttp.post({
    url: '/api/pmsn/roleDataPermission/getById',
    data,
  });
};

/**
 * 保存角色数据权限配置
 * @param data 保存参数
 * @returns 保存结果
 */
export const requestSaveRoleDataPermission = (data: RoleDataPermissionSaveParams) => {
  return defHttp.post({
    url: '/api/pmsn/roleDataPermission/add',
    data,
  });
};

/**
 * 更新角色数据权限配置
 * @param data 更新参数
 * @returns 更新结果
 */
export const requestUpdateRoleDataPermission = (data: RoleDataPermissionUpdateParams) => {
  return defHttp.post({
    url: '/api/pmsn/roleDataPermission/update',
    data,
  });
};

/**
 * 删除角色数据权限配置
 * @param data 删除参数
 * @returns 删除结果
 */
export const requestDeleteRoleDataPermission = (data: RoleDataPermissionDeleteParams) => {
  return defHttp.post({
    url: '/api/pmsn/roleDataPermission/delete/id',
    data,
  });
};

/**
 * 批量添加角色数据权限配置
 * @param data 批量添加参数
 * @returns 添加结果
 */
export const requestBatchAddRoleDataPermission = (data: {
  /** 操作类型 1:全部可见2:均不可见3:部分可见 */
  actionType?: number;
  /** 批量表请求列表 */
  batchTableRequests: BatchTableRequest[];
  /** 角色ID */
  roleId: number;
  /** 角色名称 */
  roleName?: string;
}) => {
  return defHttp.post({
    url: '/api/pmsn/roleDataPermission/batch/add',
    data,
  });
};

/**
 * 批量删除角色数据权限配置
 * @param data 删除参数
 * @returns 删除结果
 */
export const requestBatchDeleteRoleDataPermission = (data: { ids: number[] }) => {
  return defHttp.post({
    url: '/api/pmsn/roleDataPermission/delete/batch',
    data,
  });
};

/**
 * 新增或更新角色数据权限配置
 * @param data 新增或更新参数
 * @returns 操作结果
 */
export const requestAddOrUpdateRoleDataPermission = (data: RoleDataPermissionAddOrUpdateParams) => {
  return defHttp.post({
    url: '/api/pmsn/roleDataPermission/addOrUpdate',
    data,
  });
};

/**
 * 批量添加角色数据权限配置
 * @param data 批量添加参数
 * @returns 添加结果
 */
export const requestBatchAddRoleDataPermissionV2 = (data: RoleDataPermissionBatchAddParams) => {
  return defHttp.post({
    url: '/api/pmsn/roleDataPermission/batch/add',
    data,
  });
};

/**
 * 获取字段权限配置
 * @param data 查询参数
 * @returns 字段权限配置
 */
export const requestGetFieldPermission = (data: GetFieldPermissionParams) => {
  return defHttp.post({
    url: '/api/pmsn/roleDataPermission/getFieldPermission',
    data,
  });
};
