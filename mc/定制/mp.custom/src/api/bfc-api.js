import { request } from "@/utils/request";
const baseUrl = process.env.VUE_APP_Custom

export function GetPetsInfoPageList(data) {
    return request({
        url: baseUrl + "/bfc/GetPetsInfoPageList",
        data,
    });
}

export function GetPetsConfigList(data) {
    return request({
        url: baseUrl + "/bfc/GetPetsConfigList",
        data,
    });
}

export function UpdatePetsConfig(data){
    return request({
        url: baseUrl + "/bfc/UpdatePetsConfig",
        data,
    });
}

export function DownloadPetsInfo(data) {
    return request({
        url: baseUrl + '/bfc/DownloadPetsInfo',
        method: 'post',
        data,
        responseType: 'blob'
    })
}