import { request } from "@/utils/request";
import config from "@/utils/config";
const baseUrl = config.customV3

export function templateList(data) {
    return request({
        url: baseUrl + "/CustomPage/templateList",
        data,
    });
}
export function saveTemplate(data) {
    return request({
        url: baseUrl + "/CustomPage/saveTemplate",
        data,
    });
}
export function templateDetail(data) {
    return request({
        url: baseUrl + "/CustomPage/templateDetail",
        data,
    });
}
export function saveTemplateModule(data) {
    return request({
        url: baseUrl + "/CustomPage/saveTemplateModule",
        data,
    });
}

export function templateOnline(data) {
    return request({
        url: baseUrl + "/CustomPage/templateOnline",
        data,
    });
}

export function updateTemplate(data) {
    return request({
        url: baseUrl + "/CustomPage/updateTemplate",
        data,
    });
}

export function delTemplate(data) {
    return request({
        url: baseUrl + "/CustomPage/delTemplate",
        data,
    });
}

export function copyTemplate(data) {
    return request({
        url: baseUrl + "/CustomPage/copyTemplate",
        data,
    });
}
export function saveDevConfig(data) {
    return request({
        url: baseUrl + "/CustomPage/saveDevConfig",
        data,
    });
}
export function rollbackTemplate(data) {
    return request({
        url: baseUrl + "/CustomPage/rollback",
        data,
    });
}
export function gettempLogs(data) {
    return request({
        url: baseUrl + "/CustomPage/gettempLogs",
        data,
    });
}
export function TemplateDemographic(data) {
    return request({
        url: baseUrl + "/CustomPage/TemplateDemographic",
        data,
    });
}
export function getDays(data) {
    return request({
        url: baseUrl + "/CustomPage/getDays",
        data,
    });
}
export function CustomGraphic(data) {
    return request({
        url: baseUrl + "/CustomPage/CustomGraphic",
        data,
    });
}
export function getCustomGraphicDays(data) {
    return request({
        url: baseUrl + "/CustomPage/getCustomGraphicDays",
        data,
    });
}







