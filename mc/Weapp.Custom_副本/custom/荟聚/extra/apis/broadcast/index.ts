/*
 * @Author: Do not edit
 * @Date: 2022年4月19日
 * @LastEditors: lqiao
 * @LastEditTime: 2022年4月19日 17点28分
 * @FilePath: \Weapp.Custom\custom\无锡荟聚\extra\apis\apply\index.ts
 * @Description: 
 */

import { ApiRes } from '../../../../../@types/api'
import instance from '../instance'

const uris = {
  broadcastRegistration: 'api/customv3/HJ/BroadcastRegistration',
  cancelBroadcast: 'api/customv3/HJ/CancelBroadcast',
  getBroadcastRegistrationRecord: 'api/customv3/HJ/getBroadcastRegistrationRecord',
}

/**
 * @description 广播下单
 * @param data 
 * @returns 
 */
export const broadcastRegistration = function (data): Promise<ApiRes<unknown>> {
  return instance(uris.broadcastRegistration, data, false, { mallIdKey: 'MallID' })
}
/**
 * @description 获取广播详情
 * @param data 
 * @returns 
 */
export const getBroadcastRegistrationRecord = function (data): Promise<ApiRes<unknown>> {
  return instance(uris.getBroadcastRegistrationRecord, data, false, { mallIdKey: 'MallID' })
}
/**
 * @description 取消下单
 * @param data 
 * @returns 
 */
export const cancelBroadcast = function (data): Promise<ApiRes<unknown>> {
  return instance(uris.cancelBroadcast, data, false, { mallIdKey: 'MallID' })
}
