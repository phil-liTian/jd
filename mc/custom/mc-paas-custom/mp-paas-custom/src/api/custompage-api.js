import request from "@/utils/request";

export function templateList(data) {
    return request({
        url:"/api/paas-custom/CustomPage/templateList",
        data,
    });
}
export function saveTemplate(data) {
    return request({
        url: "/api/paas-custom/CustomPage/saveTemplate",
        data,
    });
}
export function templateDetail(data) {
    return request({
        url: "/api/paas-custom/CustomPage/templateDetail",
        data,
    });
}
export function saveTemplateModule(data) {
    return request({
        url: "/api/paas-custom/CustomPage/saveTemplateModule",
        data,
    });
}

export function templateOnline(data) {
    return request({
        url: "/api/paas-custom/CustomPage/templateOnline",
        data,
    });
}

export function templateOffline(data) {
    return request({
        url: "/api/paas-custom/CustomPage/templateOffline",
        data,
    });
}

export function updateTemplate(data) {
    return request({
        url: "/api/paas-custom/CustomPage/updateTemplate",
        data,
    });
}

export function delTemplate(data) {
    return request({
        url: "/api/paas-custom/CustomPage/delTemplate",
        data,
    });
}

export function copyTemplate(data) {
    return request({
        url: "/api/paas-custom/CustomPage/copyTemplate",
        data,
    });
}
export function saveDevConfig(data) {
    return request({
        url: "/api/paas-custom/CustomPage/saveDevConfig",
        data,
    });
}
export function rollbackTemplate(data) {
    return request({
        url: "/api/paas-custom/CustomPage/rollback",
        data,
    });
}
export function gettempLogs(data) {
    return request({
        url: "/api/paas-custom/CustomPage/gettempLogs",
        data,
    });
}
export function TemplateDemographic(data) {
    return request({
        url: "/api/paas-custom/CustomPage/TemplateDemographic",
        data,
    });
}
export function getDays(data) {
    return request({
        url: "/api/paas-custom/CustomPage/getDays",
        data,
    });
}
export function CustomGraphic(data) {
    return request({
        url: "/api/paas-custom/CustomPage/CustomGraphic",
        data,
    });
}
export function getCustomGraphicDays(data) {
    return request({
        url: "/api/paas-custom/CustomPage/getCustomGraphicDays",
        data,
    });
}







