/*
 * @Author: JoyCode Agent
 * @Date: 2025-11-18
 * @Description: 
 */
import instance from './instance'



export const getMallCardUpCondition = data => {
  return instance('api/user/User/GetMallCardUpConditionV2', data)
}
export const getNewMallCardPreDeCondition = data => {
  return instance('api/customv3/Shared/GetNewMallCardPreDeCondition', data, true)
}

/**
 * 获取用户消费总金额
 * @param {Object} data 请求参数
 * @param {string} data.MallID - 商场ID
 * @param {string} data.UserID - 用户ID
 * @param {string} data.Year - 年份
 * @returns {Promise<Object>} 返回消费总金额数据
 * @property {number} ConsumeAmountSum - 消费总金额
 */
export const getConsumeAmonutSum = data => {
  return instance('api/user/MallCard/GetConsumeAmonutSum', data)
}