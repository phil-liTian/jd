import instance from './instance'
import {customV3Options,customV3BaseUrl} from './apiConfig'

export const getNoticeFavoriteAndCheckinCount = (data) => instance('api/user/User/GetNoticeFavoriteAndCheckinCount', data, true)
export const getUserInfo = (data) => instance('api/custom/common/GetUserInfo', data, true)

export const getMemberCardConfig = (data) => instance('api/custom/common/GetMemberCardConfig', data, true)

export const queryCardBalance = (data) => instance(`${customV3BaseUrl}/xSJC/QueryCardBalance`, data, false,customV3Options)

export const queryRand = (data) => instance(`${customV3BaseUrl}/xSJC/QueryRand`, data, false,{
  ...customV3Options,
  noShowLoading: true,
})

export const modifyPassword = (data) => instance(`${customV3BaseUrl}/xSJC/ModifyPassword`, data, false,customV3Options)


export const getMallCard = (data) => instance('api/user/user/GetMallCard', data, false,customV3Options)