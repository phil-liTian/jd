import { requestV2 } from "@/utils/request";
const baseUrlv3 = process.env.VUE_APP_CustomV3


export function GetIntegralDeductionGroupRule(data) {
    return requestV2({
        url: baseUrlv3 + "/XingHe/Point/GetIntegralDeductionGroupRule",
        data,
    });
}
export function UpdateIntegralDeductionGroupRule(data) {
    return requestV2({
        url: baseUrlv3 + "/XingHe/Point/UpdateIntegralDeductionGroupRule",
        data,
    });
}

export function GetIntegralDeductionMallRuleList(data) {
    return requestV2({
        url: baseUrlv3 + "/XingHe/Point/GetIntegralDeductionMallRuleList",
        data,
    });
}
export function GetIntegralDeductionMallRuleDetail(data) {
    return requestV2({
        url: baseUrlv3 + "/XingHe/Point/GetIntegralDeductionMallRuleDetail",
        data,
    });
}
export function UpdateIntegralDeductionMallRuleStatus(data) {
    return requestV2({
        url: baseUrlv3 + "/XingHe/Point/UpdateIntegralDeductionMallRuleStatus",
        data,
    });
}
export function UpdateIntegralDeductionMallRule(data) {
    return requestV2({
        url: baseUrlv3 + "/XingHe/Point/UpdateIntegralDeductionMallRule",
        data,
    });
}
export function GetIntegralDeductionRecordList(data) {
    return requestV2({
        url: baseUrlv3 + "/XingHe/Point/GetIntegralDeductionRecordList",
        data,
    });
}
export function GetMonthIntegralDeductionRecordList(data) {
    return requestV2({
        url: baseUrlv3 + "/XingHe/Point/GetMonthIntegralDeductionRecordList",
        data,
    });
}

export function GetIntegralDeductionRecordLogs(data) {
    return requestV2({
        url: baseUrlv3 + "/XingHe/Point/GetIntegralDeductionRecordLogs",
        data,
    });
}
export function RollbackIntegralByAdmin(data) {
    return requestV2({
        url: baseUrlv3 + "/XingHe/Point/RollbackIntegralByAdmin",
        data,
    });
}

export function GetMemberCardConfig(data) {
    return requestV2({
        url: baseUrlv3 + "/ShangJia/GetMemberCardConfig",
        data,
    });
}

export function UpdateMonthRecordRemark(data){
    return requestV2({
        url: baseUrlv3 + "/XingHe/Point/UpdateMonthRecordRemark",
        data,
    });
}

export function MonthRecordByMonth(data){
    return requestV2({
        url: baseUrlv3 + "/XingHe/Point/MonthRecordByMonth",
        data,
    });
}

