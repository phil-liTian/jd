import request from "@/utils/request";

export function getScrollMessageConfig(data) {
    return request({
        url: "/api/paas-custom/point/GetScrollMessageConfig",
        data,
    });
}
export function updateScrollMessageConfig(data) {
    return request({
        url: "/api/paas-custom/point/UpdateScrollMessageConfig",
        data,
    });
}

export function GetIntegralDeductionRuleList(data) {
    return request({
        url: "/api/paas-custom/point/GetIntegralDeductionRuleList",
        data,
    });
}
export function GetIntegralDeductionRuleDetail(data) {
    return request({
        url: "/api/paas-custom/point/GetIntegralDeductionRuleDetail",
        data,
    });
}
export function UpdateIntegralDeductionRuleStatus(data) {
    return request({
        url: "/api/paas-custom/point/UpdateIntegralDeductionRuleStatus",
        data,
    });
}
export function UpdateIntegralDeductionRule(data) {
    return request({
        url: "/api/paas-custom/point/UpdateIntegralDeductionRule",
        data,
    });
}
export function GetIntegralDeductionRecordList(data) {
    return request({
        url: "/api/paas-custom/point/GetIntegralDeductionRecordList",
        data,
    });
}
export function GetIntegralDeductionRecordLogs(data) {
    return request({
        url: "/api/paas-custom/point/GetIntegralDeductionRecordLogs",
        data,
    });
}
export function RollbackIntegralByAdmin(data) {
    return request({
        url: "/api/paas-custom/point/RollbackIntegralByAdmin",
        data,
    });
}

export function GetMemberCardConfig(data) {
    return request({
        url: "/api/paas-custom/point/GetMemberCardConfig",
        data,
    });
}

export function GetShops(data) {
    return request({
        url: "/api/paas-custom/point/GetShops",
        data
    });
}

export function GetDeductionConfig(data) {
    return request({
        url: "/api/paas-custom/point/GetDeductionConfig",
        data,
    });
}

export function UpdateDeductionConfig(data) {
    return request({
        url: "/api/paas-custom/point/UpdateDeductionConfig",
        data,
    });
}
