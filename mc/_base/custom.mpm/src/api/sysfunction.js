import { request } from "@/utils/request";

///获取url
export function GetSysfunctionUrlByObj(data) {
    return request({
        url: "/api/mp/Sysfunction/GetSysfunctionUrlByObj",
        data,
    });
}

///获取详情
export function GetSysfunctionResList(data) {
    return request({
        url: "/api/mp/Sysfunction/GetSysfunctionResList",
        data,
    });
}


//更新
export function UpdateSysfunctionRes(data){
    return request({
        url: "/api/mp/Sysfunction/UpdateSysfunctionRes",
        data,
    });
}

//更新
export function GetSysfuncCategoryList(data){
    return request({
        url: "/api/mp/Sysfunction/GetSysfuncCategoryList",
        data,
    });
}