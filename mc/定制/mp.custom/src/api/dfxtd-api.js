import { request } from "@/utils/request";
const baseUrl = process.env.VUE_APP_Custom
const baseUrlv3 = process.env.VUE_APP_CustomV3

export function GetActivityList(data) {
    return request({
        url: baseUrlv3 + "/DongFangMP/GetActivityList",
        data,
    });
}

export function GetActivityDetail(data) {
    return request({
        url: baseUrlv3 + "/DongFangMP/GetActivityDetail",
        data,
    });
}


export function SaveActivityConfig(data) {
    return request({
        url: baseUrlv3 + "/DongFangMP/SaveActivityConfig",
        data,
    });
}

export function CopyActivityByID(data) {
    return request({
        url: baseUrlv3 + "/DongFangMP/CopyActivityByID",
        data,
    });
}

export function ChangeActivityStatus(data) {
    return request({
        url: baseUrlv3 + "/DongFangMP/ChangeActivityStatus",
        data,
    });
}


export function GetInviteRecordList(data) {
    return request({
        url: baseUrlv3 + "/DongFangMP/GetInviteRecordList",
        data,
    });
}

export function GetInviteRecordRewardList(data) {
    return request({
        url: baseUrlv3 + "/DongFangMP/GetInviteRecordRewardList",
        data,
    });
}


