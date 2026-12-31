import instance from '../instance'
const uri = {
    getUserAndMallCard: 'api/user/user/GetUserAndMallCard',
    getUserAndMallcardSetting: 'api/user/user/GetUserAndMallcardSetting',
    getUserPrivilege: 'api/user/User/GetUserPrivilege?_type=3',
    getMallCardUpCondition: 'api/user/User/GetMallCardUpCondition?_type=3',
    getGradeChangeRuleListV2: 'api/user/User/GetGradeChangeRuleListV2?_type=3',
    getMemberRaidersCard: 'api/user/User/GetMemberRaidersCard',
    getMallCardConfig: 'api/shopping/Mall/GetMallCardConfig',
    getUserNo: 'api/shopping/userinfo/GetUserNo',
    getUserBasic: 'api/distribution/user/basic',
    getAvailablePrivileges: 'api/memberight/user/getAvailablePrivileges',
    getMemberGradeSetting: 'api/user/user/GetMemberGradeSetting',
    getMemberCardConfigsAndPrivilegeStyle2: 'api/memberight/user/getMemberCardConfigsAndPrivilegeStyle2',
    
}
/**
 * @describe:
 * @user: holmes
 * @date: 2022/4/8
 * @params: 获取用户信息
 * @return:
 */
export const getUserAndMallCard = (data) => instance(uri.getUserAndMallCard, data)
export const getUserAndMallcardSetting = (data) => instance(uri.getUserAndMallcardSetting, data)
/* 卡列表 */
export const getUserPrivilege = (data) => instance(uri.getUserPrivilege, data)
/* 升级攻略 */
export const getMallCardUpCondition = (data) => instance(uri.getMallCardUpCondition, data)
/**
 * @describe: 升级规则
 * @user: holmes
 * @date: 2022/4/11
 * @params:
 * @return:
 */
export const getGradeChangeRuleListV2 = (data) => instance(uri.getGradeChangeRuleListV2, data)
export const getMemberRaidersCard = (data) => instance(uri.getMemberRaidersCard, data)
/**
 * @describe: 获取卡列表
 * @user: holmes
 * @date: 2022/4/21
 * @params:
 * @return:
 */
export const getMallCardConfig = (data, query) => instance(uri.getMallCardConfig + query, data)
/**
 * @describe: 将uid加密
 * @user: holmes
 * @date: 2022/5/17
 * @params:
 * @return:
 */
export const getUserNo = (data, query) => instance(uri.getUserNo + query, data)
export const getUserBasic = (data, query) => instance(uri.getUserBasic + query, data)

export const getAvailablePrivileges = (data) => instance(uri.getAvailablePrivileges, data)
export const getMemberGradeSetting = (data) => instance(uri.getMemberGradeSetting, data)
export const getMemberCardConfigsAndPrivilegeStyle2 = (data) => instance(uri.getMemberCardConfigsAndPrivilegeStyle2, data)
