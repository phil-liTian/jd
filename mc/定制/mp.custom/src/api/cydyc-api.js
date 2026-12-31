import { request } from "@/utils/request";
const baseUrl = process.env.VUE_APP_Custom
const baseUrlv3 = process.env.VUE_APP_CustomV3

export function GetRentalApplyList(data) {
    return request({
        url: baseUrlv3 + "/cydyc/GetRentalApplyList",
        data,
    });
}

export function GetRentalGlobalConfig(data) {
    return request({
        url: baseUrlv3 + "/cydyc/GetRentalGlobalConfig",
        data,
    });
}


export function SaveRentalConfig(data) {
    return request({
        url: baseUrlv3 + "/cydyc/SaveRentalConfig",
        data,
    });
}

export function GetRentalConfigList(data) {
    return request({
        url: baseUrlv3 + "/cydyc/GetRentalConfigList",
        data,
    });
}

export function GetRentalContentList(data) {
    return request({
        url: baseUrlv3 + "/cydyc/GetRentalContentList",
        data,
    });
}


export function GetRentalContentDetail(data) {
    return request({
        url: baseUrlv3 + "/cydyc/GetRentalContentDetail",
        data,
    });
}


export function SaveRentalContent(data) {
    return request({
        url: baseUrlv3 + "/cydyc/SaveRentalContent",
        data,
    });
}
