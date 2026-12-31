import { request } from "@/utils/request";

const baseUrl = process.env.VUE_APP_Custom
export function GetmallByGroupId(data) {
    return request({
        url: baseUrl + "/Mall/GetmallByGroupId",
        data,
    });
}

export function GetMallListByCurrentUser(data) {
    return request({
        url: baseUrl + "/JinDi/GetMallListByCurrentUser",
        data,
    });
}


export function GetSysfunctionUrlByObj(data) {
    return request({
        url: "/Sysfunction/GetSysfunctionUrlByObj",
        data,
    });
}