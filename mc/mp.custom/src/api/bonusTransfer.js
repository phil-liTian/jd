import { request } from "@/utils/request";
const baseUrl = process.env.VUE_APP_Custom

// 积分转赠订单列表
export function getOrderList(data) {
    return request({
        url: baseUrl + "/BonusTransfer/GetOrderList",
        data,
    });
}

export function downloadOrderList(data) {
    return request({
        url: baseUrl + "/BonusTransfer/DownloadOrderList",
        data,
    });
}

