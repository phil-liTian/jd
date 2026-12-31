import instance from './instance'
import api from '../../utils/config/api.js'
const uris = {
  getSignListV2: `${api.ApiRootUrl_Hui_Activity}GetDZSignOrderList`,
  getXtdActList: `${api.ApiRootUrl_Hui_Activity}GetXtdActList`,
}
/**
 * @describe: 获取头部组件配置
 * @user: holmes
 * @date: 2022/3/28
 * @params:
 * @return:
 */

export const getSignListV2 = function (data) {
  return instance(uris.getSignListV2, data, true, 'MallID')
}

/**
 * 新天地活动列表
 * /Activity/GetXtdActList
 * @param {Object} data { CategoryID, Sort, ActLabel,ActSelLabel, StartTime, EndTime, PageIndex, PageSize }
 * res.d 为活动数组 [{ ID, Name, Photo, PayType, PayBonus, PayAmount, ActLabels, Status, StartTime, EndTime, ActAddress, SignCount }]
 * @returns Promise<ApiRes>
 */
export const getXtdActList = data =>
  instance(uris.getXtdActList, data, false, {
    mallIdKey: 'MallID',
    noShowLoading: true,
    apiName: `getXtdActList_${data.CategoryID}`,
  })
