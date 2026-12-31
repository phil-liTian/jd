import instance from './instance';
export const getCouponByType = function getCouponByType(data) {
    return instance('a/coupon/API/mycoupon/GetCouponByType', data);
};
export const getDetailByID = function getShopByCouponID(data) {
    return instance('a/coupon/API/mycoupon/GetDetailByID', data);
};
/* 获取可用券 */
export const getNotAboutToExpireCoupon = data => instance('a/coupon/API/mycoupon/GetNotAboutToExpireCoupon', data);
