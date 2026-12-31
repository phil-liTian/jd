import { request } from "@/utils/request";

const baseUrlV3 = process.env.VUE_APP_CustomV3

export function getStackingCouponConfigList(data){
    return request({
        url: baseUrlV3 + "/SuNing/getStackingCouponConfigList",
        data,
    });
}

export function saveStackingCouponConfig(data){
    return request({
        url: baseUrlV3 + "/SuNing/saveStackingCouponConfig",
        data,
    });
}

export function getStackingCouponConfig(data){
    return request({
        url: baseUrlV3 + "/SuNing/getStackingCouponConfig",
        data,
    });
}

export function changeStackingCouponConfigStatus(data){
    return request({
        url: baseUrlV3 + "/SuNing/changeStackingCouponConfigStatus",
        data,
    });
}

export function getMemberTradeRecordList(data){
    return request({
        url: baseUrlV3 + "/SuNing/getMemberTradeRecordList",
        data,
    });
}

export function setDirectRefund(data){
    return request({
        url: baseUrlV3 + "/SuNing/setDirectRefund",
        data,
    });
}

export function recordOpLogs(data){
    return request({
        url: baseUrlV3 + "/SuNing/recordOpLogs",
        data,
    });
}




