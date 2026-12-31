import { request } from "@/utils/request";
const baseUrl = process.env.VUE_APP_Custom

export function UploadSurveyList(data) {
    return request({
        url: baseUrl + "/zsjt/UploadSurveyList",
        data,
    });
}

export function MatchingSurveyMembers(data) {
    return request({
        url: baseUrl + "/zsjt/MatchingSurveyMembers",
        data,
    });
}

export function GetOperateList(data) {
    return request({
        url: baseUrl + "/zsjt/GetOperateList",
        data,
    });
}


export function OrderLogList(data) {
    return request({
        url: baseUrl + "/zsjt/OrderLogList",
        data,
    });
}

export function DeleteOperateByID(data) {
    return request({
        url: baseUrl + "/zsjt/DeleteOperateByID",
        data,
    });
}

export function DownloadSurveyInfo(data) {
    return request({
        url: baseUrl + "/zsjt/DownloadSurveyInfo",
        data,
    });
}