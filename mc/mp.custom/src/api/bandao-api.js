import { request } from "@/utils/request";
const baseUrlv3 = process.env.VUE_APP_CustomV3

export function GetCouponConfigList(data) {
    return request({
        url: baseUrlv3 + "/BanDao/getCouponConfigList",
        data,
    });
}

export function SaveOrUpdateCouponConfig(data) {
    return request({
        url: baseUrlv3 + "/BanDao/saveOrUpdateCouponConfig",
        data,
    });
}


export function GetCouponConfigDetail(data) {
    return request({
        url: baseUrlv3 + "/BanDao/getCouponConfigDetail",
        data,
    });
}



export function DeleteCouponConfig(data) {
    return request({
        url: baseUrlv3 + "/BanDao/deleteCouponConfig",
        data,
    });
}


export function addVisaConfig(data) {
    return request({
        url: baseUrlv3 + "/BanDao/AddVisaConfig",
        data,
    });
}


export function getVisaConfig(data) {
    return request({
        url: baseUrlv3 + "/BanDao/GetVisaConfig",
        data,
    });
}

export function addConsumeConfig(data){
      return request({
        url: baseUrlv3 + "/BanDao/AddConsumeConfig",
        data,
    });
}

export function getConsumeConfig(data){
      return request({
        url: baseUrlv3 + "/BanDao/GetConsumeConfig",
        data,
    });
}

export function addQueryYearConfig(data){
    return request({
        url: baseUrlv3 + "/BanDao/AddQueryYearConfig",
        data,
    });
}

export function getQueryYearConfig(data){
     return request({
        url: baseUrlv3 + "/BanDao/GetQueryYearConfig",
        data,
    });
}