import instance from './instance'
import { customV3BaseUrl, customV3Options } from './apiConfig'
export const getIdCheck = data => {
  return new Promise((resolve, reject) => {
    instance(`${customV3BaseUrl}/CYDYC/GetIdCheckV2`, data, false, customV3Options).then(res => {
      if (res.d.bizCode === 1) {
        resolve(true)
      }else{
        reject({
          data,
          code: 1,
        })
      }
    }).catch((e) => {
      reject(e)
    })
  })
}

export const getUserTagList = data => {
  return instance(`${customV3BaseUrl}/Common/GetUserTags`, data, false, customV3Options)
}

export const getMallCard = data => {
  return instance('api/user/MallCard/Get_Encrypt', data)
}
export const getUserProjectTypeExpiryBonus = data => {
  return instance('api/user/Bonus/GetUserProjectTypeExpiryBonus', data)
}

/**
 * 按时间统计用户待清零积分总和
 * @param {Object} data - 请求参数
 * @param {string} [data.ExpiredTime] - 过期时间，格式：'2027-02-03 00:00:00'，为 null 时查询全部
 * @returns {Promise<{TotalBonus: number}>} 返回数据
 * @returns {number} TotalBonus - 待清零积分总和
 */
export const getUserTotalClearBonus = data => {
  return instance('api/user/Bonus/GetUserTotalClearBonus', data)
}

/**
 * 会员待清零积分明细查询
 * @param {Object} data - 请求参数
 * @param {string} [data.ExpiredTime] - 过期时间，格式：'2027-02-03 00:00:00'，为 null 时查询全部
 * @returns {Promise<Array>} 返回数据
 * @returns {string} [].ProjectType - 项目类型
 * @returns {string} [].ProjectTypeDesc - 项目类型描述
 * @returns {string} [].ExpireTime - 清零时间
 * @returns {number} [].BonusType - 积分类型：1基础积分，2活动积分
 * @returns {number} [].ClearBonus - 清零积分
 * @returns {number} [].ProjectId - 项目ID
 * @returns {string} [].ProjectName - 项目名称
 */
export const getUserProjectTypeExpiryAllBonus = data => {
  return instance('api/user/Bonus/GetUserProjectTypeExpiryAllBonus', data)
}

/**
 * 会员剩余积分查询（按项目类型维度聚合统计）
 * @param {Object} data - 请求参数
 * @param {string} [data.ExpiredTime] - 过期时间，格式：'2027-02-03 00:00:00'，为 null 时查询全部
 * @returns {Promise<Array>} 返回数据
 * @returns {string} [].ProjectType - 项目类型
 * @returns {string} [].ProjectTypeDesc - 项目类型描述
 * @returns {number} [].ClearBonus - 清零积分
 */
export const getUserProjectTypeBonus = data => {
  return instance('api/user/Bonus/GetUserProjectTypeBonus', data)
}
