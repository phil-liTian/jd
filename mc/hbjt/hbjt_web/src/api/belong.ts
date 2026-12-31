import {
  RBoolean,
  CrmBelongSelectReqDto,
  TableDataInfoCrmBelongSelectRespDto,
  CrmBelongAddReqDto,
  CrmBelongDeleteReqDto,
  CrmBelongUpdateReqDto,
} from '@/service/types';

import request from '@/service';
/**
 * No description
 *
 * @tags 成本归属管理
 * @name CrmBelongSelectReqDto
 * @summary 查询成本归属
 * @request POST:/manage/belong/selectBelong
 */
export const selectBelong = async (vo: CrmBelongSelectReqDto): Promise<TableDataInfoCrmBelongSelectRespDto> => {
  const response = await request({
    url: '/manage/belong/selectBelong',
    method: 'POST',
    data: vo,
  });
  return response.data;
};
/**
 * No description
 *
 * @tags 成本归属管理
 * @name CrmBelongAddReqDto
 * @summary 成本归属添加
 * @request POST:/manage/belong/addBelong
 */
export const saveBelong = async (vo: CrmBelongAddReqDto): Promise<RBoolean> => (await request({
  url: '/manage/belong/addBelong',
  method: 'POST',
  data: vo,
})).data;
/**
 * No description
 *
 * @tags 成本归属管理
 * @name CrmBelongDeleteReqDto
 * @summary 成本归属删除
 * @request POST:/manage/belong/deleteBelong
 */
export const deleteBelong = async (vo: CrmBelongDeleteReqDto): Promise<RBoolean> => (await request({
  url: '/manage/belong/deleteBelong',
  method: 'POST',
  data: vo,
})).data;
/**
 * No description
 *
 * @tags 成本归属管理
 * @name CrmBelongUpdateReqDto
 * @summary 成本归属更新
 * @request POST:/manage/belong/updateBelong
 */
export const updateBelong = async (vo: CrmBelongUpdateReqDto): Promise<RBoolean> => (await request({
  url: '/manage/belong/updateBelong',
  method: 'POST',
  data: vo,
})).data;
