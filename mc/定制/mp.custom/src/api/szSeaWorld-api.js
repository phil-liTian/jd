import { request } from "@/utils/request";
const baseUrl = process.env.VUE_APP_Custom

// 积分兑换-获取配置
export function getBonusExchangeConfig(data) {
    return request({
        url: baseUrl + "/SZSeaWorld/GetBonusExchangeConfig",
        data,
    });
}

// 积分兑换-更新配置
export function saveBonusExchangeConfig(data) {
    return request({
        url: baseUrl + "/SZSeaWorld/SaveBonusExchangeConfig",
        data,
    });
}

// 积分兑换订单列表
export function getBonusExchangeOrderList(data) {
    return request({
        url: baseUrl + "/SZSeaWorld/GetBonusExchangeOrderList",
        data,
    });
}
// 积分兑换订单列表
export function downloadBonusExchangeOrderList(data) {
    return request({
        url: baseUrl + "/SZSeaWorld/DownloadBonusExchangeOrderList",
        data,
    });
}

