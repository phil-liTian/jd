import { request } from "@/utils/request";

// 获取维保列表
export function getMaintPageList(data) {
    return request({
        url: "/maint/getPageList",
        method: "post",
        data
    });
}

// 获取维保列表 通过或商场、集团、项目查询
export function getListByMall(data) {
    return request({
        url: "/maint/getListByMall",
        method: "post",
        data
    });
}

// 维保信息确认
export function confirmMaint(data) {
    return request({
        url: "/maint/confirmMaint",
        method: "post",
        data
    });
}


// 更新维保信息
export function update(data) {
    return request({
        url: "/maint/update",
        method: "post",
        data
    });
}

// 强制停用
export function disable(data) {
    return request({
        url: "/maint/disable",
        method: "post",
        data
    });
}

// 强制启用
export function enable(data) {
    return request({
        url: "/maint/enable",
        method: "post",
        data
    });
}

// 调整维保时间
export function updateTime(data) {
    return request({
        url: "/maint/updateTime",
        method: "post",
        data
    });
}

// 申请延期
export function delay(data) {
    return request({
        url: "/maint/delay",
        method: "post",
        data
    });
}

// 试用续订
export function renewFree(data) {
    return request({
        url: "/maint/renewFree",
        method: "post",
        data
    });
}

// 申请续保
export function renewFee(data) {
    return request({
        url: "/maint/renewFee",
        method: "post",
        data
    });
}

// 申请续保（批量）
export function renewFeeBatch(data) {
    return request({
        url: "/maint/renewFeeBatch",
        method: "post",
        data
    });
}

// 紧急延期
export function emergencyDelay(data) {
    return request({
        url: "/maint/emergencyDelay",
        method: "post",
        data
    });
}

// 查询导出数据量
export function getExportMaintListCount(data) {
    return request({
        url: "/maint/getExportMaintListCount",
        method: "post",
        data
    });
}
