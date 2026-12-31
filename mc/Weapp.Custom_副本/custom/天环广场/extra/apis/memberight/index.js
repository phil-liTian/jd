import instance from '../instance'
const uri = {
  getAvailablePrivileges: 'api/memberight/user/getAvailablePrivileges',
  getMemberCardConfig: 'api/custom/common/GetMemberCardConfig',
}
/**
 * @describe:
 * @user: holmes
 * @date: 2022/5/11
 * @params: 权益列表
 * @return:
 */
export const getAvailablePrivileges = (data) => instance(uri.getAvailablePrivileges, data, true)
export const getMemberCardConfig = (data) => instance(uri.getMemberCardConfig, data, true)
