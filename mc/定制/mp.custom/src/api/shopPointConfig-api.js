import { request } from "@/utils/request";
const baseUrl = process.env.VUE_APP_CustomV3

export function getShopPointConfig(data) {
    return request({
        url: baseUrl + '/ShopPointConfig/GetShopPointConfig',
        method: 'post',
        data,
    })
}

export function updateShopPointConfig(data) {
    return request({
        url: baseUrl + '/ShopPointConfig/UpdateShopPointConfig',
        method: 'post',
        data,
    })
}
