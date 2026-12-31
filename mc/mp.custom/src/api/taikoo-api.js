import { request } from "@/utils/request";
const baseUrlV3 = process.env.VUE_APP_CustomV3;

// 尚嘉中心，车场积分规则
export function GetMemberSyncRecordList(data) {
    return request({
        url: baseUrlV3 + "/Taikoo/GetMemberSyncRecordList",
        data,
    });
}

// 前滩太古里 门禁
export function GetDoorConfigList(data) {
    return request({
        url: baseUrlV3 + "/Taikoo/GetDoorConfigList",
        data,
    });
}
//更新门禁
export function UpdateDoorConfig(data) {
    return request({
        url: baseUrlV3 + "/Taikoo/UpdateDoorConfig",
        data,
    });
}
//删除门禁
export function DeleteDoorConfig(data) {
    return request({
        url: baseUrlV3 + "/Taikoo/DeleteDoorConfig",
        data,
    });
}
//门禁记录
export function GetOpenRecordList(data) {
    return request({
        url: baseUrlV3 + "/Taikoo/GetOpenRecordList",
        data,
    });
}

export function GetRecordLogs(data) {
    return request({
        url: baseUrlV3 + "/Taikoo/GetRecordLogs",
        data,
    });
}


export function MemberLevels(data) {
    return request({
        url: baseUrlV3 + "/Taikoo/PointExchangeCoupon/MemberLevels",
        data,
    });
}

export function memberLevel(data) {
    return request({
        url: baseUrlV3 + "/Taikoo/PointExchangeCoupon/memberLevel",
        data,
    });
}


export function MemberSpLevels(data) {
    return request({
        url: baseUrlV3 + "/Taikoo/PointExchangeCoupon/memberSpLevels",
        data,
    });
}



export function SaveMemberLevel(data) {
    return request({
        url: baseUrlV3 + "/Taikoo/PointExchangeCoupon/SaveMemberLevel",
        data,
    });
}

export function DelMemberLevel(data) {
    return request({
        url: baseUrlV3 + "/Taikoo/PointExchangeCoupon/DelMemberLevel",
        data,
    });
}

export function CategoryList(data) {
    return request({
        url: baseUrlV3 + "/Taikoo/PointExchangeCoupon/CategoryList",
        data,
    });
}

export function SaveCategory(data) {
    return request({
        url: baseUrlV3 + "/Taikoo/PointExchangeCoupon/SaveCategory",
        data,
    });
}

export function DelCategory(data) {
    return request({
        url: baseUrlV3 + "/Taikoo/PointExchangeCoupon/DelCategory",
        data,
    });
}

export function CategoryDetail(data) {
    return request({
        url: baseUrlV3 + "/Taikoo/PointExchangeCoupon/CategoryDetail",
        data,
    });
}

export function ExchangeSettingList(data) {
    return request({
        url: baseUrlV3 + "/Taikoo/PointExchangeCoupon/ExchangeSettingList",
        data,
    });
}


export function SaveExchangeSetting(data) {
    return request({
        url: baseUrlV3 + "/Taikoo/PointExchangeCoupon/SaveExchangeSetting",
        data,
    });
}

export function ChangeStock(data) {
    return request({
        url: baseUrlV3 + "/Taikoo/PointExchangeCoupon/ChangeStock",
        data,
    });
}
export function ExchangeSetting(data) {
    return request({
        url: baseUrlV3 + "/Taikoo/PointExchangeCoupon/ExchangeSetting",
        data,
    });
}

export function ChangeStatus(data) {
    return request({
        url: baseUrlV3 + "/Taikoo/PointExchangeCoupon/ChangeStatus",
        data,
    });
}

export function ExchangeOrderList(data) {
    return request({
        url: baseUrlV3 + "/Taikoo/PointExchangeCoupon/ExchangeOrderList",
        data,
    });
}

export function ExportExchangeOrderList(data) {
    return request({
        url: baseUrlV3 + "/Taikoo/PointExchangeCoupon/ExportExchangeOrderList",
        data,
    });
}

export function ExchangeRefundOrderList(data) {
    return request({
        url: baseUrlV3 + "/Taikoo/PointExchangeCoupon/ExchangeRefundOrderList",
        data,
    });
}

export function ExportExchangeRefundOrderList(data) {
    return request({
        url: baseUrlV3 + "/Taikoo/PointExchangeCoupon/ExportExchangeRefundOrderList",
        data,
    });
}

export function SaveGiftGroupSetting(data)
{
    return request({
        url: baseUrlV3 + "/Taikoo/PointExchangeCoupon/SaveGiftGroupSetting",
        data,
    });
}

export function GetGiftGroupSetting(data){
    return request({
        url: baseUrlV3 + "/Taikoo/PointExchangeCoupon/GetGiftGroupSetting",
        data,
    });
}



