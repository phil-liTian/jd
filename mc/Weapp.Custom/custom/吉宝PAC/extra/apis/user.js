import instance from './instance'
import common from '../../utils/common'
import {customV3BaseUrl, customV3Options} from './apiConfig'

const urls = {
  getMyCouponCount: 'api/user/Coupon/GetMyCouponCount',
  getMallCardUpCondition: 'api/user/User/GetMallCardUpCondition',
}

/**
 * @describe: 券包数量
 * @user: holmes
 * @date: 2022/7/7
 * @params:
 * @return:
 */

export const getMyCouponCount = data => instance(urls.getMyCouponCount, data, false, {
  isSavePromise: true,
  apiName: `getMyCouponCount${data?.SearchType}`,
})
export const getMallCardUpCondition = data => instance(urls.getMallCardUpCondition, data, false, {
  isSavePromise: true,
  apiName: 'getMallCardUpCondition',
})


export const getMemberTagByUserID = data => {
  if(common.isLogin()) {
    return instance('api/customv3/Shared/GetMemberTagByUserID', data, false)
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


export const getUserTagList = data => {
  return instance(`${customV3BaseUrl}/Common/GetUserTags`, data, false, customV3Options)
}
