/*
 * @Author: Do not edit
 * @Date: 2022-02-14 18:31:24
 * @LastEditors: lqiao
 * @LastEditTime: 2022-02-21 11:59:02
 * @FilePath: \Weapp.Custom\custom\吾悦月租车\extra\apis\apply\index.ts
 * @Description: 
 */

import { ApiRes } from 'custom/吾悦月租车/@types/apiRes'
import instance from '../instance'

const uris = {
  createApply: 'api/customv3/WuYue/createApply',
  getApplyById: 'api/customv3/WuYue/getApplyById',
  submitApply: 'api/customv3/WuYue/submitApply',
  reshApply: 'api/customv3/WuYue/reshApply',
  getApplyRecord: 'api/customv3/WuYue/getApplyRecord',
  cancelApply: 'api/customv3/WuYue/cancelApply',
}

/**
 * @description 创建申请单
 * @param data 
 * @returns 
 */
export const createApply = function(data):Promise<ApiRes<unknown>> {
  return instance(uris.createApply, data)
}
/**
 * @description 查询申请单详情
 * @param data 
 * @returns 
 */
export const getApplyById = function(data):Promise<ApiRes<unknown>> {
  return instance(uris.getApplyById, data)
}
/**
 * @description 提交申请单
 * @param data 
 * @returns 
 */
 export const submitApply = function(data):Promise<ApiRes<unknown>> {
  return instance(uris.submitApply, data)
}
/**
 * @description 重新提交申请单
 * @param data 
 * @returns 
 */
 export const reshApply = function(data):Promise<ApiRes<unknown>> {
  return instance(uris.reshApply, data)
}
/**
 * @description 申请单记录
 * @param data 
 * @returns 
 */
 export const getApplyRecord = function(data):Promise<ApiRes<unknown>> {
  return instance(uris.getApplyRecord, data)
}
/**
 * @description 取消申请
 * @param data 
 * @returns 
 */
 export const cancelApply = function(data):Promise<ApiRes<unknown>> {
  return instance(uris.cancelApply, data)
}