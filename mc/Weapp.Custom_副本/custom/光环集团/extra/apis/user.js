import instance from './instance'
import { customV3Options, customV3BaseUrl } from './apiConfig'
const uri = {
  getAvailablePrivileges: 'api/memberight/user/getAvailablePrivileges',
  getMemberGradeSetting: 'api/user/user/GetMemberGradeSetting',
  getMemberCardConfigsAndPrivilegeStyle2: 'api/memberight/user/getMemberCardConfigsAndPrivilegeStyle2',
}

export const getAvailablePrivileges = (data) => instance(uri.getAvailablePrivileges, data)
export const getMemberGradeSetting = (data) => instance(uri.getMemberGradeSetting, data)
export const getMemberCardConfigsAndPrivilegeStyle2 = (data) => instance(uri.getMemberCardConfigsAndPrivilegeStyle2, data)


export const getUserTagList = data => {
  return instance(`${customV3BaseUrl}/Common/GetUserTags`, data, false, customV3Options)
}
