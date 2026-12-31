import { request } from "@/utils/request";
const baseUrl = process.env.VUE_APP_CustomV3

export function getUserAndMallCard(data) {
    return request({
        url: baseUrl + "/ZHuoYue/GetUserAndMallCard",
        data,
    });
}

export function getUserExpiredBouns(data){
    return request({
        url: baseUrl + "/ZHuoYue/GetUserExpiredBouns",
        data,
    });
}

export function getMallCardUpCondition(data){
    return request({
        url: baseUrl + "/ZHuoYue/GetMallCardUpCondition",
        data,
    });
}

export function getMallCardPreDeCondition(data){
    return request({
        url: baseUrl + "/ZHuoYue/GetMallCardPreDeCondition",
        data,
    });
}

export function getUserTags(data)
{
    return request({
        url: baseUrl + "/ZHuoYue/GetUserTags",
        data,
    });
}

export function updateMemberExt(data){
    return request({
        url: baseUrl + "/ZHuoYue/UpdateMemberExt",
        data,
    });
}

export function updateSearchFound(data){
    return request({
        url: baseUrl + "/ZHuoYue/UpdateSearchFound",
        data,
    });
}

export function getSearchFoundList(data){
    return request({
        url: baseUrl + "/ZHuoYue/GetSearchFoundList",
        data,
    });
}

export function getSearchFound(data){
    return request({
        url: baseUrl + "/ZHuoYue/GetSearchFound",
        data,
    });
}

export function updateSearchFoundStatus(data){
    return request({
        url: baseUrl + "/ZHuoYue/UpdateSearchFoundStatus",
        data,
    });
}