import { requestV2 } from "@/utils/request";
const baseUrlv3 = process.env.VUE_APP_CustomV3


export function getScrollMessageConfig(data) {
    return requestV2({
        url: baseUrlv3 + "/xhj/GetScrollMessageConfig",
        data,
    });
}
export function updateScrollMessageConfig(data) {
    return requestV2({
        url: baseUrlv3 + "/xhj/UpdateScrollMessageConfig",
        data,
    });
}

export function GetIntegralDeductionRuleList(data) {
    return requestV2({
        url: baseUrlv3 + "/xhj/GetIntegralDeductionRuleList",
        data,
    });
}
export function GetIntegralDeductionRuleDetail(data) {
    return requestV2({
        url: baseUrlv3 + "/xhj/GetIntegralDeductionRuleDetail",
        data,
    });
}
export function UpdateIntegralDeductionRuleStatus(data) {
    return requestV2({
        url: baseUrlv3 + "/xhj/UpdateIntegralDeductionRuleStatus",
        data,
    });
}
export function UpdateIntegralDeductionRule(data) {
    return requestV2({
        url: baseUrlv3 + "/xhj/UpdateIntegralDeductionRule",
        data,
    });
}
export function GetIntegralDeductionRecordList(data) {
    return requestV2({
        url: baseUrlv3 + "/xhj/GetIntegralDeductionRecordList",
        data,
    });
}
export function GetIntegralDeductionRecordLogs(data) {
    return requestV2({
        url: baseUrlv3 + "/xhj/GetIntegralDeductionRecordLogs",
        data,
    });
}
export function RollbackIntegralByAdmin(data) {
    return requestV2({
        url: baseUrlv3 + "/xhj/RollbackIntegralByAdmin",
        data,
    });
}

export function GetMemberCardConfig(data) {
    return requestV2({
        url: baseUrlv3 + "/ShangJia/GetMemberCardConfig",
        data,
    });
}

export function getExchangeConfig(data){
       return requestV2({
        url: baseUrlv3 + "/xhj/ThePoint/GetExchangeConfig",
        data,
    });
}

export function updateExchangeConfig(data){
       return requestV2({
        url: baseUrlv3 + "/xhj/ThePoint/UpdateExchangeConfig",
        data,
    });
}

export function getExchangeRecordPage(data){
       return requestV2({
        url: baseUrlv3 + "/xhj/ThePoint/GetExchangeRecordPage",
        data,
    });
}

export function exchangeRecordExport(data){
       return requestV2({
        url: baseUrlv3 + "/xhj/ThePoint/ExchangeRecordExport",
        data,
    });
}


export function getMallBITag(data){
       return requestV2({
        url: baseUrlv3 + "/xhj/ThePoint/GetMallBITag",
        data,
    });
}