/*
 * @Author: JoyCode Agent
 * @Date: 2025-11-18
 * @Description: 优惠券相关接口
 */
import instance from './instance'

const uris = {
  getMyCouponCount: 'api/user/Coupon/GetMyCouponCount',
}

/**
 * @describe: 获取我的优惠券数量
 * @params: data - 请求参数，MallID 会自动添加
 * @return: Promise
 */
export const getMyCouponCount = function (data) {
  return instance(uris.getMyCouponCount, data, false, {
    mallIdKey: 'MallId',
  })
}