import instance from './instance'

/* 昂捷券使用记录 */
export const couponChangeAngjie = data =>
  instance('api/customv3/WuShang/CouponChange_angjie', data, false, {
    mallIdKey: 'MallID',
  })
