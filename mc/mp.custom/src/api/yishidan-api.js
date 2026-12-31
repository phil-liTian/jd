import { request } from "@/utils/request";
const baseUrlv3 = process.env.VUE_APP_CustomV3

export function GetParkPromotionConfig(data) {
    return request({
        url: baseUrlv3 + "/TianJinYiShiDan/GetParkPromotionConfig",
        data,
    });
}

export function UpdateParkPromotionConfig(data) {
    return request({
        url: baseUrlv3 + "/TianJinYiShiDan/UpdateParkPromotionConfig",
        data,
    });
}


export function GetMemberUsageRecordList(data) {
    return request({
        url: baseUrlv3 + "/TianJinYiShiDan/GetMemberUsageRecordList",
        data,
    });
}



export function ExportMemberUsageRecordListV2(data) {
    return request({
        url: baseUrlv3 + "/TianJinYiShiDan/ExportMemberUsageRecordListV2",
        data,
    });
}

