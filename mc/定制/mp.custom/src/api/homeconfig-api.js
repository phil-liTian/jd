import { request } from "@/utils/request";
const baseUrl = process.env.VUE_APP_Custom

export function GetHomeConfigByMallID(data){

    return request({
        url: baseUrl + "/jywy/GetHomeConfigByMallID",
        data,
    })
}

export function UpdateHomeConfig(data) {
    return request({
        url: baseUrl + "/jywy/UpdateHomeConfig",
        data,
    });
}

export function UpdateBathComponent(data) {
    return request({
        url: baseUrl + "/jywy/UpdateBathComponent",
        data,
    });
}

export function GetMallServiceByMallID(data) {
    return request({
        url: baseUrl + "/jywy/GetMallServiceByMallID",
        data,
    });
}

export function UpdateMallService(data) {
    return request({
        url: baseUrl + "/jywy/UpdateMallService",
        data,
    });
}

export function GetMemberStrategyByMallID(data) {
    return request({
        url: baseUrl + "/jywy/GetMemberStrategyByMallID",
        data,
    });
}

export function UpdateMemberStrategy(data) {
    return request({
        url: baseUrl + "/jywy/UpdateMemberStrategy",
        data,
    });
}

export function GetArticleCategoryList(data){
    return request({
        url: "/PageV2/GetContentCategory",
        data,
    })
}