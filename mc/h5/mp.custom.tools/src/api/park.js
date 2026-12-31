import { request } from "@/utils/request";

const baseUrl = process.env.VUE_APP_CustomTools

export function LogList(data) {
    return request({
        url: baseUrl + "/Park/LogList",
        data,
    });
}

export function RealTimeReport(data) {
    return request({
        url: baseUrl + "/Park/RealTimeReport",
        data,
    });
}
export function GetCommonApiList(data) {
    return request({
        url: baseUrl + "/Park/GetCommonApiList",
        data,
    });
}
