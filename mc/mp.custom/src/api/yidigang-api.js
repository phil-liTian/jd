import { request } from "@/utils/request";
const baseUrlv3 = process.env.VUE_APP_CustomV3

export function GetShopList(data) {
    return request({
        url: baseUrlv3 + "/YiDiGangMp/GetShopList",
        data,
    });
}

export function GetProductList(data) {
    return request({
        url: baseUrlv3 + "/YiDiGangMp/GetProductList",
        data,
    });
}

export function GetSelectShopList(data) {
    return request({
        url: baseUrlv3 + "/YiDiGangMp/GetSelectShopList",
        data,
    });
}

export function GetSelectProductList(data) {
    return request({
        url: baseUrlv3 + "/YiDiGangMp/GetSelectProductList",
        data,
    });
}

export function UpdateSelectShop(data) {
    return request({
        url: baseUrlv3 + "/YiDiGangMp/UpdateSelectShop",
        data,
    });
}

export function UpdateSelectProduct(data) {
    return request({
        url: baseUrlv3 + "/YiDiGangMp/UpdateSelectProduct",
        data,
    });
}


export function DeleteShopOrProduct(data) {
    return request({
        url: baseUrlv3 + "/YiDiGangMp/DeleteShopOrProduct",
        data,
    });
}


//售票活动
export function GetActivityTicketList(data) {
    return request({
        url: baseUrlv3 + "/YiDiGangMp/GetActivityTicketList",
        data,
    });
}

export function GetActivityTicketConfig(data) {
    return request({
        url: baseUrlv3 + "/YiDiGangMp/GetActivityTicketConfig",
        data,
    });
}

export function SaveActivityTicketConfig(data) {
    return request({
        url: baseUrlv3 + "/YiDiGangMp/SaveActivityTicketConfig",
        data,
    });
}

export function DeleteActivityTicketConfig(data) {
    return request({
        url: baseUrlv3 + "/YiDiGangMp/DeleteActivityTicketConfig",
        data,
    });
}