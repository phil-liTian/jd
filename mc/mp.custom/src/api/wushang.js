import { request } from "@/utils/request";
const baseUrlv3 = process.env.VUE_APP_CustomV3


export function couponMappingList(data) {
    return request({
        url: baseUrlv3 + "/WuShang/couponMappingList",
        data,
    });
}


export function saveCouponMapping(data) {
    return request({
        url: baseUrlv3 + "/WuShang/saveCouponMapping",
        data,
    });
}
export function delCouponMapping(data) {
    return request({
        url: baseUrlv3 + "/WuShang/delCouponMapping",
        data,
    });
}
export function getMisCouponCategory(data) {
    return request({
        url: baseUrlv3 + "/WuShang/getMisCouponCategory",
        data,
    });
}


export function getcardScheduleConfig(data) {
    return request({
        url: baseUrlv3 + "/WuShang/getcardScheduleConfig",
        data,
    });
}
export function savecardScheduleConfig(data) {
    return request({
        url: baseUrlv3 + "/WuShang/savecardScheduleConfig",
        data,
    });
}
