import { request } from "@/utils/request";
import config from "@/utils/config";

const baseUrl = config.customToolsApi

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