import { customV3Options, customV3BaseUrl } from './apiConfig'
import instance from './instance'
export const receiveCouponByEmployee = data => instance(`${customV3BaseUrl}/XTD/ReceiveCouponByEmployee`, data, false, customV3Options)
/**
* @describe: https://yapi.mallcoo.cn/project/411/interface/api/59185
* @user: holmes
* @date: 2025/05/06 15:54:53
* @params:
* @return: 
*/
export const queryMemberHasJoinActivity = data => instance(`${customV3BaseUrl}/XTD/queryMemberHasJoinActivity`, data, false, customV3Options)
export const syncMemberToXTD = data => instance(`${customV3BaseUrl}/XTD/syncMemberToXTD`, data, false, customV3Options)

export const queryLTMemberInfo = data => instance(`${customV3BaseUrl}/XTD/queryLTMemberInfo`, data, false, customV3Options)
export const addMemberTag = data => instance(`${customV3BaseUrl}/XTD/addMemberTag`, data, true, customV3Options)

/**
 * 获取会籍商场列表
 * @describe: https://yapi.mallcoo.cn/project/411/interface/api/xxxxx
 * @params: MallID
 * @return: 商场列表
 */
export const getGroupMallList = data => instance(`${customV3BaseUrl}/Mall/GetGroupMallList`, data, false, customV3Options)

/**
 * 获取会籍
 * @describe: https://yapi.mallcoo.cn/project/411/interface/api/xxxxx
 * @params: MallID
 * @return: HJMallId
 */
export const getMemberHjProject = data => instance(`${customV3BaseUrl}/XTD/GetMemberHjProject`, data, false, customV3Options)

/**
 * 修改会籍
 * @describe: https://yapi.mallcoo.cn/project/411/interface/api/xxxxx
 * @params: MallID, HJMallId
 * @return:
 */
export const updateMemberHjProject = data => instance(`${customV3BaseUrl}/XTD/UpdateMemberHjProject`, data, true, customV3Options)