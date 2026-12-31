import { request } from "@/utils/request";
import config from"@/utils/config";
import qs from 'qs';

//获取业务数据
export function getBusinessMiniAppData(data) {
    return request({
        baseURL: config.liteappUrl,
        url: "/api/ComponentApi/GetBusinessMiniAppData",
        data:qs.stringify(data),
        headers: { "Content-Type": "application/x-www-form-urlencoded" }
    });
}

//获取项目小程序
export function getLiteAppMalls(mallId) {
    return request({
        baseURL: config.liteappUrl,
        url: "/api/WxMiniAppApi/GetLiteAppMalls?mallId=" + mallId,
        headers: { "Content-Type": "application/x-www-form-urlencoded" }
    });
}

//保存通用码设置
export function saveBusinessMiniAppData(data) {
    return request({
        baseURL: config.liteappUrl,
        url: "/api/ComponentApi/SaveBusinessMiniAppData",
        data:qs.stringify(data),
        headers: { "Content-Type": "application/x-www-form-urlencoded" }
    });
}