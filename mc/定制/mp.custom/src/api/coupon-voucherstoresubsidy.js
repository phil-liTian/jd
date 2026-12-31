import { request } from "@/utils/request";
const baseUrl = process.env.VUE_APP_Custom

// 代金券商户补贴-获取卡券规则列表
export function getVoucherStoreSubsidyCouponRuleList(data) {
    return request({
        url: baseUrl + "/Coupon/VoucherStoreSubsidyCouponRuleList",
        data,
    });
}

export function getVoucherStoreSubsidyCouponRuleDetail(data) {
    return request({
        url: baseUrl + "/Coupon/VoucherStoreSubsidyCouponRuleDetail",
        data,
    });
}

export function editVoucherStoreSubsidyCouponRule(data) {
    return request({
        url: baseUrl + "/Coupon/VoucherStoreSubsidyCouponRuleEdit",
        data,
    });
}

export function exportVoucherStoreSubsidyUseList(data) {
    return request({
        url: baseUrl + '/Coupon/VoucherStoreSubsidyUseListExport',
        method: 'post',
        data,
        responseType: 'blob'
    })
}

export function exportVoucherStoreSubsidyStoreRuleTemplate(data) {
    return request({
        url: baseUrl + '/Coupon/VoucherStoreSubsidyStoreRuleTemplateExport',
        method: 'post',
        data,
        responseType: 'blob'
    })
}

export function exportVoucherStoreSubsidyCouponRuleList(data) {
    return request({
        url: baseUrl + '/Coupon/VoucherStoreSubsidyCouponRuleListExport',
        method: 'post',
        data,
        responseType: 'blob'
    })
}


export function exportVoucherStoreSubsidyUseReport(data) {
    return request({
        url: baseUrl + '/Coupon/VoucherStoreSubsidyUseReportExport',
        method: 'post',
        data,
        responseType: 'blob'
    })
}


