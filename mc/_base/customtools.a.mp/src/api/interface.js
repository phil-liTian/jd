import { request } from "@/utils/request";
import config from "@/utils/config";

const baseUrl = config.customToolsApi

export function GetHttpMessageList(data) {
    return request({
        url: baseUrl + "/MallInterface/GetHttpMessageList",
        data,
    });
}

export function Update(data) {
    return request({
        url: baseUrl + "/MallInterface/Update",
        data,
    });
}
export function getMessageConfigById(data) {
    return request({
        url: baseUrl + "/MallInterface/getMessageConfigById",
        data,
    });
}
export function changeMessageConfigStatus(data) {
    return request({
        url: baseUrl + "/MallInterface/changeStatus",
        data,
    });
}
export function delMessageConfig(data) {
    return request({
        url: baseUrl + "/MallInterface/delMessageConfig",
        data,
    });
}
export function Clone(data) {
    return request({
        url: baseUrl + "/MallInterface/Clone",
        data,
    });
}

export function Clones(data) {
    return request({
        url: baseUrl + "/MallInterface/Clones",
        data,
    });
}

export function httpConfigList(data) {
    return request({
        url: baseUrl + "/MallInterface/httpConfigList",
        data,
    });
}
export function GetFreezHttpMessageList(data) {
    return request({
        url: baseUrl + "/MallInterface/GetFreezHttpMessageList",
        data,
    });
}
export function BatchResumption(data) {
    return request({
        url: baseUrl + "/MallInterface/BatchResumption",
        data,
    });
}

export function QueryUser(data) {
    return request({
        url: baseUrl + "/MallInterface/QueryUser",
        data,
    });
}
export function QueryUsers(data) {
    return request({
        url: baseUrl + "/MallInterface/QueryUsers",
        data,
    });
}

export function QueryBonusList(data) {
    return request({
        url: baseUrl + "/MallInterface/QueryBonusList",
        data,
    });
}
export function Any(data) {
    return request({
        url: baseUrl + "/MallInterface/Any",
        data,
    });
}



export function saveHttpConfig(data) {
    return request({
        url: baseUrl + "/MallInterface/saveHttpConfig",
        data,
    });
}
export function CloneHttpConfig(data) {
    return request({
        url: baseUrl + "/MallInterface/CloneHttpConfig",
        data,
    });
}
export function batchCloneHttpConfig(data) {
    return request({
        url: baseUrl + "/MallInterface/batchCloneHttpConfig",
        data,
    });
}
export function getHttpMessageWatchList(data) {
    return request({
        url: baseUrl + "/HttpMessageWatch/getHttpMessageWatchList",
        data,
    });
}
export function getHttpMessageWatchDetail(data) {
    return request({
        url: baseUrl + "/HttpMessageWatch/getHttpMessageWatchDetail",
        data,
    });
}
export function saveHttpMessageWatch(data) {
    return request({
        url: baseUrl + "/HttpMessageWatch/saveHttpMessageWatch",
        data,
    });
}
export function delHttpMessageWatch(data) {
    return request({
        url: baseUrl + "/HttpMessageWatch/delHttpMessageWatch",
        data,
    });
}
export function getHttpMessageWatchDetailList(data) {
    return request({
        url: baseUrl + "/HttpMessageWatch/getHttpMessageWatchDetailList",
        data,
    });
}

export function getHttpMessageWatchDetailListV2(data) {
    return request({
        url: baseUrl + "/HttpMessageWatch/getHttpMessageWatchDetailListV2",
        data,
    });
}


export function getInterruptLogList(data) {
    return request({
        url: baseUrl + "/HttpMessageWatch/getInterruptLogList",
        data,
    });
}

export function GroupSettingList(data) {
    return request({
        url: baseUrl + "/GroupSetting/GroupSettingList",
        data,
    });
}
export function saveGroupSetting(data) {
    return request({
        url: baseUrl + "/GroupSetting/saveGroupSetting",
        data,
    });
}
export function dropDownGroupSettingList(data) {
    return request({
        url: baseUrl + "/GroupSetting/dropDownGroupSettingList",
        data,
    });
}


export function GroupMallSettingList(data) {
    return request({
        url: baseUrl + "/GroupSetting/GroupMallSettingList",
        data,
    });
}
export function SaveGroupMallSetting(data) {
    return request({
        url: baseUrl + "/GroupSetting/SaveGroupMallSetting",
        data,
    });
}
export function getThirdMallcardConfig(data) {
    return request({
        url: baseUrl + "/GroupSetting/getThirdMallcardConfig",
        data,
    });
}
export function saveThirdMallcardConfig(data) {
    return request({
        url: baseUrl + "/GroupSetting/saveThirdMallcardConfig",
        data,
    });
}



export function GetMallMapperList(data) {
    return request({
        url: baseUrl + "/MallMapper/GetMallMapperList",
        data,
    });
}
export function saveMallMap(data) {
    return request({
        url: baseUrl + "/MallMapper/saveMallMap",
        data,
    });
}
export function delMallMap(data) {
    return request({
        url: baseUrl + "/MallMapper/delMallMap",
        data,
    });
}

export function MallIDMapperList(data) {
    return request({
        url: baseUrl + "/MallMapper/MallIDMapperList",
        data,
    });
}
export function saveMallIDMapper(data) {
    return request({
        url: baseUrl + "/MallMapper/saveMallIDMapper",
        data,
    });
}

export function InterruptLockConfigList(data) {
    return request({
        url: baseUrl + "/InterruptLock/InterruptLockConfigList",
        data,
    });
}

export function saveInterruptLockConfig(data) {
    return request({
        url: baseUrl + "/InterruptLock/saveInterruptLockConfig",
        data,
    });
}

export function InterruptLockConfigDetail(data) {
    return request({
        url: baseUrl + "/InterruptLock/InterruptLockConfigDetail",
        data,
    });
}

export function delInterruptLockConfig(data) {
    return request({
        url: baseUrl + "/InterruptLock/delInterruptLockConfig",
        data,
    });
}
