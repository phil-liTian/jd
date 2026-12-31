import { request } from "@/utils/request";
const baseUrlv3 = process.env.VUE_APP_CustomV3

export function GetStoredCardConfigByMallID(data) {
    return request({
        url: baseUrlv3 + "/JGH/GetStoredCardConfig",
        data,
    });
}

export function SaveStoredCardConfig(data) {
    return request({
        url: baseUrlv3 + "/JGH/SaveStoredCardConfig",
        data,
    });
}

export function SaveStoredCardCategoryConfig(data) {
    return request({
        url: baseUrlv3 + "/JGH/SaveStoredCardCategoryConfig",
        data,
    });
}

export function GetStoredCardList(data) {
    return request({
        url: baseUrlv3 + "/JGH/GetStoredCardList",
        data,
    });
}

export function UpdateStoredCardRank(data) {
    return request({
        url: baseUrlv3 + "/JGH/UpdateStoredCardRank",
        data,
    });
}

export function ChangeStoredCardStatus(data) {
    return request({
        url: baseUrlv3 + "/JGH/ChangeStoredCardStatus",
        data,
    });
}


export function GetStoredCardDetail(data) {
    return request({
        url: baseUrlv3 + "/JGH/GetStoredCardDetail",
        data,
    });
}

export function UpdateStoredCard(data) {
    return request({
        url: baseUrlv3 + "/JGH/UpdateStoredCard",
        data,
    });
}



export function GetStoredCardOrderList(data) {
    return request({
        url: baseUrlv3 + "/JGH/GetStoredCardOrderList",
        data,
    });
}

export function GetStoredCardOrderLogs(data) {
    return request({
        url: baseUrlv3 + "/JGH/GetStoredCardOrderLogs",
        data,
    });
}


export function GetStoredCardRefundOrderList(data) {
    return request({
        url: baseUrlv3 + "/JGH/GetStoredCardRefundOrderList",
        data,
    });
}

export function RefundByAdmin(data) {
    return request({
        url: baseUrlv3 + "/JGH/RefundByAdmin",
        data,
    });
}

export function RefundAuditByAdmin(data) {
    return request({
        url: baseUrlv3 + "/JGH/refundAuditByAdmin",
        data,
    });
}

export function GetStoredCardRefundOrderLogs(data) {
    return request({
        url: baseUrlv3 + "/JGH/GetStoredCardRefundOrderLogs",
        data,
    });
}


export function StoreSaleQuery(data) {
    return request({
        url: baseUrlv3 + "/JGH/StoreSaleQuery",
        data,
    });
}


export function GetStoredCardLog(data) {
    return request({
        url: baseUrlv3 + "/JGH/GetStoredCardLog",
        data,
    });
}
