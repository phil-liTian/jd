import { request } from "@/utils/request";
// const baseUrl = process.env.VUE_APP_Custom
const baseUrlV3 = process.env.VUE_APP_CustomV3

export function ComponentConfigList(data) {
    return request({
        url: baseUrlV3 + "/WY/ComponentConfigList",
        data,
    });
}


export function SaveComponentConfig(data) {
    return request({
        url: baseUrlV3 + "/WY/SaveComponentConfig",
        data,
    });
}


export function DeleteComponentConfig(data) {
    return request({
        url: baseUrlV3 + "/WY/DeleteComponentConfig",
        data,
    });
}

// 潮物
export function GetBestTradingList(data) {
    return request({
        url: baseUrlV3 + "/YuBei/GetBestTradingList",
        data,
    });
}

export function DelBestTrading(data) {
    return request({
        url: baseUrlV3 + "/YuBei/DelBestTrading",
        data,
    });
}

export function UpdateBestTradingRank(data) {
    return request({
        url: baseUrlV3 + "/YuBei/UpdateBestTradingRank",
        data,
    });
}

export function GetBestTradingDetail(data) {
    return request({
        url: baseUrlV3 + "/YuBei/GetBestTradingDetail",
        data,
    });
}

export function UpdateBestTrading(data) {
    return request({
        url: baseUrlV3 + "/YuBei/UpdateBestTrading",
        data,
    });
}

//抽签
export function GetDrawLotsConfig(data) {
    return request({
        url: baseUrlV3 + "/YuBei/GetDrawLotsConfig",
        data,
    });
}

export function SaveDrawLotsConfig(data) {
    return request({
        url: baseUrlV3 + "/YuBei/SaveDrawLotsConfig",
        data,
    });
}

export function GetDrawLotsList(data) {
    return request({
        url: baseUrlV3 + "/YuBei/GetDrawLotsList",
        data,
    });
}

export function DelDrawLots(data) {
    return request({
        url: baseUrlV3 + "/YuBei/DelDrawLots",
        data,
    });
}

export function UpdateDrawLotsRank(data) {
    return request({
        url: baseUrlV3 + "/YuBei/UpdateDrawLotsRank",
        data,
    });
}


export function GetDrawLotsDetail(data) {
    return request({
        url: baseUrlV3 + "/YuBei/GetDrawLotsDetail",
        data,
    });
}


export function SaveDrawLotsInfo(data) {
    return request({
        url: baseUrlV3 + "/YuBei/SaveDrawLotsInfo",
        data,
    });
}


export function UpdateDrawLotsStatus(data) {
    return request({
        url: baseUrlV3 + "/YuBei/UpdateDrawLotsStatus",
        data,
    });
}

export function GetDrawLotsRecord(data) {
    return request({
        url: baseUrlV3 + "/YuBei/GetDrawLotsRecord",
        data,
    });
}

export function GetDrawLotsOwnRecord(data) {
    return request({
        url: baseUrlV3 + "/YuBei/GetDrawLotsOwnRecord",
        data,
    });
}

export function ExportDrawLotsRecordList(data) {
    return request({
        url: baseUrlV3 + "/YuBei/ExportDrawLotsRecordList",
        data,
    });
}

export function GetDrawLotsListByUser(data) {
    return request({
        url: baseUrlV3 + "/YuBei/GetDrawLotsListByUser",
        data,
    });
}

export function AddDrawLotsWhiteList(data) {
    return request({
        url: baseUrlV3 + "/YuBei/AddDrawLotsWhiteList",
        data,
    });
}

export function UpdatePunchInActivity(data){
    return request({
        url: baseUrlV3 + "/YuBei/UpdatePunchInActivity",
        data,
    });
}

export function GetPunchInActivity(data){
    return request({
        url: baseUrlV3 + "/YuBei/GetPunchInActivity",
        data,
    });
}

export function GetPunchInActivityList(data){
    return request({
        url: baseUrlV3 + "/YuBei/GetPunchInActivityList",
        data,
    });
}

export function UpdatePunchInActivityStatus(data){
    debugger
    return request({
        url: baseUrlV3 + "/YuBei/UpdatePunchInActivityStatus",
        data,
    });
}

export function GetPunchInRecordList(data){
    return request({
        url: baseUrlV3 + "/YuBei/GetPunchInRecordList",
        data,
    });
}

export function GetPunchInRecord(data){
    return request({
        url: baseUrlV3 + "/YuBei/GetPunchInRecord",
        data,
    });
}

export function AuditPunchIn(data){
    return request({
        url: baseUrlV3 + "/YuBei/AuditPunchIn",
        data,
    });
}

export function BatchAuditPunchIn(data){
    return request({
        url: baseUrlV3 + "/YuBei/BatchAuditPunchIn",
        data,
    });
}

export function GetPunchInRecordLogs(data){
    return request({
        url: baseUrlV3 + "/YuBei/GetPunchInRecordLogs",
        data,
    });
}

export function updatePunchInConfig(data) {
    return request({
        url: baseUrlV3 + "/YuBei/UpdatePunchInConfig",
        data,
    });
}

export function getPunchInConfig(data) {
    return request({
        url: baseUrlV3 + "/YuBei/GetPunchInConfig",
        data,
    });
}