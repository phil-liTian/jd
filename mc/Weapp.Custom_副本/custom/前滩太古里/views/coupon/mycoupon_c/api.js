import instance from '../../../extra/apis/instance'
export const getCouponByType = data => instance('a/coupon/API/mycoupon/GetCouponByType',data)

export const getShopListByIds = data => instance('api/customv3/TaikooLi/GetShopListByIDs',data, false, {
  mallIdKey: 'MallID',
})
