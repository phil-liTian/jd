import instance from './instance'

const urls = {
  getMyCouponCount: 'api/user/Coupon/GetMyCouponCount',
}

/**
 * @describe: 券包数量
 * @user: holmes
 * @date: 2022/7/7
 * @params:
 * @return:
 */

export const getMyCouponCount = data => instance(urls.getMyCouponCount, data)
