import { request } from "@/utils/request";

const baseUrl = process.env.VUE_APP_BASE_SYSAPI

///获取url
export function GetSysfunctionUrlByObj(data) {
    return request({
        url: "/Sysfunction/GetSysfunctionUrlByObj",
        data,
    });
}

///获取详情
export function GetSysfunctionResList(data) {
    return request({
        url: "/Sysfunction/GetSysfunctionResList",
        data,
    });
}


//更新
export function UpdateSysfunctionRes(data){
    return request({
        url: "/Sysfunction/UpdateSysfunctionRes",
        data,
    });
}

//更新
export function GetSysfuncCategoryList(data){
    return request({
        url: "/Sysfunction/GetSysfuncCategoryList",
        data,
    });
}