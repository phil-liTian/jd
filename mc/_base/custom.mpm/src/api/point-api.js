import { requestV2 } from "@/utils/request";
import config from "@/utils/config";
const baseUrlv3 = config.customV3


export function getScrollMessageConfig(data) {
    return requestV2({
        url: baseUrlv3 + "/point/GetScrollMessageConfig",
        data,
    });
}
export function updateScrollMessageConfig(data) {
    return requestV2({
        url: baseUrlv3 + "/point/UpdateScrollMessageConfig",
        data,
    });
}

export function GetIntegralDeductionRuleList(data) {
    return requestV2({
        url: baseUrlv3 + "/point/GetIntegralDeductionRuleList",
        data,
    });
}
export function GetIntegralDeductionRuleDetail(data) {
    return requestV2({
        url: baseUrlv3 + "/point/GetIntegralDeductionRuleDetail",
        data,
    });
}
export function UpdateIntegralDeductionRuleStatus(data) {
    return requestV2({
        url: baseUrlv3 + "/point/UpdateIntegralDeductionRuleStatus",
        data,
    });
}
export function UpdateIntegralDeductionRule(data) {
    return requestV2({
        url: baseUrlv3 + "/point/UpdateIntegralDeductionRule",
        data,
    });
}
export function GetIntegralDeductionRecordList(data) {
    return requestV2({
        url: baseUrlv3 + "/point/GetIntegralDeductionRecordList",
        data,
    });
}
export function GetIntegralDeductionRecordLogs(data) {
    return requestV2({
        url: baseUrlv3 + "/point/GetIntegralDeductionRecordLogs",
        data,
    });
}
export function RollbackIntegralByAdmin(data) {
    return requestV2({
        url: baseUrlv3 + "/point/RollbackIntegralByAdmin",
        data,
    });
}

export function GetMemberCardConfig(data) {
    return requestV2({
        url: baseUrlv3 + "/point/GetMemberCardConfig",
        data,
    });
}

export function GetShops(data) {
    return requestV2({
        url: baseUrlv3+"/point/GetShops",
        data
    });
}

export function GetDeductionConfig(data) {
    return requestV2({
        url: baseUrlv3 + "/point/GetDeductionConfig",
        data,
    });
}

export function UpdateDeductionConfig(data) {
    return requestV2({
        url: baseUrlv3 + "/point/UpdateDeductionConfig",
        data,
    });
}
