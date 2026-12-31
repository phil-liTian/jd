import {customV3BaseUrl, customV3Options} from '../../../extra/apis/apiConfig'
import instance from '../../../extra/apis/instance'

/**
 * @describe: 查询荟聚活动 http://yapi.mallcoo.cn/project/411/interface/api/50191
 * @user: holmes
 * @date: 2024/2/5
 * @params:
 * @return:
 */
export const getQueueActivityDetail = data => instance(`${customV3BaseUrl}/HJActivity/GetQueueActivityDetail`, data, false, customV3Options)
/**
 * @describe: 获取排队信息
 * @user: holmes
 * @date: 2024/2/5
 * @params:
 * @return:
 */
export const getQueueInfo = data => instance(`${customV3BaseUrl}/HJActivity/GetQueueInfo`, data, false, customV3Options)

/**
 * @describe: 排队信息填写
 * @user: holmes
 * @date: 2024/2/5
 * @params:
 * @return:
 */
export const fillQueueInfo = data => instance(`${customV3BaseUrl}/HJActivity/FillQueueInfo`, data, false, customV3Options)
export const confirmQueueInfo = data => instance(`${customV3BaseUrl}/HJActivity/ConfirmQueueInfo`, data, false, customV3Options)
export const cancelQueueInfo = data => instance(`${customV3BaseUrl}/HJActivity/CancelQueueInfo`, data, false, customV3Options)
export const getQueueDetail = data => instance(`${customV3BaseUrl}/HJActivity/GetQueueDetail`, data, false, customV3Options)
export const confirmQueue = data => instance(`${customV3BaseUrl}/HJActivity/ConfirmQueue`, data, true, customV3Options)
export const getActivityConfig = data => instance(`${customV3BaseUrl}/HJActivity/GetActivityConfig`, data, false, customV3Options)

export const getBlackInfo= data => instance(`${customV3BaseUrl}/HJActivity/GetBlackInfo`,data,true,{
  ...customV3Options,
  apiName: 'getBlackInfo',
  isSavePromise: true,
})
