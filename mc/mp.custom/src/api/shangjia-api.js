import { request } from "@/utils/request";
const baseUrlV3 = process.env.VUE_APP_CustomV3

// 尚嘉中心，车场积分规则
export function GetPointRuleList(data) {
    return request({
        url: baseUrlV3 + "/ShangJia/GetPointRuleList",
        data,
    });
}

export function GetMemberCardConfig(data) {
    return request({
        url: baseUrlV3 + "/ShangJia/GetMemberCardConfig",
        data,
    });
}

export function GetPointRule(data) {
    return request({
        url: baseUrlV3 + "/ShangJia/GetPointRule",
        data,
    });
}

export function SavePointRule(data) {
    return request({
        url: baseUrlV3 + "/ShangJia/SavePointRule",
        data,
    });
}

export function ChangePointRuleStatus(data){
    return request({
        url: baseUrlV3 + "/ShangJia/ChangePointRuleStatus",
        data,
    });
}

export function GetPlateNoList(data){
    return request({
        url: baseUrlV3 + "/ShangJia/GetPlateNoList",
        data,
    });
}

export function UnbindingPlateNo(data){
    return request({
        url: baseUrlV3 + "/ShangJia/UnbindingPlateNo",
        data,
    });
}

export function GetMallTags(data){
    return request({
        url: baseUrlV3 + "/ShangJia/GetMallTags",
        data,
    });
}

export function GetUserPlateNoList(data){
    return request({
        url: baseUrlV3 + "/ShangJia/GetUserPlateNoList",
        data,
    });
}

export function AdminDisablePlateNo(data){
    return request({
        url: baseUrlV3 + "/ShangJia/AdminDisablePlateNo",
        data,
    });
}


export function GetParkPlateNoConfig(data){
    return request({
        url: baseUrlV3 + "/ShangJia/GetParkPlateNoConfig",
        data,
    });
}

export function UpdateParkPlateNoConfig(data){
    return request({
        url: baseUrlV3 + "/ShangJia/UpdateParkPlateNoConfig",
        data,
    });
}

export function savePhotoPointConfig(data){
    return request({
        url: baseUrlV3 + "/ShangJia/savePhotoPointConfig",
        data,
    });
}


export function delPhotoPointConfig(data){
    return request({
        url: baseUrlV3 + "/ShangJia/delPhotoPointConfig",
        data,
    });
}


export function photoPointConfigList(data){
    return request({
        url: baseUrlV3 + "/ShangJia/photoPointConfigList",
        data,
    });
}


export function AdminBindPlateNo(data){
    return request({
        url: baseUrlV3 + "/ShangJia/AdminBindPlateNo",
        data,
    });
}
export function ExportPlateNoList(data){
    return request({
        url: baseUrlV3 + "/ShangJia/ExportPlateNoList",
        data,
    });
}

export function GetCancelList(data){
    return request({
        url: baseUrlV3 + "/ShangJia/GetCancelList",
        data,
    });
}

export function CancelByVCodes(data){
    return request({
        url: baseUrlV3 + "/ShangJia/CancelByVCodes",
        data,
    });
}

export function GetCouponInfo(data){
    return request({
        url: baseUrlV3 + "/ShangJia/GetCouponInfo",
        data,
    });
}


