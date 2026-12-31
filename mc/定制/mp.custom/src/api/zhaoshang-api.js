import { request } from "@/utils/request";
const baseUrl = process.env.VUE_APP_CustomV3

export function getConfigList(data) {
    return request({
        url: baseUrl + "/ZhaoShang/GetConfigList",
        data,
    });
}


export function getConfig(data) {
    return request({
        url: baseUrl + "/ZhaoShang/GetConfig",
        data,
    });
}

export function updateConfig(data) {
    return request({
        url: baseUrl + "/ZhaoShang/UpdateConfig",
        data,
    });
}


export function getAgreementAutoRecordPage(data) {
    return request({
        url: baseUrl + "/ZhaoShang/GetAgreementAutoRecordPage",
        data,
    });
}

export function getOpenDoorRecordPage(data) {
    return request({
        url: baseUrl + "/ZhaoShang/GetOpenDoorRecordPage",
        data,
    });
}


export function getSelectConfigList(data){
    return request({
        url: baseUrl + "/ZhaoShang/GetSelectConfigList",
        data,
    });
}


export function exportOpenDoorRecord(data){
    return request({
        url: baseUrl + "/ZhaoShang/ExportOpenDoorRecord",
        data,
    });
}

export function exportAgreementAutoRecord(data){
    return request({
        url: baseUrl + "/ZhaoShang/ExportAgreementAutoRecord",
        data,
    });
}