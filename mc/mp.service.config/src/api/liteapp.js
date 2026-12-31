import { request } from "@/utils/request";

import qs from 'qs';

//获取业务数据
export function getBusinessMiniAppData(data) {
    return request({
        baseURL: process.env.VUE_APP_MP_LIATEAPP,
        url: "/api/ComponentApi/GetBusinessMiniAppData",
        data:qs.stringify(data),
        headers: { "Content-Type": "application/x-www-form-urlencoded" }
    });
}

//获取商场小程序
export function getLiteAppMalls(mallId) {
    return request({
        baseURL: process.env.VUE_APP_MP_LIATEAPP,
        url: "/api/WxMiniAppApi/GetLiteAppMalls?mallId=" + mallId,
        headers: { "Content-Type": "application/x-www-form-urlencoded" }
    });
}

//保存通用码设置
export function saveBusinessMiniAppData(data) {
    return request({
        baseURL: process.env.VUE_APP_MP_LIATEAPP,
        url: "/api/ComponentApi/SaveBusinessMiniAppData",
        data:qs.stringify(data),
        headers: { "Content-Type": "application/x-www-form-urlencoded" }
    });
}