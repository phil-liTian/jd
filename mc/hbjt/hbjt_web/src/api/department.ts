import {
  R,
  RBoolean,
  SysDeptment,
  RListSysDeptment,
  CrmDepartMentAddReqDto,
  CrmDepartMentUpdateReqDto,
  CrmDepartMentGetOneReqDto,
  CrmDepartMentGetOneRespDto,
  RCrmDepartMentGetOneRespDto,
  CrmDepartMentDeleteReqDto,
} from '@/service/types';

import request from '@/service';
/**
 * No description
 *
 * @tags 组织部门管理
 * @name Void
 * @summary 部门树形查询
 * @request POST:/manage/department/getTreeDepartments
 */
export const getTreeDepartments = async (): Promise<RListSysDeptment> => (await request({
  url: '/manage/department/getTreeDepartments',
  method: 'POST',
})).data;
/**
 * No description
 *
 * @tags 组织部门管理
 * @name CrmDepartMentAddReqDto
 * @summary 新建部门
 * @request POST:/manage/department/addDepartMent
 */
export const addDepartMent = async (vo: CrmDepartMentAddReqDto): Promise<RBoolean> => (await request({
  url: '/manage/department/addDepartMent',
  method: 'POST',
  data: vo,
})).data;
/**
 * No description
 *
 * @tags 组织部门管理
 * @name CrmDepartMentUpdateReqDto
 * @summary 编辑部门
 * @request POST:/manage/department/updateDepartMent
 */
export const updateDepartMent = async (vo: CrmDepartMentUpdateReqDto): Promise<RBoolean> => (await request({
  url: '/manage/department/updateDepartMent',
  method: 'POST',
  data: vo,
})).data;
/**
 * No description
 *
 * @tags 组织部门管理
 * @name CrmDepartMentGetOneReqDto
 * @summary 查询单个部门
 * @request POST:/manage/department/getDepartment
 */
export const getDepartment = async (vo: CrmDepartMentGetOneReqDto): Promise<RCrmDepartMentGetOneRespDto> => (await request({
  url: '/manage/department/getDepartment',
  method: 'POST',
  data: vo,
})).data;
/**
 * No description
 *
 * @tags 组织部门管理
 * @name CrmDepartMentDeleteReqDto
 * @summary 删除部门
 * @request POST:/manage/department/deleteDepartment
 */
export const deleteDepartment = async (vo: CrmDepartMentDeleteReqDto): Promise<RCrmDepartMentGetOneRespDto> => (await request({
  url: '/manage/department/deleteDepartment',
  method: 'POST',
  data: vo,
})).data;
/**
 * 查询所有经销店
 */
export const getAllShops = async (vo: any): Promise<any> => (await request({
  url: '/manage/department/getAllShops',
  method: 'POST',
  data: vo,
})).data;

/**
 * 查询所有组织部门
 */
export const getAllDepts = async (vo: any): Promise<any> => (await request({
  url: '/manage/department/getAllDepts',
  method: 'POST',
  data: vo,
})).data;

/**
 * 查询所有卡券
 */
export const getAllCards = async (vo: any): Promise<any> => (await request({
  // url: '/offlinecoupon/query/list',
  url: '/offlinecoupon/query/couponList',
  method: 'GET',
  params: vo,
})).data;

// 获取服务区列表
export function treeList(data: any) {
  return request({
    url: '/dept/treeList',
    method: 'post',
    data,
  });
}
