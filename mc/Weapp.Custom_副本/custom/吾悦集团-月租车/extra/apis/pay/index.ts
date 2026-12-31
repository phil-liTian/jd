/*
 * @Author: Do not edit
 * @Date: 2022-02-22 15:00:41
 * @LastEditors: lqiao
 * @LastEditTime: 2022-02-25 11:11:44
 * @FilePath: \Weapp.Custom\custom\吾悦月租车\extra\apis\pay\index.ts
 * @Description: 
 */
import { ApiRes } from 'custom/吾悦月租车/@types/apiRes'
import instance from '../instance'

const uris = {
  payOfApply: 'api/customv3/WuYue/payOfApply',
  payOrderDetail: 'api/customv3/WuYue/payOrderDetail',
  payOrderbyApplyId: 'api/customv3/WuYue/payOrderbyApplyId',
  payOrderList: 'api/customv3/WuYue/payOrderList',
  cancelPay: 'api/customv3/WuYue/cancelPay',
}

export const payOfApply = function(data):Promise<ApiRes<unknown>> {
  return instance(uris.payOfApply, data, false)
}
export const payOrderDetail = function(data):Promise<ApiRes<unknown>> {
  return instance(uris.payOrderDetail, data, false)
}
export const payOrderbyApplyId = function(data):Promise<ApiRes<unknown>> {
  return instance(uris.payOrderbyApplyId, data, true)
}
export const payOrderList = function(data):Promise<ApiRes<unknown>> {
  return instance(uris.payOrderList, data, true)
}
export const cancelPay = function(data):Promise<ApiRes<unknown>> {
  return instance(uris.cancelPay, data, false)
}