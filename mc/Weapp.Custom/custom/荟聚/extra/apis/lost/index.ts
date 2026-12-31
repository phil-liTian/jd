/*
 * @Author: Do not edit
 * @Date: 2022年4月19日
 * @LastEditors: lqiao
 * @LastEditTime: 2022年4月19日 17点28分
 * @FilePath: \Weapp.Custom\custom\无锡荟聚\extra\apis\apply\index.ts
 * @Description: 
 */

import { ApiRes } from '../../../@types/apiRes'
import instance from '../instance'

const uris = {
  getServiceRegisterConfig: 'api/customv3/HJ/GetServiceRegisterConfig',
  getLostArticleRegistrationRecordList: 'api/customv3/HJ/GetLostArticleRegistrationRecordList',
  getLostArticleRegistrationRecord: 'api/customv3/HJ/GetLostArticleRegistrationRecord',
  lostArticleRegistration: 'api/customv3/HJ/LostArticleRegistration',
  updateLostArticleStatus: 'api/customv3/HJ/UpdateLostArticleStatus',
  getRecruitmentOrderNoByOrderNo: 'api/customv3/hj/getRecruitmentOrderNoByOrderNo',
}

/**
 * @description 获取配置
 * @param Type 3：广播服务,4：失物/拾捡
 * @returns 
 */
export const getServiceRegisterConfig = function (data): Promise<ApiRes<unknown>> {
  return instance(uris.getServiceRegisterConfig, data, false, { mallIdKey: 'MallID' })
}
/**
 * @description 获取失物列表
 * @param data 
 * @returns 
 */
export const getLostArticleRegistrationRecordList = function (data): Promise<ApiRes<unknown>> {
  return instance(uris.getLostArticleRegistrationRecordList, data, false, { mallIdKey: 'MallID' })
}
/**
 * @description 获取失物详情
 * @param data 
 * @returns 
 */
export const getLostArticleRegistrationRecord = function (data): Promise<ApiRes<unknown>> {
  return instance(uris.getLostArticleRegistrationRecord, data, false, { mallIdKey: 'MallID' })
}
/**
 * @description 失物下单
 * @param data 
 * @returns 
 */
export const lostArticleRegistration = function (data): Promise<ApiRes<unknown>> {
  return instance(uris.lostArticleRegistration, data, false, { mallIdKey: 'MallID' })
}
/**
 * @description 取消下单
 * @param data 
 * @returns 
 */
export const updateLostArticleStatus = function (data): Promise<ApiRes<unknown>> {
  return instance(uris.updateLostArticleStatus, data, false, { mallIdKey: 'MallID' })
}
/**
 * @description 搜索订单
 * @param data 
 * @returns 
 */
export const getRecruitmentOrderNoByOrderNo = function (data): Promise<ApiRes<unknown>> {
  return instance(uris.getRecruitmentOrderNoByOrderNo, data, false, { mallIdKey: 'MallID' })
}
