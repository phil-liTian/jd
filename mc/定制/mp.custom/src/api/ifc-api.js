import { request } from "@/utils/request";
const baseUrl = process.env.VUE_APP_Custom
const baseUrlV3 = process.env.VUE_APP_CustomV3

export function IFCConsumeGetConfig(data) {
    return request({
        url: baseUrl + "/IFCConsume/GetConfig",
        data,
    });
}
export function IFCConsumeSaveConfig(data) {
    return request({
        url: baseUrl + "/IFCConsume/SaveConfig",
        data,
    });
}
export function IFCConsumeSendCouponRecordList(data) {
    return request({
        url: baseUrl + "/IFCConsume/SendCouponRecordList",
        data,
    });
}
export function SaveConsume(data) {
    return request({
        url: baseUrl + "/IFCConsume/SaveConsume",
        data,
    });
}
export function SendCoupon(data) {
    return request({
        url: baseUrl + "/IFCConsume/SendCoupon",
        data,
    });
}
export function IFCConsumeSaveSendCouponRecord(data) {
    return request({
        url: baseUrl + "/IFCConsume/SaveSendCouponRecord",
        data,
    });
}
export function IFCConsumeGetDetail(data) {
    return request({
        url: baseUrl + "/IFCConsume/GetDetail",
        data,
    });
}
export function IFCConsumeSendCouponRecordListExport(data) {
    return request({
        url: baseUrl + "/IFCConsume/SendCouponRecordListExport",
        data,
    });
}
export function IFCConsumeChangeRuleStatus(data) {
    return request({
        url: baseUrl + "/IFCConsume/ChangeRuleStatus",
        data,
    });
}
export function GetConfigById(data) {
    return request({
        url: baseUrl + "/IFCConsume/GetConfigById",
        data,
    });
}

export function SaveConfigById(data) {
    return request({
        url: baseUrl + "/IFCConsume/SaveConfigById",
        data,
    });
}


//ifc vic 
export function GetVenueList(data) {
    return request({
        url: baseUrlV3 + "/IFC/GetVenueList",
        data,
    });
}

export function GetVenueDetail(data) {
    return request({
        url: baseUrlV3 + "/IFC/GetVenueDetail",
        data,
    });
}

export function SaveVenueConfig(data) {
    return request({
        url: baseUrlV3 + "/IFC/SaveVenueConfig",
        data,
    });
}

export function UpdateVenueRank(data) {
    return request({
        url: baseUrlV3 + "/IFC/UpdateVenueRank",
        data,
    });
}

export function ChangeVenueStatus(data) {
    return request({
        url: baseUrlV3 + "/IFC/ChangeVenueStatus",
        data,
    });
}

export function GetVenueOrderList(data) {
    return request({
        url: baseUrlV3 + "/IFC/GetVenueOrderList",
        data,
    });
}

export function ChangeVenueOrderStatus(data) {
    return request({
        url: baseUrlV3 + "/IFC/ChangeVenueOrderStatus",
        data,
    });
}

export function GetVenueOrderRemark(data) {
    return request({
        url: baseUrlV3 + "/IFC/GetVenueOrderRemark",
        data,
    });
}


export function getStafferPageList(data) {
    return request({
        url: baseUrlV3 + "/IFC/GetStafferPageList",
        data,
    });
}





