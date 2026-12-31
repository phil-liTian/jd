import { request } from "@/utils/request";
import config from "@/utils/config";
// const baseUrl = process.env.VUE_APP_Custom
const baseUrlV3 = config.customV3

export function saveXADYCMemberDiscount(data) {
    return request({
        url: baseUrlV3 + "/XADYC/saveXADYCMemberDiscount",
        data,
    });
}

export function delXADYCMemberDiscount(data) {
    return request({
        url: baseUrlV3 + "/XADYC/delXADYCMemberDiscount",
        data,
    });
}

export function getMemberDiscountList(data) {
    return request({
        url: baseUrlV3 + "/XADYC/getMemberDiscountList",
        data,
    });
}

export function importXADYCMemberDiscount(data) {
    return request({
        url: baseUrlV3 + "/XADYC/importXADYCMemberDiscount",
        data,
    });
}

export function getTSShopIds(data) {
    return request({
        url: baseUrlV3 + "/XADYC/getTSShopIds",
        data,
    });
}

export function saveTSShopIds(data) {
    return request({
        url: baseUrlV3 + "/XADYC/saveTSShopIds",
        data,
    });
}
