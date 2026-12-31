/*
 * @Author: Do not edit
 * @Date: 2022-02-11 11:35:43
 * @LastEditors: lqiao
 * @LastEditTime: 2022-02-16 17:07:04
 * @FilePath: \Weapp.Custom\custom\吾悦月租车\extra\apis\card\index.ts
 * @Description:
 */
import { ApiRes } from '../../../@types/apiRes'
import instance from '../instance'

const uris = {
  getUserBindCards: 'api/customv3/WuYue/getUserBindCards',
  getValidateBindData: 'api/customv3/WuYue/getValidateBindData',
  editCard: 'api/customv3/WuYue/editCard',
  bindCardNo: 'api/customv3/WuYue/bindCardNo',
  unbindCard: 'api/customv3/WuYue/unbindCard',
  getWyParkConfigById: 'api/customv3/WuYue/getWyParkConfigById',
  cardDetail: 'api/customv3/WuYue/cardDetail',
}

export const getUserBindCards = function(): Promise<ApiRes<unknown>> {
  return instance(uris.getUserBindCards)
}
/**
 * @description 验证车牌是否被绑定
 * @param data
 * @returns
 */
export const getValidateBindData = function(data): Promise<ApiRes<unknown>> {
  return instance(uris.getValidateBindData, data)
}
/**
 * @description 绑定车牌
 * @param data
 * @returns
 */
export const bindCardNo = function(data): Promise<ApiRes<unknown>> {
  return instance(uris.bindCardNo, data, false)
}
/**
 * @description 修改绑定车牌
 * @param data
 * @returns
 */
export const editCard = function(data): Promise<ApiRes<unknown>> {
  return instance(uris.editCard, data, false)
}
/**
 * @description 解绑车牌
 * @param data
 * @returns
 */
export const unbindCard = function(data): Promise<ApiRes<unknown>> {
  return instance(uris.unbindCard, data, false)
}
/**
 * @description 获取车场列表
 * @param data
 * @returns
 */
export const getWyParkConfigById = function(data): Promise<ApiRes<unknown>> {
  return instance(uris.getWyParkConfigById, data)
}
/**
 * @description 获取车场列表
 * @param data
 * @returns
 */
export const cardDetail = function(data): Promise<ApiRes<unknown>> {
  return instance(uris.cardDetail, data)
}
