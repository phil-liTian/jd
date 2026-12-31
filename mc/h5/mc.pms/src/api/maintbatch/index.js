import { request } from "@/utils/request";

// 获取批量操作列表
export function getMaintBatchPageList(data) {
    return request({
        url: "/maint/batch/getPageList",
        method: "post",
        data
    });
}

// 获取批量操作明细
export function getMaintBatchById(data) {
    return request({
        url: "/maint/batch/getById",
        method: "post",
        data
    });
}