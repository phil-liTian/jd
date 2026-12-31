import instance from './instance'

/**
 * @describe: 获取开卡信息
 * @user: holmes
 * @date: 2022/7/28
 * @return:
 * @param { Object } data requestBody
 */

export const getForOpenCard = data => {
  return instance('api/user/user/GetMallCardForMember', data, false, { mallIdKey: 'MallID', noShowLoading: true })
}
export const getUserAndMallCard = data => {
  return instance('api/user/user/GetUserAndMallCard', data)
}
/* 获取用户信息 */
export const getForMemberCard = data => {
  return instance('api/user/mallcardsetting/GetForMemberCard', data)
}
