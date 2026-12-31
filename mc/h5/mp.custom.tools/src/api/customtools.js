import { request } from "@/utils/request";

const baseUrl = process.env.VUE_APP_CustomTools

export function GetMallList(data) {
    return request({
        url: baseUrl + "/Service/GetMallList",
        data,
    });
}

export function GetCommonApiList(data) {
    return request({
        url: baseUrl + "/Service/GetCommonApiList",
        data,
    });
}

export function GetGroupList(data) {
    return request({
        url: baseUrl + "/Service/GetGroupList",
        data,
    });
}