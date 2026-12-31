import instance from './instance'
import common from '../../utils/common'
import {customV3BaseUrl, customV3Options} from './apiConfig'

export const getMyCouponCount = data => instance('api/user/Coupon/GetMyCouponCount', data, false, {noShowLoading: true})

export const getMemberTagByUserID = data => {
  if(common.isLogin()) {
    return instance(`${customV3BaseUrl}/Shared/GetMemberTagByUserID`, data, false,  {
      noShowLoading: true,
      ...customV3Options,
      apiName: 'GetMemberTagByUserID',
      isSavePromise: true,
    })
  }
  return  new Promise((resolve) => {
    resolve({
      d: {
        bizCode: 1,
        data: {
          MemberTagList: [],
        },
      },
    })
  })
}

export const getUserInfo = data => instance('api/user/user/GetUserInfo', data,false)
/**
* @describe:
* @user: holmes
* @date: 2024/08/01 15:59:51
* @params: data: {
            Avatar: 头像
          }
* @return:
*/
export const updateUser = (data, options = {}) => instance('api/user/user/UpdateUser', data,false, {
  ...options,
})

export const getMallCardUpCondition = data => {
  return instance('api/user/User/GetMallCardUpConditionV2', data)
}