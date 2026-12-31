import instance from '../../apis/instance'

/* 获取用户信息 */
export const getMemberProfileV3 = (data) => instance('api/custom/HL/GetMemberProfileV3', data, false,{
  apiName: 'getMemberProfileV3',
  isSavePromise: true,
})
/* 积分信息 */
export const getPointAccountInfo = (data) => instance('api/custom/hl/GetPointAccountInfo', data)
export const getMemberCardConfigsAndPrivilegeStyle = (data) => instance('api/memberight/user/getMemberCardConfigsAndPrivilegeStyle', data)

