import instance from '../instance'
const uri = {
  getMyCouponCount: 'api/user/Coupon/GetMyCouponCount',
}
/**
 * @describe:
 * @user: holmes
 * @date: 2022/5/11
 * @params: 获优惠券数量
 * @return:
 */
export const getMyCouponCount = (data) => instance(uri.getMyCouponCount, data, true, { mallIdKey: 'MallID' })
