import request from "@/utils/request";
import store from "@/stores";

const withMallId = (data = {}) => ({
    ...data,
    MallID: data.MallID ?? data.mallId ?? store.getters.mallId
});

export function getScrollMessageConfig(data) {
    return request({
        url: "/api/paas-custom/point/GetScrollMessageConfig",
        data: withMallId(data),
    });
}
export function updateScrollMessageConfig(data) {
    return request({
        url: "/api/paas-custom/point/UpdateScrollMessageConfig",
        data: withMallId(data),
    });
}

export function GetIntegralDeductionRuleList(data) {
    return request({
        url: "/api/paas-custom/point/GetIntegralDeductionRuleList",
        data: withMallId(data),
    });
}
export function GetIntegralDeductionRuleDetail(data) {
    return request({
        url: "/api/paas-custom/point/GetIntegralDeductionRuleDetail",
        data: withMallId(data),
    });
}
export function UpdateIntegralDeductionRuleStatus(data) {
    return request({
        url: "/api/paas-custom/point/UpdateIntegralDeductionRuleStatus",
        data: withMallId(data),
    });
}
export function UpdateIntegralDeductionRule(data) {
    return request({
        url: "/api/paas-custom/point/UpdateIntegralDeductionRule",
        data: withMallId(data),
    });
}
export function GetIntegralDeductionRecordList(data) {
    return request({
        url: "/api/paas-custom/point/GetIntegralDeductionRecordList",
        data: withMallId(data),
    });
}
export function GetIntegralDeductionRecordLogs(data) {
    return request({
        url: "/api/paas-custom/point/GetIntegralDeductionRecordLogs",
        data: withMallId(data),
    });
}
export function RollbackIntegralByAdmin(data) {
    return request({
        url: "/api/paas-custom/point/RollbackIntegralByAdmin",
        data: withMallId(data),
    });
}

export function GetMemberCardConfig(data) {
    return request({
        url: "/api/paas-custom/point/GetMemberCardConfig",
        data: withMallId(data),
    });
}

export function GetShops(data) {
    return request({
        url: "/api/paas-custom/point/GetShops",
        data: withMallId(data)
    });
}

export function GetDeductionConfig(data) {
    return request({
        url: "/api/paas-custom/point/GetDeductionConfig",
        data: withMallId(data),
    });
}

export function UpdateDeductionConfig(data) {
    return request({
        url: "/api/paas-custom/point/UpdateDeductionConfig",
        data: withMallId(data),
    });
}
