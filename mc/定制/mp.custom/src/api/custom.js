import { request } from "@/utils/request";

const baseUrl = process.env.VUE_APP_Custom
/** 金地集团定制接口 -- start **/
export function ThirdAccountList(data) {
    return request({
        url: baseUrl + "/JinDi/ThirdAccountList",
        data,
    });
}

export function AddOrEditAccount(data) {
    return request({
        url: baseUrl + "/JinDi/AddOrEditAccount",
        data,
    });
}

export function AccountDetail(data) {
    return request({
        url: baseUrl + "/JinDi/AccountDetail",
        data,
    });
}

export function DeleteAccount(data) {
    return request({
        url: baseUrl + "/JinDi/DeleteAccount",
        data,
    });
}

export function SSOTicket(data) {
    return request({
        url: baseUrl + "/Service/SSOTicket",
        data,
    });
}

export function SearchGift(data) {
    return request({
        url: baseUrl + "/Service/SearchGift",
        data,
    });
}

export function SearchShop(data) {
    return request({
        url: baseUrl + "/Service/SearchShop",
        data,
    });
}

export function SearchPromotion(data) {
    return request({
        url: baseUrl + "/Service/SearchPromotion",
        data,
    });
}

/** 金地集团定制接口 -- end **/


export function AuthBaseGetShopList(data) {
    return request({
        url: baseUrl + "/AuthBase/GetShopList",
        data,
    });
}
export function AuthBaseGetCheckUserBonusAdd(data) {
    return request({
        url: baseUrl + "/AuthBase/CheckUserBonusAdd",
        data,
    });
}
export function AuthBasegetCardsByMallid(data) {
    return request({
        url: baseUrl + "/AuthBase/getCardsByMallid",
        data,
    });
}