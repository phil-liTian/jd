/*
 * @Author: JoyCode Agent
 * @Date: 2025-11-18
 */
import instance from './instance'
import api from '../../utils/config/api'
const baseUrl = api.ApiRootUrl_Gift

export const getGiftInfoList = function (data) {
  return instance(`${baseUrl}giftmanager/GetGiftInfoList`, data, false, {
    mallIdKey: 'mid',
  })
}
export const getGiftCategoryList = function (data) {
  return instance(`${baseUrl}giftmanager/GetGiftCategoryList`, data, false, {
    mallIdKey: 'mid',
  })
}
