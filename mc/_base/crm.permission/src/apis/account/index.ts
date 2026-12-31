/*
 * @Author: phil
 * @Date: 2026-01-23 14:00:00
 * @Description: 账号管理相关接口
 */
import { defHttp } from '../index';

// 获取分页用户列表
export interface GetPageUserParams {
  keyword?: string;
  pageIndex: number;
  pageSize: number;
}

export interface GetPageUserResponse {
  // 根据实际返回数据结构定义
  data: any[];
  total: number;
  pageIndex: number;
  pageSize: number;
}

// 根据角色获取用户列表
export interface GetUsersByRoleParams {
  // pageIndex: number;
  // pageSize: number;
  roleId: number;
}

export interface GetUsersByRoleResponse {
  // 根据实际返回数据结构定义
  data: any[];
  total: number;
  pageIndex: number;
  pageSize: number;
}

/**
 * 获取分页用户列表
 * @param params 查询参数
 * @returns 用户列表数据
 */
export const requestGetPageUser = (params: GetPageUserParams) => {
  return defHttp.post({
    url: '/api/pmsn/account/getPageUser',
    data: params,
  });
};

/**
 * 根据角色获取用户列表
 * @param params 查询参数
 * @returns 用户列表数据
 */
export const requestGetUsersByRole = (params: GetUsersByRoleParams) => {
  return defHttp.post({
    url: '/api/pmsn/account/getUsersByRole',
    data: params,
  });
};

export default {
  name: 'AccountReq',
  requestGetPageUser,
  requestGetUsersByRole,
};