import { request } from "@/utils/request";
const baseUrlv3 = process.env.VUE_APP_CustomV3

//获取券配置列表
export function GetCouponMappingList(data) {
    return request({
        url: baseUrlv3 + "/JiaTingHui/Coupon/GetCouponMappingList",
        data,
    });
}
//获取券配置详情
export function GetCouponMappingInfo(data) {
    return request({
        url: baseUrlv3 + "/JiaTingHui/Coupon/GetCouponMappingInfo",
        data,
    });
}

//修改券配置状态
export function UpdateCouponMappingStatus(data) {
    return request({
        url: baseUrlv3 + "/JiaTingHui/Coupon/UpdateCouponMappingStatus",
        data,
    });
}

//编辑券映射配置
export function SaveCouponMappingInfo(data) {
    return request({
        url: baseUrlv3 + "/JiaTingHui/Coupon/SaveCouponMappingInfo",
        data,
    });
}

//获取券映射编辑记录
export function GetCouponMappingLogs(data){
    return request({
        url:baseUrlv3 + "/JiaTingHui/Coupon/GetCouponMappingLogs",
        data,
    })
}

//获取券记录列表
export function GetCouponRecordList(data){
    return request({
        url:baseUrlv3 + "/JiaTingHui/Coupon/GetCouponRecordList",
        data,
    })
}


//获取券记录日志
export function GetCouponRecordLogs(data){
    return request({
        url:baseUrlv3 + "/JiaTingHui/Coupon/GetCouponRecordLogs",
        data,
    })
}