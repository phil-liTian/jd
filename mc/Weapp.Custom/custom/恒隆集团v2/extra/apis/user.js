import instance from './instance'
/* 获取用户remark */
export const getCustomUserInfo = (data) => instance('api/custom/common/GetUserInfo', data,false, {
  apiName: 'getCustomUserInfo',
  isSavePromise: true,
})
export const getCustomUserAndMallCard = (data) => instance('api/custom/Common/GetUserAndMallCard', data, false, {
  apiName: 'getCustomUserAndMallCard',
  isSavePromise: true,
})


/* 获取用户信息 */
export const getMemberProfileV3 = (data) => instance('api/custom/HL/GetMemberProfileV3', data, false,{
  apiName: 'getMemberProfileV3',
  isSavePromise: true,
})
export const getUserInfo = (data) => instance('api/user/user/GetUserInfo', data, false, {
  apiName: 'getUserInfo',
  isSavePromise: true,
})
export const getMallCard = (data) => instance('api/user/user/GetMallCard', data, false, {
  apiName: 'getMallCard',
  isSavePromise: true,
})
export const getNewUserAgreementConfig = (data) => instance('api/user/Agreement/GetNewUserAgreementConfig', data, false, {
  apiName: 'getMallCard',
  isSavePromise: true,
})
