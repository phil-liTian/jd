import { request } from "@/utils/request";


// 获取明细列表
export function getMaintOrderPageList(data) {
    return request({
        url: "/maint/order/getPageList",
        method: "post",
        data
    });
}

// 获取详细信息
export function getMaintOrder(data) {
    return request({
        url: "/maint/order/getInfo",
        method: "post",
        data
    });
}

// 查询同一批次开通申请的维保明细
export function getByBatchId(data) {
    return request({
        url: "/maint/order/getByBatchId",
        method: "post",
        data
    });
}

// 审核
export function approve(data) {
    return request({
        url: "/maint/order/approve",
        method: "post",
        data
    });
}

// 查询导出数据量
export function getExportMaintOrderListCount(data) {
    return request({
        url: "/maint/order/getExportMaintOrderListCount",
        method: "post",
        data
    });
}

// 调整维保时段
export function updateTime(data) {
    return request({
        url: "/maint/order/updateTime",
        method: "post",
        data
    });
}

// 调整双签日期时段
export function updateContractTime(data) {
    return request({
        url: "/maint/order/updateContractTime",
        method: "post",
        data
    });
}

