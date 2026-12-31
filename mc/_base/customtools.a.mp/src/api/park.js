import { request } from "@/utils/request";
import config from "@/utils/config";

const baseUrl = config.customToolsApi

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
