import { request } from "@/utils/request";
const baseUrl = process.env.VUE_APP_Custom

export function GetAdsMaskByMallID(data) {
    return request({
        url: baseUrl + "/xytgh/GetAdsMaskByMallID",
        data,
    });
}

export function UpdateAdsMask(data) {
    return request({
        url: baseUrl + "/xytgh/UpdateAdsMask",
        data,
    });
}
