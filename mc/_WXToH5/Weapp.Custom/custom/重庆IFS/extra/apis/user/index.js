import instance from '../instance'
const api = require('../../../utils/config/api.js')
const uri = {
  getUserAndMallCard: 'api/user/user/GetUserAndMallCard',
  getUserAndMallcardSetting: 'api/user/user/GetUserAndMallcardSetting',
  getUserPrivilege: 'api/user/User/GetUserPrivilege?_type=3',
  getMallCardUpCondition: 'api/user/User/GetMallCardUpCondition?_type=3',
  getGradeChangeRuleListV2: 'api/user/User/GetGradeChangeRuleListV2?_type=3',
  getUserInfo: 'api/custom/ifs/getuserinfo',
  getListMedal: 'api/customv2/IFS/ListMedal',
  getListByMedalIds: 'api/medal/medal/getListByMedalIds',
  getMallCard: 'api/user/MallCard/Get',
  getNoticeFavoriteAndCheckinCount: 'api/user/user/GetNoticeFavoriteAndCheckinCount',
}
/**
 * @describe:
 * @user: holmes
 * @date: 2022/4/8
 * @params: 获取用户信息
 * @return:
 */
export const getUserAndMallCard = data => instance(uri.getUserAndMallCard, data)
export const getUserAndMallcardSetting = data => instance(uri.getUserAndMallcardSetting, data)
/* 卡列表 */
export const getUserPrivilege = data => instance(uri.getUserPrivilege, data)
/* 升级攻略 */
export const getMallCardUpCondition = data => instance(uri.getMallCardUpCondition, data)
/**
 * @describe: 升级规则
 * @user: holmes
 * @date: 2022/4/11
 * @params:
 * @return:
 */
export const getGradeChangeRuleListV2 = data => instance(uri.getGradeChangeRuleListV2, data)

export const getUserInfo = (data, config) => instance(uri.getUserInfo, data, false,  config)
/**
 * @describe: 获取勋章列表
 * @user: holmes
 * @date: 2022/4/20
 * @params:
 * @return:
 */

export const getListMedal = (data, config) => instance(uri.getListMedal, data, false, config)
export const getListByMedalIds = (data, config) => instance(uri.getListByMedalIds, data, false, config)
export const getMallCard = (data, config) => instance(uri.getMallCard, data, false, config)
/**
 * @describe: 获取未读消息数
 * @user: holmes
 * @date: 2022/4/24
 * @params:
 * @return:
 */
export const getNoticeFavoriteAndCheckinCount = (data, config) => new Promise((resolve, reject) => { 
  instance(`${api.ApiRoutUrl_Msg2}notifyMessage/getUnReadMessageCount`, data, false, config).then(res => { 
    
    resolve({
      d: {
        UnReadNoticeCount: res?.d?.count || 0,
      },
    })
  }).catch(reject)
})